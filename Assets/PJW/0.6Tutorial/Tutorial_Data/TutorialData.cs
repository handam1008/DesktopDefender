using System;
using UnityEngine;

public enum CompletionType
//튜토리얼이 언제 끝나는지 결정하는 이넘
{
    Time,
    //일정 시간 결과했을때 종료
    Click
    //버튼 클릭했을때 종료
}

public enum ArrowTarget
//화살표가 어떤 UI를 가르킬지 결정하는 이넘
{
    None,
    //아무것도 가르키는게 않음
    Production,
    //캐릭터 생상 버튼을 가리킴
    Resource,
    //생산하는 재화 UI를 가르킴
}

public enum ClickTarget
//클릭할 대상을 결정하는 이넘
{
    OK,
    //안내판의 확인 버튼 클릭을 기다림
    Gacha
    //뽑기 안내 버튼 클릭을 기다림
}

//Enum을 사용한 이유는 튜토리얼마다 종료 조건,화살표 대상,클릭 대상 다르기 때문이다.
//또한 잘못된 값이 들어가는것 또한 방지하며 각각의 타입이 수치가 아니라 None,Production이렇게 되어있으니깐 직관적으로 보기 편하다.

[Serializable] //클래스의 변수(데이터)앞에 [SerializeField]하는것 반복적인 작업을 요하기 때문에 클래스 자체에  [Serializable]를 붙였다.
public class TutorialData
{
    [Header("안내판 내용")]//인스펙터에서 이변수가 어떤 값인지 인지 할수있도록 만들었다.

    [SerializeField] private string title;
    public string Title => title;//제목

    [TextArea][SerializeField] private string description;
   
    public string Description => description;//내용


    [Header("UI 설정")]

    [SerializeField] private bool showDarkPanel;
    public bool ShowDarkPanel => showDarkPanel;//검은색 배경 패널 표시 여부

    [SerializeField] private ArrowTarget arrowTarget;
    public ArrowTarget ArrowTarget => arrowTarget;//호살표 표시할 대상


    [Header("종료 조건")]

    [SerializeField] private CompletionType completionType;
    public CompletionType CompletionType => completionType;//종료조건

    [SerializeField] private float seconds = 3f; 
    public float Seconds => seconds;//자동으로 정료되기 까지 기다리는 시간

    [SerializeField] private ClickTarget clickTarget;
    public ClickTarget ClickTarget => clickTarget;//어떤 버튼을 눌러야 종료되는지 결정


    //[SerialieField]를 사용한 이유는 인스펙터에서 값을 설정하기 위해서이기위해서 입니다.
    //읽기용 프로퍼티를 사용한 이유는 외부에서 값을 설정하는것을 막기위해서 입니다.
}
