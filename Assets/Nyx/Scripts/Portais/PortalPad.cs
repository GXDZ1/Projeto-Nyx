using UnityEngine;

namespace Nyx
{
    public class PortalPad : MonoBehaviour
    {
        public MaintenanceLevel level;
        public SpriteRenderer glow;
        public SpriteRenderer core;
        public TextMesh caption;
        public Sprite[] purpleFrames;
        public Sprite[] greenFrames;
        public bool pixelArt;
        public bool runtimeSpawned;
        public PortalSurface surfaceOwner;
        public Vector2 normal = Vector2.left;

        public int Slot { get; private set; }

        public void SetPose(Vector2 centro, Vector2 face)
        {
            if (face.sqrMagnitude > 0.1f)
            {
                normal = face.normalized;
            }
            else
            {
                normal = Vector2.left;
            }

            transform.position = centro + normal * 0.035f;
            float angulo = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        }

        public void SetSlot(int novoSlot)
        {
            Slot = novoSlot;

            if (glow != null)
            {
                glow.enabled = Slot != 0;
                glow.color = Color.white;
            }

            if (core != null)
            {
                core.enabled = !pixelArt && Slot != 0;
                if (!pixelArt)
                {
                    if (Slot == 0)
                    {
                        core.color = new Color(0.21f, 0.27f, 0.36f);
                    }
                    else
                    {
                        core.color = new Color(0.1f, 0.02f, 0.22f);
                    }
                }
            }

            if (caption != null)
            {
                if (Slot == 0)
                {
                    caption.text = "SURFACE";
                }
                else if (Slot == 1)
                {
                    caption.text = "PORTAL VIOLET";
                }
                else
                {
                    caption.text = "PORTAL CYAN";
                }
            }

            Collider2D gatilho = GetComponent<Collider2D>();
            if (gatilho != null)
            {
                gatilho.enabled = Slot != 0;
            }
        }

        void Update()
        {
            if (Slot == 0 || glow == null)
            {
                return;
            }

            if (pixelArt)
            {
                Sprite[] frames = greenFrames;
                if (Slot == 1)
                {
                    frames = purpleFrames;
                }

                if (frames != null && frames.Length > 0)
                {
                    int indice = (int)(Time.time * 6f) % frames.Length;
                    glow.sprite = frames[indice];
                }
                return;
            }

            Color cor = glow.color;
            cor.a = 0.8f + Mathf.Sin(Time.time * 4f) * 0.2f;
            glow.color = cor;
        }

        void OnTriggerStay2D(Collider2D outro)
        {
            if (level == null || Slot == 0)
            {
                return;
            }

            if (outro.GetComponent<Prisoner>() == level.player)
            {
                level.EnterPortal(this);
                return;
            }

            NyxCrate caixa = outro.GetComponentInParent<NyxCrate>();
            if (caixa != null)
            {
                level.EnterPortal(this, caixa);
            }
        }
    }
}
