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

    private float direcaoX;
    private int lado = 1;
    private bool noChao = false;
    private bool usandoPistola = false;
    private bool usandoPlayerInput = false;

    void Start()
    {
        if (rig == null)
        {
            rig = GetComponent<Rigidbody2D>();
        }
        if (sprite == null)
        {
            sprite = GetComponent<SpriteRenderer>();
        }
        if (animador == null)
        {
            animador = GetComponent<Animator>();
        }

        if (rig != null)
        {
            rig.gravityScale = 2f;
        }

        if (GetComponent<PlayerInput>() != null)
        {
            usandoPlayerInput = true;
        }

        EquiparPistola(false);
    }

    // Métodos ligados ao PlayerInput (MapaNyx.inputactions) - mesmo padrão da aula
    public void OnMove(InputAction.CallbackContext input)
    {
        Vector2 direcao = input.ReadValue<Vector2>();
        direcaoX = direcao.x;
    }

    public void OnPular(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            Pular();
        }
    }

    public void OnInteragir(InputAction.CallbackContext input)
    {
        if (input.performed && GameManager.instancia != null)
        {
            GameManager.instancia.Interagir();
        }
    }

    public void OnTrocarArma(InputAction.CallbackContext input)
    {
        if (input.performed && GameManager.instancia != null && GameManager.instancia.temPistola)
        {
            EquiparPistola(!usandoPistola);
        }
    }

    void Update()
    {
        if (GameManager.instancia != null && GameManager.instancia.jogoFinalizado)
        {
            direcaoX = 0f;
            if (rig != null)
            {
                rig.linearVelocity = Vector2.zero;
            }
            return;
        }

        if (!usandoPlayerInput)
        {
            LerTeclado();
        }

        LerMouse();

        if (direcaoX > 0f)
        {
            lado = 1;
        }
        else if (direcaoX < 0f)
        {
            lado = -1;
        }

        if (rig != null)
        {
            rig.linearVelocity = new Vector2(direcaoX * velocidade, rig.linearVelocity.y);
        }

        AtualizarVisual();

        if (GameManager.instancia != null && transform.position.y < GameManager.instancia.limiteQueda)
        {
            GameManager.instancia.Morrer();
        }
    }

    void LerTeclado()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        if (teclado.f5Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        direcaoX = 0f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed)
        {
            direcaoX = 1f;
        }
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed)
        {
            direcaoX = -1f;
        }

        if (teclado.spaceKey.wasPressedThisFrame)
        {
            Pular();
        }

        if (teclado.eKey.wasPressedThisFrame && GameManager.instancia != null)
        {
            GameManager.instancia.Interagir();
        }

        if (teclado.qKey.wasPressedThisFrame && GameManager.instancia != null && GameManager.instancia.temPistola)
        {
            EquiparPistola(!usandoPistola);
        }
    }

    void LerMouse()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (usandoPistola)
            {
                Atirar();
            }
            else
            {
                TentarAbrirPortal(true);
            }
        }

        if (mouse.rightButton.wasPressedThisFrame && !usandoPistola)
        {
            TentarAbrirPortal(false);
        }
    }

    void Pular()
    {
        if (noChao && rig != null)
        {
            rig.linearVelocity = new Vector2(rig.linearVelocity.x, forcaPulo);
            noChao = false;
        }
    }

    void AtualizarVisual()
    {
        if (sprite != null)
        {
            sprite.flipX = lado < 0;

            if (animador == null)
            {
                if (!noChao && spritePulando != null)
                {
                    sprite.sprite = spritePulando;
                }
                else if (direcaoX != 0f && spritesAndando != null && spritesAndando.Length > 0)
                {
                    int indice = (int)(Time.time * 8f) % spritesAndando.Length;
                    sprite.sprite = spritesAndando[indice];
                }
                else if (spriteParado != null)
                {
                    sprite.sprite = spriteParado;
                }
            }
        }

        if (animador != null)
        {
            animador.SetBool("andando", direcaoX != 0f);
        }

        PosicionarArma(armaPortal);
        PosicionarArma(pistola);
    }

    void PosicionarArma(GameObject arma)
    {
        if (arma == null || !arma.activeSelf)
        {
            return;
        }

        arma.transform.localPosition = new Vector3(lado * 0.42f, 0.72f, 0f);
        Vector3 escala = arma.transform.localScale;
        arma.transform.localScale = new Vector3(Mathf.Abs(escala.x) * lado, Mathf.Abs(escala.y), 1f);
        arma.transform.localRotation = Quaternion.identity;
    }

    void TentarAbrirPortal(bool ehRoxo)
    {
        if (GameManager.instancia == null)
        {
            return;
        }

        Camera cam = GameManager.instancia.cameraJogo;
        if (cam == null)
        {
            cam = Camera.main;
        }
        if (cam == null)
        {
            return;
        }

        Vector2 mouseMundo = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        // 1) Se clicou direto em uma placa branca (Tag PlacaPortal)
        Collider2D placa = Physics2D.OverlapPoint(mouseMundo);
        if (placa != null && placa.gameObject.tag == "PlacaPortal")
        {
            Vector2 normal = Vector2.up;
            if (placa.transform.position.y > transform.position.y + 3f)
            {
                normal = Vector2.down;
            }
            GameManager.instancia.AbrirPortal(ehRoxo, mouseMundo, normal);
            return;
        }

        // 2) Se mirou na direção de uma placa branca
        Vector2 origem = (Vector2)transform.position + Vector2.up * 0.9f;
        Vector2 direcao = (mouseMundo - origem).normalized;
        RaycastHit2D hit = Physics2D.Raycast(origem + direcao * 0.8f, direcao, 45f);

        if (hit.collider != null && hit.collider.gameObject.tag == "PlacaPortal")
        {
            GameManager.instancia.AbrirPortal(ehRoxo, hit.point, hit.normal);
        }
    }

    void Atirar()
    {
        if (GameManager.instancia == null || GameManager.instancia.tiroPrefab == null)
        {
            return;
        }

        Camera cam = GameManager.instancia.cameraJogo;
        if (cam == null)
        {
            cam = Camera.main;
        }
        if (cam == null)
        {
            return;
        }

        Vector2 mouseMundo = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 origem = (Vector2)transform.position + Vector2.up * 0.9f;
        Vector2 direcao = (mouseMundo - origem).normalized;

        GameObject obj = Instantiate(GameManager.instancia.tiroPrefab, origem, Quaternion.identity);
        Tiro tiro = obj.GetComponent<Tiro>();
        if (tiro != null)
        {
            tiro.direcao = direcao;
        }
    }

    public void EquiparPistola(bool ativar)
    {
        usandoPistola = ativar;
        if (armaPortal != null)
        {
            armaPortal.SetActive(!ativar);
        }
        if (pistola != null)
        {
            pistola.SetActive(ativar);
        }
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (rig != null && rig.linearVelocity.y <= 0.1f)
        {
            noChao = true;
        }
    }

    void OnCollisionStay2D(Collision2D colisao)
    {
        if (rig != null && Mathf.Abs(rig.linearVelocity.y) < 0.05f)
        {
            noChao = true;
        }
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (GameManager.instancia == null)
        {
            return;
        }

        if (obj.gameObject.tag == "Checkpoint")
        {
            GameManager.instancia.SalvarCheckpoint(obj.transform.position);
        }

        if (obj.gameObject.tag == "Perigo")
        {
            GameManager.instancia.Morrer();
        }
    }
}
