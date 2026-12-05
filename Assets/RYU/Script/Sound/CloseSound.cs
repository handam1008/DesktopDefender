using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.Sound
{
    //창 닫기 버튼에 붙인다
    [RequireComponent(typeof(Button))]
    public class CloseSound : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => GameSound.Play(lib => lib.windowClose));
        }
    }
}
