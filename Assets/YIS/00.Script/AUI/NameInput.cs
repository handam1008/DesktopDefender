using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

[Serializable]
public class WordList
{
    public List<string> words;
}

[Serializable]
public class PlayerData
{
    public string name;
}

public class NameInput : MonoBehaviour
{
   [SerializeField] private TMP_InputField nameField;
   [SerializeField] private TextMeshProUGUI waringText;
   [SerializeField] private Button enterButton;   // 이름이 한 글자라도 있어야 눌리는 Enter 버튼
    string userName;
    private bool submitted;

    private List<string> badWords = new List<string>();  // 금지어 목록 저장
    private Coroutine warningRoutine;  
    private string SavePath => Path.Combine(Application.persistentDataPath, "player.json");
    
    private void Awake()
    {
        userName = nameField.GetComponent<TMP_InputField>().text;
        nameField.onSubmit.AddListener(_ => OnInputEnd());
        
        TextAsset textAsset = Resources.Load<TextAsset>("word_list");
        if (textAsset != null)
            badWords = JsonUtility.FromJson<WordList>(textAsset.text).words;
        else
            Debug.LogError("word_list를 찾지 못함");

        waringText.gameObject.SetActive(false);   // 경고는 처음에 꺼 두기

        // 글자가 바뀔 때마다 Enter 버튼을 보이거나 숨김 (SetActive)
        nameField.onValueChanged.AddListener(UpdateEnterButton);
        if (enterButton != null) enterButton.onClick.AddListener(OnInputEnd);

        LoadName();
        UpdateEnterButton(nameField.text);   // 저장된 이름이 채워졌을 수도 있으니 시작 상태도 맞춤
    }

    // 띄어쓰기만 있거나 비어 있으면 false → 버튼 숨김
    private bool HasName(string text) => !string.IsNullOrWhiteSpace(text);

    private void UpdateEnterButton(string text)
    {
        if (enterButton != null) enterButton.gameObject.SetActive(HasName(text));
    }

  

    public void OnInputEnd()
    {
        userName = nameField.text;
        if (!HasName(userName)) return;   // 키보드 엔터는 버튼과 상관없이 들어오니 여기서도 막음
        if (!CheckName(userName))
        {
            ShowWarning();
            return;          // 씬 안 넘어감
        }
        // Enter 한 번에 onSubmit과 On End Edit가 둘 다 불려 MainScene이 두 번 로드되면
        // 첫 번째 MainScene이 튜토리얼 기록만 남기고 사라지므로 한 번만 넘긴다
        if (submitted) return;
        submitted = true;

        PlayerPrefs.SetString("PlayerName", userName);
        SaveName(userName);
        SceneChange();
        
    }

    private void SceneChange()
    {
        SceneManager.LoadScene("MainScene");
    }

    private bool CheckName(string name)
    {
        string n = name.Replace(" ", "").ToLower();   // 띄어쓰기 제거 + 소문자
        foreach (string word in badWords)
        {
            if (n.Contains(word.ToLower())) return false;   // 금지어 있음 → 사용 불가
        }
        return true;            
        
    }
    
    private void ShowWarning()
    {
        if (warningRoutine != null) StopCoroutine(warningRoutine);
        warningRoutine = StartCoroutine(WarningRoutine());
    }

    private IEnumerator WarningRoutine()
    {
        waringText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        waringText.gameObject.SetActive(false);
    }
    
    private void SaveName(string name)
    {
        try
        {
            string json = JsonUtility.ToJson(new PlayerData { name = name }, true);
            File.WriteAllText(SavePath, json);
            Debug.Log("이름 저장 완료: " + SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError("이름 저장 실패: " + e.Message);
        }
    }
    
    private void LoadName()
    {
        if (!File.Exists(SavePath)) return;   // 처음 실행이면 파일이 없음

        try
        {
            string json = File.ReadAllText(SavePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);
            nameField.text = data.name;
        }
        catch (Exception e)
        {
            Debug.LogError("이름 불러오기 실패: " + e.Message);
        }
    }
}
