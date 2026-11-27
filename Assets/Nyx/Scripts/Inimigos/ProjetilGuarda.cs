using UnityEngine;

namespace Nyx
{
    public class ProjetilGuarda : MonoBehaviour
    {
        private MaintenanceLevel level;
        private Transform atirador;
        private Vector2 direcao;
        private float velocidade = 8f;
        private float alcanceRestante = 18f;

        public void Initialize(MaintenanceLevel fase, Transform origem, Vector2 inicio, Vector2 sentido, Sprite sprite)
        {
            level = fase;
            atirador = origem;
            direcao = sentido.normalized;
            alcanceRestante = 18f;

            transform.position = inicio;
            transform.right = direcao;
            transform.localScale = Vector3.one * 1.25f;

            SpriteRenderer renderizador = GetComponent<SpriteRenderer>();
            if (renderizador != null)
            {
                renderizador.sprite = sprite;
            }
        }

        void Update()
        {
            if (level == null || level.player == null || alcanceRestante <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float distancia = Mathf.Min(velocidade * Time.deltaTime, alcanceRestante);
            Vector2 inicio = transform.position;
            RaycastHit2D[] acertos = Physics2D.RaycastAll(inicio, direcao, distancia);

            for (int i = 0; i < acertos.Length; i++)
            {
                RaycastHit2D acerto = acertos[i];
                if (acerto.collider == null || acerto.collider.isTrigger)
                {
                    continue;
                }
                if (atirador != null && acerto.collider.transform.IsChildOf(atirador))
                {
                    continue;
                }

                Prisoner jogador = acerto.collider.GetComponentInParent<Prisoner>();
                if (jogador == level.player)
                {
                    level.Respawn("Você foi atingido pelo guarda.");
                }

                Destroy(gameObject);
                return;
            }

            transform.position = inicio + direcao * distancia;
            alcanceRestante -= distancia;

            if (alcanceRestante <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}
