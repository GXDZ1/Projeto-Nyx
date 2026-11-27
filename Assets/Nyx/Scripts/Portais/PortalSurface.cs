using UnityEngine;

namespace Nyx
{
    public class PortalSurface : MonoBehaviour
    {
        public BoxCollider2D collider2D;
        public BoxCollider2D solidCollider;
        public BoxCollider2D[] portalFrameColliders;
        public Vector2 fixedNormal = Vector2.left;
        public bool snapToEdge;
        public PortalPad placedPortal;
        public PortalPad violetPortal;
        public PortalPad greenPortal;
        public Sprite[] purpleFrames;
        public Sprite[] greenFrames;
        public bool enabledSurface = true;

        public Vector2 ObterNormalDePosicionamento()
        {
            if (fixedNormal.sqrMagnitude > 0.1f)
            {
                return fixedNormal.normalized;
            }
            return Vector2.left;
        }

        public PortalPad GetPortal(int slot)
        {
            if (slot == 1)
            {
                return violetPortal;
            }
            return greenPortal;
        }

        public void SetPortal(int slot, PortalPad pad)
        {
            if (slot == 1)
            {
                violetPortal = pad;
            }
            else
            {
                greenPortal = pad;
            }
            placedPortal = pad;
        }

        public void ForgetPortal(PortalPad pad)
        {
            if (violetPortal == pad)
            {
                violetPortal = null;
            }
            if (greenPortal == pad)
            {
                greenPortal = null;
            }
            if (placedPortal == pad)
            {
                if (violetPortal != null)
                {
                    placedPortal = violetPortal;
                }
                else
                {
                    placedPortal = greenPortal;
                }
            }
            if (pad != null && pad.surfaceOwner == this)
            {
                pad.surfaceOwner = null;
            }
            RefreshPhysics();
        }

        public void RefreshPhysics()
        {
            if (solidCollider != null)
            {
                solidCollider.enabled = true;
            }
            if (portalFrameColliders != null)
            {
                for (int i = 0; i < portalFrameColliders.Length; i++)
                {
                    if (portalFrameColliders[i] != null)
                    {
                        portalFrameColliders[i].enabled = false;
                    }
                }
            }
        }

        public Vector2 CalcularNormalPortal(Vector2 normalBatida)
        {
            if (snapToEdge && normalBatida.sqrMagnitude > 0.1f)
            {
                return normalBatida.normalized;
            }
            return ObterNormalDePosicionamento();
        }

        public Vector2 CalcularPontoPortal(Vector2 impacto, Vector2 normalBatida)
        {
            if (snapToEdge && normalBatida.sqrMagnitude > 0.1f)
            {
                return impacto;
            }

            BoxCollider2D suporte = solidCollider;
            if (suporte == null)
            {
                suporte = collider2D;
            }
            if (suporte == null)
            {
                return impacto;
            }

            Vector2 normal = ObterNormalDePosicionamento();
            Vector2 centro = suporte.transform.TransformPoint(suporte.offset);
            Vector2 metadeX = suporte.transform.TransformVector(Vector2.right * (suporte.size.x * 0.5f));
            Vector2 metadeY = suporte.transform.TransformVector(Vector2.up * (suporte.size.y * 0.5f));
            Vector2 tangente = new Vector2(-normal.y, normal.x);

            float profundidade = Mathf.Abs(Vector2.Dot(metadeX, normal)) + Mathf.Abs(Vector2.Dot(metadeY, normal));
            float meiaLargura = Mathf.Abs(Vector2.Dot(metadeX, tangente)) + Mathf.Abs(Vector2.Dot(metadeY, tangente));

            float espaco = Mathf.Max(0f, meiaLargura - 1.03f);
            float deslocamento = Mathf.Clamp(Vector2.Dot(impacto - centro, tangente), -espaco, espaco);

            return centro + normal * profundidade + tangente * deslocamento;
        }
    }
}
