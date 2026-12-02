using Assets.PJW._0._4Clean_Up_Code;
using RYU.Script.Charcter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class GachaRealResultDisplayMoudule : MonoBehaviour,IGachaEnterModule,IGachaMarkModule,IGachaExitModule
{
    [SerializeField] private GameObject resultUi;

    [SerializeField] private Image imageUI;

    [SerializeField] private TextMeshProUGUI textUI;


    public async void Init()
    {
        resultUi.SetActive(true);

        await Task.Delay(4*100*6);

        
    }

    public void Enter()
    {
    }

    public void Mark(CharacterDataSO characterDataSO)
    {
        Debug.Log($"{characterDataSO.Name}");
        imageUI.sprite = characterDataSO.sprite;
        textUI.text = $"{characterDataSO.charcterRank}";
    }

    public void ReturnToMain() => SceneManager.LoadScene("MainScene");

    public void Exit()
    {
        resultUi.SetActive(false);
    }
}
