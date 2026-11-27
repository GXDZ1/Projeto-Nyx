using UnityEngine;

namespace Nyx
{
    public class NyxCrusherTrap : MonoBehaviour
    {
        public MaintenanceLevel level;
        public SpriteRenderer warningLight;
        public SpriteRenderer rod;
        public float rodAnchorY;
        public float topY = 3.6f;
        public float bottomY = 0.55f;
        public float restSeconds = 1.8f;
        public float warningSeconds = 0.55f;
        public float dropSeconds = 0.3f;
        public float holdSeconds = 0.48f;
        public float riseSeconds = 0.36f;
        public float phaseOffset;

        private Collider2D colisorPerigo;
        private bool ativo;

        void Awake()
        {
            colisorPerigo = GetComponent<Collider2D>();
            if (colisorPerigo != null)
            {
                colisorPerigo.isTrigger = true;
            }
            AtualizarHaste();
        }

        void Update()
        {
            float cicloTotal = restSeconds + warningSeconds + dropSeconds + holdSeconds + riseSeconds;
            float tempoCiclo = (Time.time + phaseOffset) % cicloTotal;
            float y = topY;
            ativo = false;

            if (tempoCiclo < restSeconds)
            {
                EsconderAviso();
            }
            else if (tempoCiclo < restSeconds + warningSeconds)
            {
                if (warningLight != null)
                {
                    warningLight.enabled = true;
                    warningLight.color = Color.Lerp(Color.white, Color.red, Mathf.PingPong(Time.time * 5f, 1f));
                }
            }
            else if (tempoCiclo < restSeconds + warningSeconds + dropSeconds)
            {
                float progresso = Mathf.Clamp01((tempoCiclo - restSeconds - warningSeconds) / dropSeconds);
                y = Mathf.Lerp(topY, bottomY, progresso * progresso);
                ativo = true;
                EsconderAviso();
            }
            else if (tempoCiclo < restSeconds + warningSeconds + dropSeconds + holdSeconds)
            {
                y = bottomY;
                ativo = true;
                EsconderAviso();
            }
            else
            {
                float inicioSubida = restSeconds + warningSeconds + dropSeconds + holdSeconds;
                float progressoSubida = (tempoCiclo - inicioSubida) / riseSeconds;
                y = Mathf.Lerp(bottomY, topY, progressoSubida);
                ativo = progressoSubida < 0.7f;
                EsconderAviso();
            }

            transform.position = new Vector3(transform.position.x, y, transform.position.z);
            AtualizarHaste();

            if (colisorPerigo != null)
            {
                colisorPerigo.enabled = ativo;
            }
        }

        void AtualizarHaste()
        {
            if (rod == null || rod.sprite == null)
            {
                return;
            }

            float topoCabeca = transform.position.y + 0.42f;
            float comprimento = Mathf.Max(0.02f, rodAnchorY - topoCabeca);
            rod.transform.position = new Vector3(transform.position.x, rodAnchorY - comprimento * 0.5f, transform.position.z);

            Vector3 escala = rod.transform.localScale;
            rod.transform.localScale = new Vector3(escala.x, comprimento / rod.sprite.bounds.size.y, escala.z);
        }

        void EsconderAviso()
        {
            if (warningLight == null)
            {
                return;
            }
            warningLight.enabled = false;
            warningLight.color = Color.white;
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
            if (ativo && level != null && outro.GetComponentInParent<Prisoner>() == level.player)
            {
                level.Respawn("O esmagador pegou você. Espere a haste subir antes de passar.");
            }
        }
    }
}
