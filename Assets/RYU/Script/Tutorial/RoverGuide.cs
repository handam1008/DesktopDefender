using UnityEngine;

namespace RYU.Script.Tutorial
{
    public class RoverGuide : MonoBehaviour
    {
        private readonly int Talking = Animator.StringToHash("Talking");
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void StartTalking()
        {
            _animator.SetBool(Talking, true);
        }

        public void StopTalking()
        {
            _animator.SetBool(Talking, false);
        }
    }
}
