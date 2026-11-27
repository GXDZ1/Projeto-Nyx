using UnityEngine;

namespace Nyx
{
    public class PrisonerSpriteAnimator : MonoBehaviour
    {
        public Prisoner player;
        public Sprite[] idle;
        public Sprite[] walk;
        public Sprite[] walkBack;
        public Sprite[] idleGun;
        public Sprite[] walkGun;
        public Sprite[] shoot;
        public Sprite jump;
        public Sprite fall;
        public Sprite neckPixel;

        private float tempoTiroAte;

        void Start()
        {
            if (player == null)
            {
                player = GetComponent<Prisoner>();
            }
        }

        public void Fire()
        {
            tempoTiroAte = Time.time + 0.24f;
        }

        void Update()
        {
            if (player == null || player.sprite == null || player.body == null)
            {
                return;
            }

            Sprite quadro = EscolherQuadro();
            if (quadro != null)
            {
                player.sprite.sprite = quadro;
            }

            player.sprite.flipX = player.Facing < 0;

            if (player.visual != null)
            {
                player.visual.localPosition = Vector3.zero;
                player.visual.localScale = Vector3.one * 2f;
                player.visual.localRotation = Quaternion.identity;
            }
        }

        Sprite EscolherQuadro()
        {
            bool usandoPistola = player.firearm != null && player.weapon == player.firearm;
            bool animandoTiro = Time.time < tempoTiroAte && usandoPistola && shoot != null && shoot.Length > 0;

            if (animandoTiro)
            {
                float decorrido = 0.24f - (tempoTiroAte - Time.time);
                int indiceTiro = Mathf.Clamp((int)(decorrido * 12f), 0, shoot.Length - 1);
                return shoot[indiceTiro];
            }

            if (!player.Grounded)
            {
                if (player.body.linearVelocity.y > 0f)
                {
                    return jump;
                }
                return fall;
            }

            bool andando = Mathf.Abs(player.body.linearVelocity.x) > 0.1f;
            Sprite[] listaFrames = null;

            if (andando)
            {
                if (player.WalkingBackward && walkBack != null && walkBack.Length > 0)
                {
                    listaFrames = walkBack;
                }
                else if (walk != null && walk.Length > 0)
                {
                    listaFrames = walk;
                }
                else
                {
                    listaFrames = walkGun;
                }
            }
            else
            {
                if (idle != null && idle.Length > 0)
                {
                    listaFrames = idle;
                }
                else
                {
                    listaFrames = idleGun;
                }
            }

            if (listaFrames == null || listaFrames.Length == 0)
            {
                return null;
            }

            float velocidadeAnim = 3f;
            if (andando)
            {
                velocidadeAnim = 10f;
            }

            int indice = (int)(Time.time * velocidadeAnim) % listaFrames.Length;
            return listaFrames[indice];
        }
    }
}
