using UnityEngine;

namespace Nyx
{
    public class GuardaSeguranca : MonoBehaviour
    {
        public MaintenanceLevel level;
        public SpriteRenderer spriteRenderer;
        public Sprite[] idleFrames;
        public Sprite[] walkFrames;
        public Sprite[] aimFrames;
        public Sprite[] attackFrames;
        public Sprite bulletSprite;
        public float patrolStart;
        public float patrolEnd;
        public float walkSpeed = 1.4f;
        public float detectionRange = 15f;
        [Range(15f, 85f)] public float visionHalfAngle = 60f;
        public float shotCooldown = 2.2f;
        public float health = 75f;
        public bool usesGun;
        public bool frontArmor;
        public Vector2 pursuitRange;
        public bool startsFacingLeft;
        public TextMesh alertMark;
        public SpriteRenderer laserSight;
        public Sprite[] deathFrames;

        // 0 -> Patrulha | 1 -> Perseguir / Atacar (mesma ideia do Esqueleto da aula)
        private int modo = 0;
        private int direcao = 1;
        private bool estaVivo = true;
        private bool andando = false;

        private float proximoTiro;
        private float fimAnimacaoAtaque;
        private float golpeCorpoACorpoEm = -1f;
        private float tempoMorte;
        private int ultimoTotalQuedas;

        private Collider2D colisorGuarda;
        private Color corOriginal = Color.white;
        private LayerMask mascaraVisao = 257; // Layers 0 (Default) e 8 (cenário)

        void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            if (spriteRenderer != null)
            {
                corOriginal = spriteRenderer.color;
            }

            colisorGuarda = GetComponent<Collider2D>();
            if (colisorGuarda != null)
            {
                colisorGuarda.isTrigger = true;
            }

            if (startsFacingLeft)
            {
                direcao = -1;
            }
            else
            {
                direcao = 1;
            }

            if (alertMark != null)
            {
                alertMark.gameObject.SetActive(false);
            }

            proximoTiro = Time.time + 1.2f;
        }

        void Update()
        {
            if (level == null || level.player == null || level.completed)
            {
                return;
            }

            if (!estaVivo)
            {
                AnimarMorte();
                return;
            }

            bool guardaFixo = Mathf.Abs(patrolEnd - patrolStart) < 0.1f;

            if (ultimoTotalQuedas != level.falls)
            {
                ultimoTotalQuedas = level.falls;
                modo = 0;
            }

            Vector2 posicaoJogador = level.player.GetBodyCenter();
            bool veJogador = ConsegueVerJogador(posicaoJogador);

            if (veJogador)
            {
                modo = 1;
                OlharPara(posicaoJogador);
            }
            else
            {
                modo = 0;
            }

            if (alertMark != null)
            {
                alertMark.gameObject.SetActive(modo == 1);
            }

            AtualizarLaser(veJogador, posicaoJogador);

            float distanciaX = Mathf.Abs(posicaoJogador.x - transform.position.x);
            float diferencaAltura = Mathf.Abs(level.player.transform.position.y - transform.position.y);

            bool podeAtirar = usesGun && veJogador && (guardaFixo || (distanciaX <= 5.2f && diferencaAltura < 1.2f));
            bool podeGolpear = !usesGun && veJogador && distanciaX < 1.2f && Mathf.Abs(posicaoJogador.y - (transform.position.y + 1.05f)) < 0.8f;

            andando = false;

            if (golpeCorpoACorpoEm > 0f && Time.time >= golpeCorpoACorpoEm)
            {
                golpeCorpoACorpoEm = -1f;
                if (podeGolpear)
                {
                    level.Respawn("O guarda acertou o golpe. Fique fora do alcance quando ele se preparar.");
                }
            }

            if (podeAtirar)
            {
                if (Time.time >= proximoTiro)
                {
                    AtirarEm(posicaoJogador);
                    proximoTiro = Time.time + shotCooldown;
                    fimAnimacaoAtaque = Time.time + 0.28f;
                }
                else if (!guardaFixo && distanciaX > 3.1f && Time.time >= fimAnimacaoAtaque)
                {
                    andando = MoverNoChao(level.player.transform.position.x, walkSpeed * 1.6f);
                }
            }
            else if (podeGolpear)
            {
                if (Time.time >= proximoTiro)
                {
                    proximoTiro = Time.time + 0.75f;
                    fimAnimacaoAtaque = Time.time + 0.36f;
                    golpeCorpoACorpoEm = Time.time + 0.20f;
                }
            }
            else if (modo == 1 && !guardaFixo)
            {
                andando = MoverNoChao(level.player.transform.position.x, walkSpeed * 1.6f);
            }
            else if (modo == 0 && !guardaFixo)
            {
                Patrulhar();
            }

            AtualizarAnimacao(podeAtirar || podeGolpear);
        }

