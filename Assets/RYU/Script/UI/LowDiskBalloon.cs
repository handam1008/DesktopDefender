using RYU.Script.Tower;
using UnityEngine;

namespace RYU.Script.UI
{
    public class LowDiskBalloon : MonoBehaviour
    {
        [SerializeField] private TowerHealth tower;
        [SerializeField] private GameObject balloon;
        [SerializeField, Range(0f, 1f)] private float warnRatio = 0.7f;
        [SerializeField] private float showTime = 6f;

        private bool _warned;
        private float _hideTime;

        private void Update()
        {
            if (!tower) return;
            bool inBattle = tower.isActiveAndEnabled;
            bool low = inBattle && tower.VirusRatio >= warnRatio;

            if (low && !_warned)
            {
                balloon.SetActive(true);
                _hideTime = Time.unscaledTime + showTime;
            }
            _warned = low;

            if (balloon.activeSelf && (!inBattle || Time.unscaledTime >= _hideTime))
                balloon.SetActive(false);
        }

        public void Close()
        {
            balloon.SetActive(false);
        }
    }
}
