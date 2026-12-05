using System;
using DevLib.ServiceLocator;
using UnityEngine;

namespace RYU.Script.Service.GoldService
{
    public class GoldService : MonoBehaviour, IGoldService
    {
        [field:SerializeField] public int Gold { get; private set; }
        public event Action OnChanged;

        private const string GoldKey = "Gold";

        private void Awake()
        {
            ServiceLocator.Register<IGoldService>(this);
            Gold = PlayerPrefs.GetInt(GoldKey, Gold); 
        }

        private void Save()
        {
            PlayerPrefs.SetInt(GoldKey, Gold);
            PlayerPrefs.Save();
        }

        private void OnDestroy()
        {
            ServiceLocator.UnRegister<IGoldService>();
        }

        public void AddGold(int gold)
        {
            Gold += gold;
            Save();
            OnChanged?.Invoke();
            Sound.GameSound.Play(lib => lib.gold);
        }

        public bool RemoveGold(int gold)
        {
            if (Gold >= gold)
            {
                Gold -= gold;
                Save();
                OnChanged?.Invoke();
                return true;
            }
            return false;
        }
    }
}
