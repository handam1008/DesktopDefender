using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VintageUnitArt.Editor
{
    internal static class UnitPivotAlignment
    {
        private const string MenuPath = "Tools/Unit Art/Apply Sprite Pivot Fix";
        private const string PrefabPath = "Assets/KSM/02.Prefab/Character/CardSpider.prefab";
        private const string PrefabGuid = "77d6cf09a7157c840a382be41165238f";
        private const string ScenePath = "Assets/RYU/Scene/FightScene.unity";
        private const string SceneGuid = "56e28af80424bb64dabf386e0a026cd8";
        private static readonly Vector2 OriginalPrefab = new Vector2(0.411f, 0.234f);
        private static readonly Vector2 OriginalInstance = new Vector2(0.827f, 0.226f);

        [MenuItem(MenuPath, true)]
        private static bool IsEditable()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
        }

        [MenuItem(MenuPath)]
        private static void Apply()
        {
            if (AssetDatabase.AssetPathToGUID(PrefabPath) != PrefabGuid)
            {
                Debug.LogWarning("CardSpider 원본 프리팹을 찾지 못해 위치 보정을 건너뛰었습니다.");
                return;
            }
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null && stage.assetPath == PrefabPath)
            {
                Debug.LogWarning("CardSpider 프리팹 편집을 마친 뒤 메뉴를 다시 실행해 주세요.");
                return;
            }
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var source = asset ? asset.transform.Find("Visual") : null;
            if (!source || !source.GetComponent<SpriteRenderer>())
            {
                Debug.LogWarning("CardSpider의 Visual SpriteRenderer를 찾지 못했습니다.");
                return;
            }
            if (!Matches(source.localPosition, Vector2.zero))
            {
                if (!Matches(source.localPosition, OriginalPrefab))
                {
                    Debug.LogWarning("CardSpider에 사용자가 지정한 Visual 위치가 있어 그대로 두었습니다.");
                    return;
                }
                var contents = PrefabUtility.LoadPrefabContents(PrefabPath);
                try
                {
                    var visual = contents.transform.Find("Visual");
                    visual.localPosition = new Vector3(0f, 0f, visual.localPosition.z);
                    PrefabUtility.SaveAsPrefabAsset(contents, PrefabPath, out bool saved);
                    if (!saved)
                    {
                        Debug.LogError("CardSpider 프리팹을 저장하지 못했습니다.");
                        return;
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(contents);
                }
                Debug.Log("CardSpider 프리팹의 Visual 위치를 원점에 맞췄습니다.");
            }
            if (AssetDatabase.AssetPathToGUID(ScenePath) != SceneGuid)
            {
                Debug.LogWarning("원본 FightScene을 찾지 못해 씬 인스턴스 보정을 건너뛰었습니다.");
                return;
            }
            AlignFightScene();
        }

        private static bool Matches(Vector3 value, Vector2 expected)
        {
            return Mathf.Abs(value.x - expected.x) < 0.0001f &&
                   Mathf.Abs(value.y - expected.y) < 0.0001f;
        }

        private static void AlignFightScene()
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool wasListed = scene.IsValid();
            bool needsOpen = !wasListed || !scene.isLoaded;
            Scene active = SceneManager.GetActiveScene();
            if (needsOpen)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).transform.Find("Visual");
                int count = 0;
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (Transform visual in root.GetComponentsInChildren<Transform>(true))
                    {
                        if (PrefabUtility.GetCorrespondingObjectFromSource(visual) != source)
                            continue;
                        var instance = PrefabUtility.GetOutermostPrefabInstanceRoot(visual.gameObject);
                        if (!instance || visual.parent != instance.transform ||
                            PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(instance) != PrefabPath)
                            continue;
                        if (ClearPositionOverrides(instance, visual, source))
                        {
                            EditorSceneManager.MarkSceneDirty(scene);
                            count++;
                        }
                    }
                }
                if (count == 0)
                    Debug.Log("FightScene에서 제거할 기존 CardSpider 위치 보정값이 없습니다.");
                else if (!needsOpen)
                    Debug.Log("열려 있는 FightScene의 CardSpider 위치를 맞췄습니다. 씬 저장 시 반영됩니다.");
                else if (EditorSceneManager.SaveScene(scene))
                    Debug.Log("FightScene의 CardSpider 위치를 맞추고 저장했습니다.");
                else
                    Debug.LogError("FightScene을 저장하지 못해 열린 상태로 두었습니다.");
            }
            finally
            {
                if (needsOpen && !scene.isDirty)
                    EditorSceneManager.CloseScene(scene, !wasListed);
                if (needsOpen && active.IsValid() && active.isLoaded)
                    SceneManager.SetActiveScene(active);
            }
        }

        private static bool ClearPositionOverrides(GameObject instance, Transform visual, Transform source)
        {
            var modifications = PrefabUtility.GetPropertyModifications(instance);
            if (modifications == null)
                return false;
            var kept = new List<PropertyModification>(modifications.Length);
            foreach (var modification in modifications)
            {
                bool xy = modification.propertyPath == "m_LocalPosition.x" ||
                          modification.propertyPath == "m_LocalPosition.y";
                if (modification.target != source || !xy)
                    kept.Add(modification);
            }
            if (kept.Count == modifications.Length)
                return false;
            if (!Matches(visual.localPosition, OriginalInstance) && !Matches(visual.localPosition, Vector2.zero))
            {
                Debug.LogWarning("FightScene에 사용자가 지정한 CardSpider Visual 위치가 있어 그대로 두었습니다.", visual);
                return false;
            }
            Undo.RegisterFullObjectHierarchyUndo(instance, "Align CardSpider visual");
            PrefabUtility.SetPropertyModifications(instance, kept.ToArray());
            return true;
        }
    }
}
