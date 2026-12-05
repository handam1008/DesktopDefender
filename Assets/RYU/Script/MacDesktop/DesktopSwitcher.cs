using System.Collections.Generic;
using RYU.Script.Stage;
using UnityEngine;

namespace RYU.Script.MacDesktop
{
    //스테이지가 시작되면 그 장에 맞는 바탕화면(맥/리눅스)만 보이게 한다. 두 바탕화면 모두 켜 둬야 독이 적 아이콘을 받는다
    public class DesktopSwitcher : MonoBehaviour
    {
        [SerializeField] private CanvasGroup macDesktop;
        [SerializeField] private CanvasGroup linuxDesktop;
        [SerializeField] private List<StageSO> linuxStages;

        private void Awake()
        {
            Tower.Tower.StageStarted += Switch;
        }

        private void OnDestroy()
        {
            Tower.Tower.StageStarted -= Switch;
        }

        private void Switch(StageSO stage)
        {
            bool linux = linuxStages.Contains(stage);
            macDesktop.alpha = linux ? 0f : 1f;
            linuxDesktop.alpha = linux ? 1f : 0f;
        }
    }
}
