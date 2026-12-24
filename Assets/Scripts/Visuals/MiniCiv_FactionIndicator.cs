using UnityEngine;

namespace MiniCiv.Visuals
{
    public class MiniCiv_FactionIndicator : MonoBehaviour
    {
        private LineRenderer lr;
        public float rotationSpeed = 90f;
        public float pulseSpeed = 4f;
        public float baseRadius = 0.65f;
        public float pulseAmount = 0.08f;

        void Start()
        {
            lr = GetComponent<LineRenderer>();
        }

        void Update()
        {
            if (lr == null) return;
            
            // Hiệu ứng xoay
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

            // Hiệu ứng nhịp đập (Pulsing)
            float radius = baseRadius + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            
            int segments = lr.positionCount;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2 / segments;
                lr.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius));
            }
        }
    }
}
