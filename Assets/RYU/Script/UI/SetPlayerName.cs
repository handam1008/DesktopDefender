using System;
using TMPro;
using UnityEngine;

namespace RYU.Script.UI
{
    public class SetPlayerName : MonoBehaviour
    {
        private TextMeshProUGUI _name;

        private void Awake()
        {
            _name = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
           var name =  PlayerPrefs.GetString("PlayerName");
           _name.text = name;
        }
    }
}