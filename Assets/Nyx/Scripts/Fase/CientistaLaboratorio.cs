using UnityEngine;

namespace Nyx
{
    public class CientistaLaboratorio : MonoBehaviour
    {
        public MaintenanceLevel level;
        public SpriteRenderer spriteRenderer;
        public Sprite[] idleFrames;
        public Sprite[] startledFrames;
        public Sprite[] walkFrames;
        public bool followPlayer;
        public float moveRange = 2f;
        public float reactionRange = 3.7f;

        private Vector3 posicaoInicial;
        private float assustadoAte;
        private bool observando;

        void Awake()
        {
            posicaoInicial = transform.position;
        }

        void Update()
        {
            if (level == null || level.player == null || spriteRenderer == null)
            {
                return;
            }

            Prisoner jogador = level.player;
            Vector3 posicao = transform.position;
            Vector3 diferenca = jogador.transform.position - posicao;
            bool perto = jogador.body.simulated && Mathf.Abs(diferenca.y) < 1.8f;

            if (!observando && perto && Mathf.Abs(diferenca.x) <= reactionRange)
            {
                observando = true;
                assustadoAte = Time.time + 0.65f;
            }
            else if (observando && (!perto || Mathf.Abs(diferenca.x) > reactionRange + 1.2f))
            {
                observando = false;
            }

            if (observando && Mathf.Abs(diferenca.x) > 0.15f)
            {
                spriteRenderer.flipX = diferenca.x < 0f;
            }

            if (Time.time < assustadoAte)
            {
                MostrarQuadro(startledFrames, 8f);
                return;
            }

            float destinoX = posicaoInicial.x;
            if (followPlayer && observando)
            {
                float distancia = Mathf.Abs(diferenca.x);
                if (distancia > 1.3f)
                {
                    destinoX = jogador.transform.position.x - Mathf.Sign(diferenca.x) * 1.3f;
                }
                else
                {
                    destinoX = posicao.x;
                }
                destinoX = Mathf.Clamp(destinoX, posicaoInicial.x - moveRange, posicaoInicial.x + moveRange);
            }

            if (Mathf.Abs(destinoX - posicao.x) > 0.04f)
            {
                if (!observando)
                {
                    spriteRenderer.flipX = destinoX < posicao.x;
                }
                posicao.x = Mathf.MoveTowards(posicao.x, destinoX, 2.1f * Time.deltaTime);
                transform.position = posicao;
                MostrarQuadro(walkFrames, 8f);
            }
            else
            {
                MostrarQuadro(idleFrames, 2f);
            }
        }

        void MostrarQuadro(Sprite[] frames, float fps)
        {
            if (frames != null && frames.Length > 0)
            {
                int indice = (int)(Time.time * fps) % frames.Length;
                spriteRenderer.sprite = frames[indice];
            }
        }
    }
}
