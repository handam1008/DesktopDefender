using KSM._00.Scripts;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// 적 임시 애니메이터 생성기 (에디터 전용).
// 진짜 애니메이션이 나오기 전까지 프리팹의 스프라이트 한 장으로 모든 상태 클립을 만들고
// 상태 머신에 필요한 이벤트(Attack, AnimEnd)만 넣어 EnemySO에 연결한다. SO의 prefab이 비어 있으면 같이 채운다.
// 컨트롤러가 없는 적만 컴파일 직후 자동 생성되고, 메뉴에서 전부 다시 만들 수 있다.
[InitializeOnLoad]
public static class PlaceholderAnimatorBuilder
{
    private const string Root = "Assets/CHO/ClaudeMoumzip";

    // 이름(폴더·클립 접두어), EnemySO, 프리팹
    private static readonly (string name, string so, string prefab)[] Targets =
    {
        ("Blue", "Assets/CHO/SO/EnemySO/Blue.asset", "Assets/CHO/Prefab/EnemyPrefab/Blue.prefab"),
        ("Raw", "Assets/CHO/SO/EnemySO/Raw Therapee.asset", "Assets/CHO/Prefab/EnemyPrefab/Raw.prefab"),
    };

    // AbstractUnit 상태들이 켜는 Bool 파라미터 / 반복 여부 / 길이(초)
    private static readonly (string name, bool loop, float length)[] States =
    {
        ("Wait", true, 0.5f), ("Chase", true, 0.5f), ("Attack", false, 0.5f),
        ("Hit", false, 0.25f), ("Dead", false, 0.4f), ("Corpse", true, 0.5f),
    };

    private const float AttackEventTime = 0.15f; // 공격 클립에서 Attack 이벤트(타격·발사) 시점

    static PlaceholderAnimatorBuilder()
    {
        EditorApplication.delayCall += BuildMissing;
    }

    private static string Folder(string name) => $"{Root}/{name}Anim";
    private static string ControllerPath(string name) => $"{Folder(name)}/{name}Temp.controller";

    private static void BuildMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += BuildMissing;
            return;
        }
        foreach (var t in Targets)
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath(t.name)) == null)
                Build(t.name, t.so, t.prefab);
    }

    [MenuItem("Tools/ClaudeMoumzip/적 임시 애니메이터 전부 다시 만들기")]
    private static void RebuildAll()
    {
        foreach (var t in Targets)
        {
            AssetDatabase.DeleteAsset(Folder(t.name));
            Build(t.name, t.so, t.prefab);
        }
    }

    private static void Build(string name, string soPath, string prefabPath)
    {
        var so = AssetDatabase.LoadAssetAtPath<EnemySO>(soPath);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (so == null || prefab == null)
        {
            Debug.LogWarning($"[임시 애니메이터] {soPath} 또는 {prefabPath}를 찾지 못해 {name}을 건너뜁니다.");
            return;
        }

        var renderer = prefab.GetComponentInChildren<SpriteRenderer>();
        Sprite sprite = so.sprite != null ? so.sprite : renderer != null ? renderer.sprite : null;
        if (sprite == null)
        {
            Debug.LogWarning($"[임시 애니메이터] {name}의 SO와 프리팹 모두 스프라이트가 없어 건너뜁니다.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(Folder(name))) AssetDatabase.CreateFolder(Root, name + "Anim");
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath(name));
        var machine = controller.layers[0].stateMachine;

        for (int i = 0; i < States.Length; i++)
        {
            var (state, loop, length) = States[i];
            controller.AddParameter(state, AnimatorControllerParameterType.Bool);
            var node = machine.AddState(state, new Vector3(300f, i * 70f));
            node.motion = CreateClip(name, state, loop, length, sprite);
            node.writeDefaultValues = false;

            var tr = machine.AddAnyStateTransition(node); // Bool이 켜지면 어디서든 바로 그 상태로
            tr.hasExitTime = false;
            tr.duration = 0f;
            tr.canTransitionToSelf = false;
            tr.AddCondition(AnimatorConditionMode.If, 0f, state);
            if (state == "Wait") machine.defaultState = node;
        }

        so.animatorController = controller; // AbstractUnit.Awake가 SO 값으로 덮어쓰므로 SO에 넣어야 적용됨
        if (so.prefab == null) so.prefab = prefab; // Tower(StageSO)가 스폰할 수 있게
        EditorUtility.SetDirty(so);
        AssetDatabase.SaveAssets();
        Debug.Log($"[임시 애니메이터] {name}: {ControllerPath(name)} 생성, SO 연결 완료 (스프라이트: {sprite.name})");
    }

    private static AnimationClip CreateClip(string unit, string state, bool loop, float length, Sprite sprite)
    {
        var clip = new AnimationClip { name = $"{unit}_{state}", frameRate = 12f };
        AnimationUtility.SetObjectReferenceCurve(clip, // Animator와 SpriteRenderer가 같은 Visual에 있어 경로는 ""
            EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"),
            new[]
            {
                new ObjectReferenceKeyframe { time = 0f, value = sprite },
                new ObjectReferenceKeyframe { time = length, value = sprite },
            });

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        if (!loop) // 끝에 AnimEnd → 상태 머신이 다음 상태로
        {
            var end = new AnimationEvent { time = length - 1f / 60f, functionName = "AnimEnd" };
            AnimationUtility.SetAnimationEvents(clip, state == "Attack"
                ? new[] { new AnimationEvent { time = AttackEventTime, functionName = "Attack" }, end }
                : new[] { end });
        }

        AssetDatabase.CreateAsset(clip, $"{Folder(unit)}/{clip.name}.anim");
        return clip;
    }
}