        public void TakeDamage(float amount, Vector2 direcaoTiro)
        {
            if (!estaVivo || amount <= 0f)
            {
                return;
            }

            bool acertouEscudoFrontal = frontArmor && (direcaoTiro.x * direcao) < -0.15f;
            if (acertouEscudoFrontal)
            {
                health -= amount * 0.25f;
            }
            else
            {
                health -= amount;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.red;
                Invoke("NormalizarCor", 0.12f);
            }

            if (health <= 0f)
            {
                IniciarMorte();
            }
        }

        void NormalizarCor()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = corOriginal;
            }
        }

        void IniciarMorte()
        {
            estaVivo = false;
            tempoMorte = 0f;

            if (alertMark != null)
            {
                alertMark.gameObject.SetActive(false);
            }
            if (laserSight != null)
            {
                laserSight.enabled = false;
            }
            if (colisorGuarda != null)
            {
                colisorGuarda.enabled = false;
            }
            if (GameManager.instancia != null)
            {
                GameManager.instancia.RegistrarInimigoDerrotado();
            }
        }

        void AnimarMorte()
        {
            if (deathFrames == null || deathFrames.Length == 0 || spriteRenderer == null)
            {
                gameObject.SetActive(false);
                return;
            }

            tempoMorte += Time.deltaTime;
            int indice = (int)(tempoMorte / 0.09f);
            if (indice >= deathFrames.Length)
            {
                gameObject.SetActive(false);
                return;
            }
            spriteRenderer.sprite = deathFrames[indice];
        }

        bool ConsegueVerJogador(Vector2 posicaoJogador)
        {
            float alturaOlhos = 1.2f;
            if (laserSight != null)
            {
                alturaOlhos = 0.2f;
            }

            Vector2 olhos = (Vector2)transform.position + Vector2.up * alturaOlhos;
            Vector2 diferenca = posicaoJogador - olhos;
            float distancia = diferenca.magnitude;

            if (!level.player.body.simulated || distancia > detectionRange || distancia < 0.01f)
            {
                return false;
            }

            Vector2 direcaoVisao = diferenca / distancia;
            if (modo == 0 && (direcaoVisao.x * direcao) < Mathf.Cos(visionHalfAngle * Mathf.Deg2Rad))
            {
                return false;
            }

            RaycastHit2D[] acertos = Physics2D.RaycastAll(olhos, direcaoVisao, distancia, mascaraVisao);
            for (int i = 0; i < acertos.Length; i++)
            {
                Collider2D colisor = acertos[i].collider;
                if (colisor == null || colisor.isTrigger || colisor.transform.IsChildOf(transform))
                {
                    continue;
                }
                return colisor.attachedRigidbody == level.player.body;
            }

            return true;
        }

        void OlharPara(Vector2 alvo)
        {
            if (Mathf.Abs(alvo.x - transform.position.x) > 0.05f)
            {
                if (alvo.x > transform.position.x)
                {
                    direcao = 1;
                }
                else
                {
                    direcao = -1;
                }
            }
        }

        void Patrulhar()
        {
            float esquerda = Mathf.Min(patrolStart, patrolEnd);
            float direita = Mathf.Max(patrolStart, patrolEnd);

            if (direita - esquerda < 0.1f)
            {
                return;
            }

            if (transform.position.x <= esquerda + 0.04f)
            {
                direcao = 1;
            }
            else if (transform.position.x >= direita - 0.04f)
            {
                direcao = -1;
            }

            float destinoX = esquerda;
            if (direcao > 0)
            {
                destinoX = direita;
            }

            andando = MoverNoChao(destinoX, walkSpeed);
            if (!andando)
            {
                direcao = -direcao;
            }
        }

        bool MoverNoChao(float destinoX, float velocidade)
        {
            if (pursuitRange.y > pursuitRange.x)
            {
                destinoX = Mathf.Clamp(destinoX, pursuitRange.x, pursuitRange.y);
            }

            Vector2 atual = transform.position;
            float diferenca = destinoX - atual.x;
            if (Mathf.Abs(diferenca) < 0.025f)
            {
                return false;
            }

            float lado = Mathf.Sign(diferenca);
            if (lado > 0f)
            {
                direcao = 1;
            }
            else
            {
                direcao = -1;
            }

            float proximoX = Mathf.MoveTowards(atual.x, destinoX, velocidade * Time.deltaTime);
            float passo = Mathf.Abs(proximoX - atual.x);

            // Verifica se há parede à frente
            RaycastHit2D[] paredes = Physics2D.RaycastAll(atual + Vector2.up * 0.6f, Vector2.right * lado, passo + 0.38f, mascaraVisao);
            for (int i = 0; i < paredes.Length; i++)
            {
                Collider2D col = paredes[i].collider;
                if (col == null || col.isTrigger || col.transform.IsChildOf(transform))
                {
                    continue;
                }
                if (col.attachedRigidbody != level.player.body)
                {
                    return false;
                }
            }

            // Verifica se ainda existe chão à frente para não cair em buracos
            Vector2 peAFrente = new Vector2(proximoX + lado * 0.24f, atual.y + 0.22f);
            RaycastHit2D[] pisos = Physics2D.RaycastAll(peAFrente, Vector2.down, 0.45f, mascaraVisao);
            for (int i = 0; i < pisos.Length; i++)
            {
                RaycastHit2D piso = pisos[i];
                if (piso.collider == null || piso.collider.isTrigger)
                {
                    continue;
                }
                if (piso.fraction > 0f && piso.normal.y >= 0.55f && piso.collider.attachedRigidbody != level.player.body)
                {
                    transform.position = new Vector3(proximoX, atual.y, transform.position.z);
                    return true;
                }
            }

            return false;
        }

        Vector2 PosicaoCanoArma()
        {
            float altura = 1.15f;
            if (laserSight != null)
            {
                altura = 0.2f;
            }
            return (Vector2)transform.position + new Vector2(direcao * 0.55f, altura);
        }

        void AtirarEm(Vector2 alvo)
        {
            if (bulletSprite == null)
            {
                return;
            }

            Vector2 inicio = PosicaoCanoArma();
            Vector2 direcaoTiro = (alvo - inicio).normalized;

            GameObject objetoTiro = new GameObject("Tiro do guarda");
            SpriteRenderer renderTiro = objetoTiro.AddComponent<SpriteRenderer>();
            renderTiro.sprite = bulletSprite;
            renderTiro.sortingOrder = 15;

            ProjetilGuarda projetil = objetoTiro.AddComponent<ProjetilGuarda>();
            projetil.Initialize(level, transform, inicio, direcaoTiro, bulletSprite);
        }

        void AtualizarLaser(bool veJogador, Vector2 alvo)
        {
            if (laserSight == null || laserSight.sprite == null)
            {
                return;
            }

            laserSight.enabled = veJogador;
            if (!veJogador)
            {
                return;
            }

            Vector2 inicio = PosicaoCanoArma();
            Vector2 vetor = alvo - inicio;
            float angulo = Mathf.Atan2(vetor.y, vetor.x) * Mathf.Rad2Deg;

            laserSight.transform.position = inicio + vetor * 0.5f;
            laserSight.transform.rotation = Quaternion.Euler(0f, 0f, angulo);

            Vector2 tamanho = laserSight.sprite.bounds.size;
            laserSight.transform.localScale = new Vector3(vetor.magnitude / tamanho.x, 0.045f / tamanho.y, 1f);
        }

        void AtualizarAnimacao(bool mirando)
        {
            if (spriteRenderer == null)
            {
                return;
            }

            spriteRenderer.flipX = direcao < 0;

            Sprite[] frames = idleFrames;
            float fps = 2f;

            if (Time.time < fimAnimacaoAtaque && attackFrames != null && attackFrames.Length > 0)
            {
                frames = attackFrames;
                fps = 14f;
            }
            else if (andando && walkFrames != null && walkFrames.Length > 0)
            {
                frames = walkFrames;
                fps = 8f;
            }
            else if (mirando && aimFrames != null && aimFrames.Length > 0)
            {
                frames = aimFrames;
                fps = 4f;
            }
            else if (mirando && idleFrames != null && idleFrames.Length > 0)
            {
                frames = idleFrames;
                fps = 3f;
            }

            if (frames == null || frames.Length == 0)
            {
                return;
            }

            int indice = Mathf.FloorToInt(Time.time * fps) % frames.Length;
            spriteRenderer.sprite = frames[indice];
        }
    }
}
