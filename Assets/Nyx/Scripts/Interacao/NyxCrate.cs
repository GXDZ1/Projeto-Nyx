using UnityEngine;

namespace Nyx
{
    public class NyxCrate : MonoBehaviour
    {
        private static PhysicsMaterial2D materialCaixa;
        private Rigidbody2D rigCaixa;
        private Collider2D colisorCaixa;
        private PortalPad saidaAnterior;
        private float disponivelEm;
        private float empurrandoAte;
        private float direcaoEmpurrao;

        public Rigidbody2D Body
        {
            get { return rigCaixa; }
        }

        public Collider2D Collider
        {
            get { return colisorCaixa; }
        }

        void Awake()
        {
            rigCaixa = GetComponent<Rigidbody2D>();
            if (rigCaixa == null)
            {
                rigCaixa = gameObject.AddComponent<Rigidbody2D>();
            }
            colisorCaixa = GetComponent<Collider2D>();

            rigCaixa.bodyType = RigidbodyType2D.Dynamic;
            rigCaixa.mass = 1.4f;
            rigCaixa.gravityScale = 2f;
            rigCaixa.constraints = RigidbodyConstraints2D.FreezeRotation;
            rigCaixa.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rigCaixa.interpolation = RigidbodyInterpolation2D.Interpolate;
            rigCaixa.linearDamping = 2.6f;
            rigCaixa.angularDamping = 1f;

            if (materialCaixa == null)
            {
                materialCaixa = new PhysicsMaterial2D("AtritoCaixaNyx");
                materialCaixa.friction = 0.72f;
                materialCaixa.bounciness = 0f;
            }

            BoxCollider2D[] colisores = GetComponents<BoxCollider2D>();
            for (int i = 0; i < colisores.Length; i++)
            {
                colisores[i].isTrigger = false;
                colisores[i].edgeRadius = 0.02f;
                colisores[i].sharedMaterial = materialCaixa;
            }

            gameObject.layer = 8;
        }

        void FixedUpdate()
        {
            if (rigCaixa == null)
            {
                return;
            }

            Vector2 velocidade = rigCaixa.linearVelocity;
            velocidade.x = Mathf.Clamp(velocidade.x, -3.5f, 3.5f);

            if (Mathf.Abs(velocidade.x) < 0.035f)
            {
                velocidade.x = 0f;
            }

            rigCaixa.linearVelocity = velocidade;
        }

        public void Push(float direcao)
        {
            if (rigCaixa == null || Mathf.Abs(direcao) < 0.01f)
            {
                return;
            }

            direcaoEmpurrao = Mathf.Sign(direcao);
            empurrandoAte = Time.time + 0.14f;
            rigCaixa.WakeUp();
            rigCaixa.AddForce(Vector2.right * direcaoEmpurrao * 24f, ForceMode2D.Force);
        }

        public bool CanEnterPortal(PortalPad origem)
        {
            if (rigCaixa == null || colisorCaixa == null || Time.time < disponivelEm)
            {
                return false;
            }

            if (saidaAnterior != null)
            {
                Collider2D gatilho = saidaAnterior.GetComponent<Collider2D>();
                if (gatilho != null && gatilho.enabled && gatilho.bounds.Intersects(colisorCaixa.bounds))
                {
                    return false;
                }
                saidaAnterior = null;
            }

            Vector2 normal = origem.normal;
            Vector2 distancia = (Vector2)colisorCaixa.bounds.center - (Vector2)origem.transform.position;
            if (Vector2.Dot(distancia, normal) < 0f)
            {
                return false;
            }

            bool entrandoPorVelocidade = Vector2.Dot(rigCaixa.linearVelocity, normal) < -0.05f;
            bool caindoNoChao = normal.y > 0.7f && rigCaixa.linearVelocity.y <= 0.05f;
            bool sendoEmpurrada = Time.time < empurrandoAte && (direcaoEmpurrao * normal.x) < -0.5f;

            return entrandoPorVelocidade || caindoNoChao || sendoEmpurrada;
        }

        public void ExitPortal(PortalPad destino, Vector2 ponto, Vector2 velocidade)
        {
            saidaAnterior = destino;
            disponivelEm = Time.time + 0.6f;
            empurrandoAte = 0f;

            rigCaixa.position = ponto;
            transform.position = new Vector3(ponto.x, ponto.y, transform.position.z);
            rigCaixa.linearVelocity = velocidade;
            rigCaixa.WakeUp();
        }
    }
}
