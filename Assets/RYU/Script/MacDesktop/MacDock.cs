using System.Collections.Generic;
using KSM._00.Scripts;
using RYU.Script.Stage;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.MacDesktop
{

    public class MacDock : MonoBehaviour
    {
        [SerializeField] private StageSO _stage;
        [SerializeField] private RectTransform _slotTemplate;
        [SerializeField] private float _cropSize = 220f;

        private readonly List<GameObject> _slots = new();

        private void Awake()
        {
            Tower.Tower.StageStarted += Show;
        }

        private void OnDestroy()
        {
            Tower.Tower.StageStarted -= Show;
        }

        private void Start()
        {
            if (_slots.Count == 0) Show(_stage);
        }

        //스테이지가 바뀌면 그 스테이지에 나오는 적 아이콘으로 다시 채운다
        private void Show(StageSO stage)
        {
            foreach (GameObject old in _slots) Destroy(old);
            _slots.Clear();

            var shown = new HashSet<EnemySO>();
            foreach (StageData data in stage.stageDates)
            {
                if (data.enemy == null || !shown.Add(data.enemy)) continue;

                RectTransform slot = Instantiate(_slotTemplate, _slotTemplate.parent);
                Image image = slot.GetComponentInChildren<Image>();
                image.sprite = data.enemy.sprite;
                slot.gameObject.SetActive(true);
                _slots.Add(slot.gameObject);
            }
        }
    }
}
