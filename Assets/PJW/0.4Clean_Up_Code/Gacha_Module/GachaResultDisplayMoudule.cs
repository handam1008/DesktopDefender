using Assets.PJW._0._4Clean_Up_Code;
using MoreMountains.Feedbacks;
using RYU.Script.Charcter;
using UnityEngine;

public class GachaResultDisplayMoudule : MonoBehaviour, IGachaEnterModule, IGachaExitModule
{
    [SerializeField] private GameObject fileui;
    [SerializeField] private MMF_Player vfx0030;

    [SerializeField] private GameObject cutfileui;
    
    public void Init()
    {
        vfx0030?.Initialization();
        cutfileui.SetActive(false);
    }

    public async void Enter()
    {

        if(this == null || vfx0030 == null) return;
        fileui.SetActive(true);

        //파일이 왼쪽에서 날아와서 자리 잡은 뒤에 흔들거리기 시작
        if (vfx0030.transform is RectTransform fileRect)
            await GachaPresentationFx.Instance.PlayFileFlyIn(fileRect);

        if (this == null || vfx0030 == null || !Application.isPlaying) return;
        vfx0030.PlayFeedbacks();
    }

    public void Exit()
    {
        fileui.SetActive(false);
    }
}
