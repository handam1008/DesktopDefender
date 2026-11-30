using System;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialManger : MonoBehaviour
{
    [SerializeField] private TutorialView view;//튜토리얼 UI객체 참조

    [SerializeField] private TutorialStepData basicTutorial;//기본 튜토리얼 SO

    [SerializeField] private TutorialStepData gachaTutorial;//뽑기 튜토리얼 SO

    private TutorialRunner runner;//튜토리얼 실행 객체

    private bool basicCompleted;//기본 튜토리얼 완료 여부

    private bool gachaCompleted;//뽑기 튜토리얼 완료 여부

    private void Awake()
    {
        runner = new TutorialRunner(view);
        //생성자를 통해서 TutorialRunner에 view를 하나로 고정해 놓기
        //참고로 TuroailRunner필드에 readonly로 const로 설정되어있어
        //값을 바꾸지 못함
    }

    public async Task PlayBasicTutorialAsync()
    {
        if (runner.IsRunning || basicCompleted)
            return;

        await runner.RunAsync(basicTutorial);

        basicCompleted = true;
    }

    public async Task PlayGachaTutorialAsync()
    {
        if (runner.IsRunning || gachaCompleted)
            return;

        await runner.RunAsync(gachaTutorial);

        gachaCompleted = true;
    }

    public async void PlayBasicTutorial()
    //기본 튜토리얼 실행하는 메서드
    {
        try
        {
            await PlayBasicTutorialAsync();
        }
        catch(Exception e)
        {
            Debug.LogException(e);
        }
    }

    public async void PlayGachaTutorial()
    //뽑기 튜토리얼 실행하는 메서드
    {
        try
        {
            await PlayGachaTutorialAsync();
        }
        catch(Exception e)
        {
            Debug.LogException(e);
        }
    }
}
