using JetBrains.Annotations;
using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialRunner
{
    private readonly TutorialView view;
    //한번 정해진 TutorialRunner객체를 바꾸지 못하게함
    //여러개의 러너가 생기는것을 방지

    private bool isRunning;

    public bool IsRunning => isRunning;
    //읽기 전용 프로퍼티

    private CancellationTokenSource delayCts;

    public TutorialRunner(TutorialView view)
    //생성자를 통해서 view 전달받기
    {
        this.view = view;
        //전달받은 객체를 필드에 저장하기
    }

    private async Task ExecuteStepAsync(TutorialData data)
    //외부에서 개별 접근하지 못하게 하나의 메서드로만 접근할수있도록 private사용
    {
        delayCts = new CancellationTokenSource();

        //try~finally문으로 예외처리를 해서 오류가 생기면 UI를 종료하도록 했다.
        try
        {
            view.Show(data);
            //구현되어있는 Show메서드를 실행하기
            switch (data.CompletionType)
            //종료 조건 확인하기
            {
                case CompletionType.Time:
                    await Task.Delay((int)(data.Seconds * 1000), delayCts.Token);
                    break;
                //시간으로 종료하는 경우 정한 시간만큼 기다렸다가 다음 코드 실행하기

                case CompletionType.Click:
                    await view.WaitClickAsync(data.ClickTarget);
                    break;
                    //클릭해서 종료하는 경우 클릭을 할떄까지 입력을 기다린후에 다음 코드를 실행한다.
            }
        }
        catch(OperationCanceledException)
        when(delayCts.IsCancellationRequested)
        {
        }
        finally
        {
            delayCts.Dispose();
            delayCts = null;
            //기다리는 동안 씬이 바뀌거나 플레이가 끝나면 UI가 이미 파괴되어 있다
            if (view != null)
                view.Hide();
        }
    }

    public async Task RunAsync(TutorialStepData tutorial)
    {
        if (isRunning)
            return;
        //중복 실행방지!!!!!!!!!!!!
        //실행중이라면 연속실행 방지!
        isRunning = true;

        try
        {
            foreach(TutorialData data in tutorial.steps)
            //위에 만들어진 메서드에 넣어서 실행하는 메서드이며 정해져있는 리스트 순서에 맞게 실행이 하나하나 실행되며 Task를 사용하여 메서드가 한 코드가 실행되는 동안 다음 코드는 실행되지 않는다.
            {
                if (view == null)
                    break;
                //UI가 파괴됐으면 남은 단계를 진행하지 않는다
                await ExecuteStepAsync(data);
            }
        }
        finally
        {
            isRunning = false;
            //위코드가 실행이 끝나고 isRunning이 false로 바뀌며 실행이 가능해진다.
        }
    }

    public void Skip()
    {
        delayCts.Cancel();
    }
}
