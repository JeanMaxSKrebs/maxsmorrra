using UnityEngine;

namespace MAXSMORRA.Monsters
{
    [DisallowMultipleComponent]
    public class MonsterProceduralAnimator : MonoBehaviour
    {
        [SerializeField] private float idleSpeed = 1.8f;
        [SerializeField] private float idleAmount = 0.035f;
        [SerializeField] private float jumpAmount = 0.08f;
        [SerializeField] private float attackAmount = 18f;

        private Vector3 startPosition;
        private Vector3 startScale;
        private float phase;

        private void Awake()
        {
            startPosition = transform.localPosition;
            startScale = transform.localScale;
            phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            float time = Time.time * idleSpeed + phase;
            transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(time) * idleAmount);
            transform.localScale = startScale * (1f + Mathf.Sin(time * 0.5f) * 0.012f);
        }

        public void PlayJump()
        {
            StopAllCoroutines();
            StartCoroutine(PlayJumpRoutine());
        }

        public void PlayAttack()
        {
            StopAllCoroutines();
            StartCoroutine(PlayAttackRoutine());
        }

        private System.Collections.IEnumerator PlayJumpRoutine()
        {
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                float curve = Mathf.Sin((t / 0.5f) * Mathf.PI);
                transform.localPosition = startPosition + Vector3.up * (curve * jumpAmount);
                yield return null;
            }
            transform.localPosition = startPosition;
        }

        private System.Collections.IEnumerator PlayAttackRoutine()
        {
            for (float t = 0f; t < 0.24f; t += Time.deltaTime)
            {
                float curve = Mathf.Sin((t / 0.24f) * Mathf.PI);
                transform.localRotation = Quaternion.Euler(0f, 0f, curve * attackAmount);
                yield return null;
            }
            transform.localRotation = Quaternion.identity;
        }

        private void OnValidate()
        {
            idleAmount = Mathf.Clamp(idleAmount, 0f, 0.2f);
            jumpAmount = Mathf.Clamp(jumpAmount, 0f, 0.5f);
        }
    }
}
