using DevLib.ServiceLocator;
using RYU.Script.Service.PanelService;
using RYU.Script.Sound;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class Volume : MonoBehaviour
    {
        [SerializeField] private Button volumeCloseButton;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider effectsSlider;
        [SerializeField] private Toggle muteToggle;

        private void Start()
        {
          volumeCloseButton.onClick.AddListener(() => ServiceLocator.Get<IPanelService>().SetVolumePanelActive());
          Bind(masterSlider, SoundSettings.Master);
          Bind(musicSlider, SoundSettings.Music);
          Bind(effectsSlider, SoundSettings.Effects);
          muteToggle.SetIsOnWithoutNotify(SoundSettings.Muted);
          muteToggle.onValueChanged.AddListener(muted => SoundSettings.Muted = muted);
        }

        private static void Bind(Slider slider, string key)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.SetValueWithoutNotify(SoundSettings.Get(key));
            slider.onValueChanged.AddListener(value => SoundSettings.Set(key, value));
        }
    }

}
