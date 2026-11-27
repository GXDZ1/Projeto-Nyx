using UnityEngine;

namespace Nyx
{
    public class NyxFireHazard : MonoBehaviour
    {
        public SpriteRenderer fireRenderer;
        public MaintenanceLevel level;
        public Sprite[] frames;

        private int deslocamentoQuadro;

        void Start()
        {
            if (fireRenderer == null)
            {
                fireRenderer = GetComponent<SpriteRenderer>();
            }

            if (fireRenderer != null && frames != null && frames.Length > 0)
            {
                fireRenderer.sprite = frames[0];
            }

            deslocamentoQuadro = Mathf.Abs(Mathf.RoundToInt(transform.position.x * 7f));
        }

        void Update()
        {
            if (fireRenderer != null && frames != null && frames.Length > 0)
            {
                int indice = (Mathf.FloorToInt(Time.time * 10f) + deslocamentoQuadro) % frames.Length;
                fireRenderer.sprite = frames[indice];
            }
        }

        void OnTriggerEnter2D(Collider2D outro)
        {
            if (level != null && outro.GetComponent<Prisoner>() != null)
            {
                level.Respawn("Você encostou no fogo.");
            }
        }
    }
}
