using MoreMountains.Feedbacks;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialView : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;//제목 텍스트 변수

    [SerializeField] private TMP_Text descriptionText;//내용 텍스트 변수   description = "묘사하다,표현하다,서술하다"

    [SerializeField] private RectTransform arrow;//이동시킬 화살표 UI

    [SerializeField] private RectTransform productionTarget;//캐릭터 생산 안내 위치

    [SerializeField] private RectTransform resourceTarget;//생성 재화 안내 위치

    [SerializeField] private GameObject noticePanel;//제목과 내용이 들어 있는 안내판

    [SerializeField] private Button okButton;//안내판 확인 버튼

    [SerializeField] private Button gachaButton;//뽑기버튼에 연결하는 버튼 변수

    [SerializeField] private MMF_Player openFeedback;//안내판이 확대 연출을 담당하는 변수이다.

    [SerializeField] private Animator animator;

    [SerializeField] private Febucci.UI.TypewriterByCharacter typewriter;

    public bool isTextCompleted;
    public bool isStepCompleted;

    private int parameters = Animator.StringToHash("Talking");  

    //강아지(안내 캐릭터)는 안내 중일 때만 보인다
    private void Awake() => SetGuideVisible(false);

    private void SetGuideVisible(bool isVisible)
    {
        if (animator != null && animator.TryGetComponent(out Image guide)) guide.enabled = isVisible;
    }
    public void SetContent(TutorialData data)
    {
        isTextCompleted = false;
        //TutorialData데이터를 받아서 제목과 내용 설정하기
        titleText.text = data.Title;

        typewriter.ShowText(data.Description);
        //descriptionText.text = data.Description;
    }

    public void SkipDescrition()
    {
        typewriter.SkipTypewriter();    
    }

    public void SkipChcker()
    {
        Debug.Log("텍스트 출력 완료");
        isTextCompleted = true;
    }

    public void SetArrow(ArrowTarget target)
    //ArrowTarget타입을 받아서 그 타입에 맞게 설정하기
    {
        switch (target)
        //각각의 타입을 경우로 봐서 switch문을 사용
        {
            case ArrowTarget.None:
                arrow.gameObject.SetActive(false);
                break;

            case ArrowTarget.Production:
                arrow.gameObject.SetActive(true);
                arrow.position = productionTarget.position;
                break;

            case ArrowTarget.Resource:
                arrow.gameObject.SetActive(true);
                arrow.position = resourceTarget.position;
                break;
        }
    }

    public void SetNotice(bool isActive)
    {
        //튜토리얼 시작하면 활성화를 설정
        noticePanel.gameObject.SetActive(isActive);
    }

    public void SetOkButton(bool isActive)
    {
        //설명하는 내용에 필요하다면 활성화를 설정
        okButton.gameObject.SetActive(isActive);
    }

    public async Task WaitClickAsync(ClickTarget target)
    //버튼 클릭 이벤트를 비동기 작업으로 변환하여,버튼을 누를 때까지 튜토리얼의 진행을 기다린다.
    {
        Button button;
        //어떤 변수를 저장할지 기다릴지 저장하는 지역 변수입니다.

        switch (target)
        {
            case ClickTarget.OK:
                button = okButton;
                break;

            case ClickTarget.Gacha:
                button = gachaButton;
                break;

            default:
                throw new System.ArgumentOutOfRangeException(nameof(target));
        }
        //default는 예상하지 못한 enum값이 전달됐을 때 예외를 발생시키는 것을 잡는다.
        //ArgumentOutOfRangeException:ClickTarget에 enum값에서 허용하는 범위를 잡는 예외처리 객체이다.

        var tcs = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        //var tcs = new TaskCompletionSource<bool>();
        //아직 완료되지 않은 Task를 하나 만드는 것이다.

        //TaskCreationOptions.RunContinuationsAsynchronously
        //TaskCompletionSource에 옵션으로 Task메서드가 실행이 끝난다면 다음 메서드에게 신호를 보내는 옵션이다.

        void OnClick()
        //지역 함수 선언
        {
            tcs.TrySetResult(true);
            //tcs가 관리하는 Task를 완료 상태로 변경하고 true값을 전달받는다.
        }

        button.onClick.AddListener(OnClick);
        //button메서드에 Unity이벤트 구독하기

        try
        {
            await tcs.Task;
            //클릭을 할떄까지 기다리는 awiat키워드 tcs는 task토큰입니다.
        }
        finally
        {
            button.onClick.RemoveListener(OnClick);
            //try가 실행되고 무조건 실행하는 메서드
            //button메서드에 Unity이벤트 구독취소하기
        }
    }

    public void Show(TutorialData data)
    {
        SetNotice(true);
        //안내판 활성화

        SetContent(data);
        //현제 단계의 데이터 전달한다.

        SetArrow(data.ArrowTarget);
        //검은색 패널 설정

        SetOkButton(data.CompletionType == CompletionType.Click && data.ClickTarget == ClickTarget.OK);
        //화살표 위치 설정

        gachaButton.gameObject.SetActive(data.CompletionType == CompletionType.Click && data.ClickTarget == ClickTarget.Gacha);
        //OK 및 뽑기 안내 버튼 설정

        //=> 왜이렇게 썼는가 조건 연산자를 사용해서 클릭할수있는 경우와 OK,Gacha인 경우만을 잡고싶어서 이렇게 썼다.  

        openFeedback.PlayFeedbacks();
        //mmf_player확대 연출

        animator.SetBool(parameters, true);
        SetGuideVisible(true);
    }

    
    public void Hide()
    {
        SetNotice(false);
        //안내판 비활성화

        SetArrow(ArrowTarget.None);
        //화살표 위치 없음으로 설정

        SetOkButton(false);
        //시작버튼 끄기

        gachaButton.gameObject.SetActive(false);
        //가챠버튼 끄기

        animator.SetBool(parameters, false);
        SetGuideVisible(false);
    }
    //이렇게 HIde,Show를 묶는 이유는 Runner에 다양한 형태에 Hide,Show를 호출할빠에 이렇게 묶어서 호출하는 것이 더 효율적이라고 생각해서 이다.
}
