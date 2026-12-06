using System.IO;
using UnityEditor;
using UnityEngine;

namespace RYU.EditorTools
{
    // 저장 데이터(PlayerPrefs + player.json)를 한 번에 지우는 에디터 메뉴
    public static class ResetSaveDataMenu
    {
        private const string MenuPath = "Tools/저장 데이터 초기화";

        [MenuItem(MenuPath)]
        private static void ResetSaveData()
        {
            if (!EditorUtility.DisplayDialog("저장 데이터 초기화",
                    "골드, 캐릭터 레벨, 스테이지 클리어, 튜토리얼, 이름, 사운드 설정을 모두 지웁니다.\n되돌릴 수 없습니다.",
                    "초기화", "취소"))
                return;

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            string jsonPath = Path.Combine(Application.persistentDataPath, "player.json");
            if (File.Exists(jsonPath)) File.Delete(jsonPath);

            Debug.Log("저장 데이터 초기화 완료");
        }

        // 플레이 중에는 메모리에 남은 값이 다시 저장될 수 있어 막는다
        [MenuItem(MenuPath, true)]
        private static bool CanReset() => !EditorApplication.isPlaying;
    }
}
