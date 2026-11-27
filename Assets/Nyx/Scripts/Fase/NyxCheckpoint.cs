using UnityEngine;

namespace Nyx
{
    public class NyxCheckpoint : MonoBehaviour
    {
        public MaintenanceLevel level;
        public SpriteRenderer markerVisual;
        public Sprite activeSprite;
        public Vector2 spawnOffset = new Vector2(0f, 0.08f);

        void OnTriggerEnter2D(Collider2D outro)
        {
            if (level == null)
            {
                return;
            }

            Prisoner jogador = outro.GetComponentInParent<Prisoner>();
            if (jogador == null)
            {
                return;
            }

            level.SetCheckpoint((Vector2)transform.position + spawnOffset);
            if (markerVisual != null && activeSprite != null)
            {
                markerVisual.sprite = activeSprite;
            }
        }
    }
}
