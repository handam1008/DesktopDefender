using UnityEngine;

[CreateAssetMenu(fileName = "TutorialStepData", menuName = "Tutorial/TutorialData")]
public class TutorialStepData : ScriptableObject
//튜토리얼 설정을 독립적인 에셋 파일로 저장하기 위해서 SO로 만듬
{
    public TutorialData[] steps;//실행할 튜토리어 단계들을 순서대로 저장하는 배열.
}
