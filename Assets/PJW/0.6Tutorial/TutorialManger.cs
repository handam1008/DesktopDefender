using System;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialManger : MonoBehaviour
{
    [SerializeField] private TutorialView view;//튜토리얼 UI객체 참조

    [SerializeField] private TutorialStepData basicTutorial;//기본 튜토리얼 SO

    [SerializeField] private TutorialStepData gachaTutorial;//뽑기 튜토리얼 SO

    [SerializeField] private TutorialStepData pinTutorial;

    private TutorialRunner runner;//튜토리얼 실행 객체

    private bool basicCompleted;//기본 튜토리얼 완료 여부

    private bool gachaCompleted;//뽑기 튜토리얼 완료 여부

    private bool pinCompleted;

    private void Awake()
    {
        runner = new TutorialRunner(view);
        //생성자를 통해서 TutorialRunner에 view를 하나로 고정해 놓기
        //참고로 TuroailRunner필드에 readonly로 const로 설정되어있어
        //값을 바꾸지 못함
    }

    private async Task PlayBasicTutorialAsync()
    {
        if (basicCompleted)
            return;

        await runner.RunAsync(basicTutorial);

        basicCompleted = true;
    }

    private async Task PlayGachaTutorialAsync()
    {
        if (gachaCompleted)
            return;

        await runner.RunAsync(gachaTutorial);

        gachaCompleted = true;
    }

    private async Task PlayPinTutorialAsync()
    {
        if (pinCompleted)
            return;

        await runner.RunAsync(pinTutorial);

        pinCompleted = true;
    }

    //아래가 실행하는 메서드들


    //[기본 튜토리얼 실행하는 메서드]
    public async void PlayBasicTutorial()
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

    //[뽑기 튜토리얼 실행하는 메서드]
    public async void PlayGachaTutorial()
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

    public async void PlayPinTutorial()
    {
        try
        {
            await PlayPinTutorialAsync();
        }
        catch(Exception e)
        {
            Debug.LogException(e);
        }
    }

    //바탕화면 강아지 아이콘: 완료 여부와 상관없이 기본 튜토리얼을 다시 보여준다
    public async void ReplayBasicTutorial()
    {
        try
        {
            await runner.RunAsync(basicTutorial);
        }
        catch(Exception e)
        {
            Debug.LogException(e);
        }
    }

    public void SKip()
    {
        if (!view.isTextCompleted) 
        {
            view.SkipDescrition();//        typewriter.SkipTypewriter();    
            return;
        }
        runner.Skip();//        delayCts.Cancel();
    }
}
