using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Jogador : MonoBehaviour
{
    public float velocidade = 6f;
    public float forcaPulo = 12f;
    public Rigidbody2D rig;
    public SpriteRenderer sprite;
    public Animator animador;
    public GameObject armaPortal;
    public GameObject pistola;

    [Header("Sprites simples (opcional se usar Animator)")]
    public Sprite spriteParado;
    public Sprite spritePulando;
    public Sprite[] spritesAndando;

    float direcaoX;
    int lado = 1;
    bool noChao;
    bool estaNoChao;
    bool querPular;
    bool usandoPistola;

    void Start()
    {
        if (rig == null) rig = GetComponent<Rigidbody2D>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if (animador == null) animador = GetComponent<Animator>();

        if (rig != null)
        {
            rig.gravityScale = 2f;
            rig.freezeRotation = true;
            rig.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }

        EquiparPistola(false);
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (teclado == null) return;

        if (GameManager.instancia != null && GameManager.instancia.jogoFinalizado)
        {
            direcaoX = 0f;
            return;
        }

        if (teclado.f5Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // Movimento esquerda / direita
        direcaoX = 0f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direcaoX = 1f;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direcaoX = -1f;

        if (direcaoX != 0f)
            lado = direcaoX > 0f ? 1 : -1;

        AtualizarVisual();

        if (teclado.spaceKey.wasPressedThisFrame)
            querPular = true;

        if (teclado.eKey.wasPressedThisFrame && GameManager.instancia != null)
            GameManager.instancia.Interagir();

        if (teclado.qKey.wasPressedThisFrame && GameManager.instancia != null && GameManager.instancia.temPistola)
            EquiparPistola(!usandoPistola);

        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (usandoPistola) Atirar();
                else TentarAbrirPortal(true);
            }
            if (mouse.rightButton.wasPressedThisFrame && !usandoPistola)
            {
                TentarAbrirPortal(false);
            }
        }

        if (GameManager.instancia != null && transform.position.y < GameManager.instancia.limiteQueda)
            GameManager.instancia.Morrer();
    }

    void FixedUpdate()
    {
        if (rig == null) return;

        estaNoChao = noChao;
        rig.linearVelocity = new Vector2(direcaoX * velocidade, rig.linearVelocity.y);

        if (querPular && noChao)
            rig.linearVelocity = new Vector2(rig.linearVelocity.x, forcaPulo);

        querPular = false;
        noChao = false;
    }

    void AtualizarVisual()
    {
        if (sprite != null)
        {
            sprite.flipX = lado < 0;

            if (animador == null)
            {
                if (!estaNoChao && spritePulando != null)
                    sprite.sprite = spritePulando;
                else if (direcaoX != 0f && spritesAndando != null && spritesAndando.Length > 0)
                    sprite.sprite = spritesAndando[(int)(Time.time * 8f) % spritesAndando.Length];
                else if (spriteParado != null)
                    sprite.sprite = spriteParado;
            }
        }

        if (animador != null)
            animador.SetBool("andando", direcaoX != 0f);

        PosicionarArma(armaPortal);
        PosicionarArma(pistola);
    }

    void PosicionarArma(GameObject arma)
    {
        if (arma == null || !arma.activeSelf) return;
        Transform t = arma.transform;
        t.localPosition = new Vector3(lado * 0.42f, 0.72f, 0f);
        Vector3 esc = t.localScale;
        t.localScale = new Vector3(Mathf.Abs(esc.x) * lado, Mathf.Abs(esc.y), 1f);
        t.localRotation = Quaternion.identity;
    }

    void TentarAbrirPortal(bool ehRoxo)
    {
        Camera cam = GameManager.instancia != null ? GameManager.instancia.cameraJogo : Camera.main;
        if (cam == null || GameManager.instancia == null) return;

        Vector2 mouseMundo = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 origem = (Vector2)transform.position + Vector2.up * 0.9f;
        Vector2 direcao = (mouseMundo - origem).normalized;

        // 1) Tenta acertar com raio da direção do jogador até o mouse (pega a face exata)
        float distanciaParede = float.MaxValue;
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(origem, direcao, 45f))
        {
            if (hit.collider == null || hit.collider.transform.IsChildOf(transform))
                continue;
            if (hit.distance > distanciaParede + 0.08f)
                break;

            if (hit.collider.CompareTag("PlacaPortal"))
            {
                GameManager.instancia.AbrirPortal(ehRoxo, hit.point, hit.normal);
                return;
            }

            if (!hit.collider.isTrigger && hit.distance < distanciaParede)
                distanciaParede = hit.distance;
        }

        // 2) Se clicou direto em cima de uma placa branca, abre bem no centro da face dela
        foreach (Collider2D col in Physics2D.OverlapPointAll(mouseMundo))
        {
            if (col.CompareTag("PlacaPortal"))
            {
                Vector2 normal = col.transform.position.y > transform.position.y + 3f ? Vector2.down : Vector2.up;
                Vector2 ponto = new Vector2(col.bounds.center.x, normal.y > 0f ? col.bounds.max.y : col.bounds.min.y);
                GameManager.instancia.AbrirPortal(ehRoxo, ponto, normal);
                return;
            }
        }
    }

    void Atirar()
    {
        Camera cam = GameManager.instancia != null ? GameManager.instancia.cameraJogo : Camera.main;
        if (cam == null || GameManager.instancia == null) return;

        Vector2 mouseMundo = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 origem = (Vector2)transform.position + Vector2.up * 0.9f;
        Vector2 direcao = (mouseMundo - origem).normalized;

        Tiro tiro;
        if (GameManager.instancia.tiroPrefab != null)
        {
            tiro = Instantiate(GameManager.instancia.tiroPrefab, origem, Quaternion.identity);
        }
        else
        {
            GameObject obj = new GameObject("Tiro");
            obj.transform.position = origem;
            obj.transform.localScale = Vector3.one * 0.4f;

            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = GameManager.instancia.spriteTiro;
            sr.sortingOrder = 25;

            CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.35f;

            tiro = obj.AddComponent<Tiro>();
        }

        tiro.direcao = direcao;
    }

    public void EquiparPistola(bool ativar)
    {
        usandoPistola = ativar;
        if (armaPortal != null) armaPortal.SetActive(!ativar);
        if (pistola != null) pistola.SetActive(ativar);
    }

    void OnCollisionStay2D(Collision2D colisao)
    {
        foreach (ContactPoint2D contato in colisao.contacts)
        {
            if (contato.normal.y > 0.5f)
                noChao = true;
        }
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (GameManager.instancia == null) return;

        if (obj.CompareTag("Checkpoint"))
            GameManager.instancia.SalvarCheckpoint(obj.transform.position);

        if (obj.CompareTag("Perigo"))
            GameManager.instancia.Morrer();
    }
}
