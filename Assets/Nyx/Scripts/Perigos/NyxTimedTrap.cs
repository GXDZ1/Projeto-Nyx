using UnityEngine;

namespace Nyx
{
    public class NyxTimedTrap : MonoBehaviour
    {
        public MaintenanceLevel level;
        public SpriteRenderer dangerSprite;
        public SpriteRenderer warningSprite;
        public Sprite[] dangerFrames;
        public float warningSeconds = 0.55f;
        public float activeSeconds = 0.85f;
        public float restSeconds = 2.2f;
        public float phaseOffset;

        private Collider2D colisorPerigo;
        private Collider2D colisorBarreira;

        void Awake()
        {
            Collider2D[] colisores = GetComponents<Collider2D>();
            for (int i = 0; i < colisores.Length; i++)
            {
                if (colisores[i].isTrigger)
                {
                    colisorPerigo = colisores[i];
                }
                else
                {
                    colisorBarreira = colisores[i];
                }
            }

            if (colisorPerigo != null)
            {
                colisorPerigo.isTrigger = true;
            }
        }

        void Update()
        {
            float cicloTotal = warningSeconds + activeSeconds + restSeconds;
            float tempoCiclo = (Time.time + phaseOffset) % cicloTotal;
            bool avisando = tempoCiclo >= restSeconds && tempoCiclo < restSeconds + warningSeconds;
            bool ativo = tempoCiclo >= restSeconds + warningSeconds;

            if (colisorPerigo != null)
            {
                colisorPerigo.enabled = ativo;
            }
            if (colisorBarreira != null)
            {
                colisorBarreira.enabled = ativo;
            }

            if (dangerSprite != null)
            {
                dangerSprite.enabled = ativo;
                if (ativo && dangerFrames != null && dangerFrames.Length > 0)
                {
                    int quadro = Mathf.FloorToInt(Time.time * 10f) % dangerFrames.Length;
                    dangerSprite.sprite = dangerFrames[quadro];
                }
            }

            if (warningSprite != null)
            {
                warningSprite.enabled = avisando;
                if (avisando)
                {
                    warningSprite.color = Color.Lerp(Color.white, Color.red, Mathf.PingPong(Time.time * 4f, 1f));
                }
                else
                {
                    warningSprite.color = Color.white;
                }
            }
        }

        void OnTriggerEnter2D(Collider2D outro)
        {
            VerificarDano(outro);
        }

        void OnTriggerStay2D(Collider2D outro)
        {
            VerificarDano(outro);
        }

        void VerificarDano(Collider2D outro)
        {
            if (colisorPerigo != null && colisorPerigo.enabled && level != null && outro.GetComponentInParent<Prisoner>() == level.player)
            {
                level.Respawn("A armadilha atingiu você.");
            }
        }
    }
}
