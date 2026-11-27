using UnityEngine;

namespace Nyx
{
    public class NyxDamageZone : MonoBehaviour
    {
        public MaintenanceLevel level;
        public string deathMessage = "Você caiu no ácido.";

        private Collider2D zona;

        void Awake()
        {
            zona = GetComponent<Collider2D>();
        }

        void FixedUpdate()
        {
            if (level == null || level.player == null || zona == null || !zona.enabled)
            {
                return;
            }

            Prisoner jogador = level.player;
            if (!jogador.body.simulated || jogador.bodyCollider == null)
            {
                return;
            }

            if (zona.bounds.Intersects(jogador.bodyCollider.bounds))
            {
                level.Respawn(deathMessage);
            }
        }
    }
}
