using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.Sound
{
    //누르면 윈도우 에러음만 나는 버튼에 붙인다 (컴퓨터 끄기, 로그오프)
    [RequireComponent(typeof(Button))]
    public class ErrorSound : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => GameSound.Play(lib => lib.error));
        }
    }
}
