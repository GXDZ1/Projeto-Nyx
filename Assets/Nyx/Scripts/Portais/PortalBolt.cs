using UnityEngine;

namespace Nyx
{
    public class PortalBolt : MonoBehaviour
    {
        private MaintenanceLevel level;
        private PortalSurface surface;
        private Vector2 impactoLocal;
        private Vector2 pontoPortalLocal;
        private Vector2 normalLocal;
        private int slot;
        private float velocidade = 12f;

        public void Launch(MaintenanceLevel fase, PortalSurface alvo, Vector2 inicio, Vector2 impacto, Vector2 pontoPortal, Vector2 face, int slotPortal)
        {
            level = fase;
            surface = alvo;
            slot = slotPortal;

            transform.position = inicio;
            Vector2 direcao = impacto - inicio;
            if (direcao.sqrMagnitude > 0.001f)
            {
                transform.right = direcao.normalized;
            }

            impactoLocal = surface.transform.InverseTransformPoint(impacto);
            pontoPortalLocal = surface.transform.InverseTransformPoint(pontoPortal);
            normalLocal = surface.transform.InverseTransformDirection(face);
        }

        void Update()
        {
            if (surface == null || level == null)
            {
                Destroy(gameObject);
                return;
            }

            Vector2 impacto = surface.transform.TransformPoint(impactoLocal);
            Vector2 proximo = Vector2.MoveTowards(transform.position, impacto, velocidade * Time.deltaTime);

            if (proximo != (Vector2)transform.position)
            {
                transform.right = (proximo - (Vector2)transform.position).normalized;
            }

            transform.position = proximo;

            if (Vector2.Distance(impacto, proximo) > 0.02f)
            {
                return;
            }

            Vector2 pontoPortal = surface.transform.TransformPoint(pontoPortalLocal);
            Vector2 normal = surface.transform.TransformDirection(normalLocal).normalized;
            level.PlacePortal(surface, slot, pontoPortal, normal);
            Destroy(gameObject);
        }
    }
}
