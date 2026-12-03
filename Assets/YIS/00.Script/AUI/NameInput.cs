using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NameInput : MonoBehaviour
{
   [SerializeField] private TMP_InputField nameField;
    string userName;
    private bool submitted;

    private void Awake()
    {

        userName = nameField.GetComponent<TMP_InputField>().text;
        nameField.onSubmit.AddListener(_ => OnInputEnd());
    }

  

    public void OnInputEnd()
    {
        // Enter 한 번에 onSubmit과 On End Edit가 둘 다 불려 MainScene이 두 번 로드되면
        // 첫 번째 MainScene이 튜토리얼 기록만 남기고 사라지므로 한 번만 넘긴다
        if (submitted) return;
        submitted = true;

        userName = nameField.text;
        PlayerPrefs.SetString("PlayerName", userName);
        SceneChange();
    }

    private void SceneChange()
    {
        SceneManager.LoadScene("MainScene");
    }
}
