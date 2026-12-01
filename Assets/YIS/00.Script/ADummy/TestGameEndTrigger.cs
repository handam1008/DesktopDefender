using DevLib.ServiceLocator;
using RYU.Script.Service.GoldService;
using RYU.Script.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class TestGameEndTrigger : MonoBehaviour
{
    [Header("스테이지 종류, 해금 관련")]
    [SerializeField] private GameObject stageParent;
    [SerializeField] private NetworkStageWindow _network;

    [Header("게임 결과 관련")]
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private TextMeshProUGUI vicotryText;


    public void End(int gold)
    {
      IGoldService goldService = ServiceLocator.Get<IGoldService>();
      goldService.AddGold(gold);
      vicotryText.SetText($"+{gold} \uACE8\uB4DC\n\uBCF4\uC720 \uACE8\uB4DC {goldService.Gold}");
      _victoryPanel.SetActive(true);
    }

    public void Lose()
    {
        foreach (Transform child in stageParent.transform) child.gameObject.SetActive(false);
        foreach (var unit in FindObjectsByType<AbstractUnit>(FindObjectsSortMode.None)) Destroy(unit.gameObject);
        _network.OnStageFailed();
    }

    private void StageUnlock()
    {


        _network.OnStageCleared();
        GameLoopManager.Instance.ChangeState(CurrentGameType.Prepare);


    }

    

    public void ConfirmVictory()
    {
        if (!_victoryPanel.activeSelf) return;
        foreach(Transform child in stageParent.transform) child.gameObject.SetActive(false);
        _victoryPanel.SetActive(false);
        foreach (var unit in FindObjectsByType<AbstractUnit>(FindObjectsSortMode.None)) Destroy(unit.gameObject);
        StageUnlock();

    }
}
