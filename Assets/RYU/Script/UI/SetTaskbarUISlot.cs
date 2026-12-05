using System;
using RYU.Script.Charcter;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class SetTaskbarUISlot : MonoBehaviour
    {
        [SerializeField] private CharacterDataSoList charcters;
        [SerializeField] private GameObject icon;

        private void Start()
        {
            SetUI();
        }

        public void SetUI()
        {
            RemoveUI();
            foreach (var charcter in charcters.InDeckDatas)
            {
               var obj = Instantiate(icon, transform);
                //그림·애니메이터는 자식(Sprite)에 둔다. 위치·크기를 움직이는 애니메이션이 레이아웃 자리를 덮어쓰지 않게
                obj.GetComponentInChildren<Image>().sprite = charcter.sprite;
                var animator = obj.GetComponentInChildren<Animator>();
                animator.runtimeAnimatorController = charcter.animatorController;
                foreach (var parameter in animator.parameters)
                    if (parameter.name == "Wait") animator.SetBool("Wait", true);
            }
        }

        public void RemoveUI()
        {
            if (transform.childCount == 0) return;
            for (int i = 0; i < transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }
    }
}
