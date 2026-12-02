using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { get; private set; }

    [Header("Referências da Fase")]
    public Jogador jogador;
    public Camera cameraJogo;
    public string proximaFase;

    [Header("Objetivos da Fase")]
    public GameObject celulaEnergia;
    public Transform terminal;
    public Transform portaSaida;
    public SpriteRenderer portaRenderer;
    public Sprite spritePortaAberta;
    public GameObject pistolaItem;

    [Header("Sprites / Prefabs (opcional)")]
    public Sprite spritePortalRoxo;
    public Sprite spritePortalVerde;
    public Sprite spriteTiro;
    public Portal portalRoxoPrefab;
    public Portal portalVerdePrefab;
    public Tiro tiroPrefab;

    [Header("UI da Unity (opcional)")]
    public Text textoStatus;

    [Header("Configuração")]
    public bool energiaLigada;
    public bool temCelula;
    public bool temPistola;
    public bool seguirVertical;
    public float limiteQueda = -5f;

    Portal portalRoxo;
    Portal portalVerde;
    Vector2 checkpoint;
    Vector2 posicaoInicialCelula;
    public bool jogoFinalizado { get; private set; }

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        if (jogador != null)
            checkpoint = jogador.transform.position;

        if (celulaEnergia != null)
            posicaoInicialCelula = celulaEnergia.transform.position;

        if (cameraJogo == null)
            cameraJogo = Camera.main;

        AtualizarTexto("Use A/D para andar, Espaço para pular e Mouse para portais.");
    }

    void LateUpdate()
    {
        if (jogoFinalizado)
        {
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                (UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame ||
                 UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame))
            {
                SceneManager.LoadScene("Manutencao_Interativa");
            }
            return;
        }

        if (jogador == null) return;

        // Coleta a esfera de energia ou liga o terminal automaticamente ao encostar
        Vector2 pos = jogador.transform.position;
        if (celulaEnergia != null && !temCelula && !energiaLigada && Vector2.Distance(pos, celulaEnergia.transform.position) < 1.4f)
            Interagir();
        else if (terminal != null && temCelula && !energiaLigada && Vector2.Distance(pos, terminal.position) < 1.8f)
            Interagir();

        if (cameraJogo == null) return;

        Vector3 destino = new Vector3(
            jogador.transform.position.x + 2f,
            seguirVertical ? jogador.transform.position.y + 2f : 4f,
            -10f
        );
        cameraJogo.transform.position = Vector3.Lerp(cameraJogo.transform.position, destino, 6f * Time.deltaTime);
    }

    public void AbrirPortal(bool ehRoxo, Vector2 ponto, Vector2 normal)
    {
        Portal portal = ehRoxo ? portalRoxo : portalVerde;

        if (portal == null)
        {
            Portal prefab = ehRoxo ? portalRoxoPrefab : portalVerdePrefab;
            if (prefab != null)
            {
                portal = Instantiate(prefab);
            }
            else
            {
                GameObject obj = new GameObject(ehRoxo ? "Portal Roxo" : "Portal Verde");
                obj.transform.localScale = Vector3.one * 1.6f;
                SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
                sr.sprite = ehRoxo ? spritePortalRoxo : spritePortalVerde;
                sr.color = Color.white;
                sr.sortingOrder = 20;

                BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(1f, 1.8f);

                portal = obj.AddComponent<Portal>();
            }

            if (ehRoxo) portalRoxo = portal;
            else portalVerde = portal;
        }

        portal.gameObject.SetActive(true);
        portal.transform.position = ponto + normal * 0.4f;
        float angulo = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;
        portal.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        portal.direcaoSaida = normal;

        if (portalRoxo != null && portalVerde != null)
        {
            portalRoxo.outroPortal = portalVerde;
            portalVerde.outroPortal = portalRoxo;
        }
    }

    public void Interagir()
    {
        if (jogador == null) return;
        Vector2 pos = jogador.transform.position;

        if (pistolaItem != null && !temPistola && Vector2.Distance(pos, pistolaItem.transform.position) < 2.5f)
        {
            temPistola = true;
            pistolaItem.SetActive(false);
            jogador.EquiparPistola(true);
            AtualizarTexto("Pistola coletada! Aperte Q para alternar entre portais e pistola.");
            return;
        }

        if (celulaEnergia != null && !temCelula && !energiaLigada && Vector2.Distance(pos, celulaEnergia.transform.position) < 2.5f)
        {
            temCelula = true;
            celulaEnergia.SetActive(false);
            AtualizarTexto("Célula coletada! Leve até o terminal e aperte E.");
            return;
        }

        if (terminal != null && temCelula && !energiaLigada && Vector2.Distance(pos, terminal.position) < 2.5f)
        {
            temCelula = false;
            energiaLigada = true;
            if (portaRenderer != null && spritePortaAberta != null)
                portaRenderer.sprite = spritePortaAberta;
            AtualizarTexto("Energia ligada! Siga para a porta e aperte E.");
            return;
        }

        if (portaSaida != null && Vector2.Distance(pos, portaSaida.position) < 3f)
        {
            if (!energiaLigada)
            {
                AtualizarTexto("A porta está sem energia. Leve a célula ao terminal.");
                return;
            }
            TrocarDeFase();
        }
    }

    public void SalvarCheckpoint(Vector2 posicao)
    {
        checkpoint = posicao;
        AtualizarTexto("Checkpoint salvo!");
    }

    public void Morrer()
    {
        if (jogador == null) return;

        jogador.transform.position = checkpoint;
        if (jogador.rig != null)
            jogador.rig.linearVelocity = Vector2.zero;

        if (celulaEnergia != null && !energiaLigada)
        {
            temCelula = false;
            celulaEnergia.SetActive(true);
            celulaEnergia.transform.position = posicaoInicialCelula;
        }

        AtualizarTexto("Você voltou ao último checkpoint.");
    }

    public void TrocarDeFase()
    {
        if (!string.IsNullOrEmpty(proximaFase))
        {
            SceneManager.LoadScene(proximaFase);
            return;
        }

        jogoFinalizado = true;
        if (portaRenderer != null && spritePortaAberta != null)
            portaRenderer.sprite = spritePortaAberta;
        if (jogador != null && jogador.rig != null)
            jogador.rig.linearVelocity = Vector2.zero;

        AtualizarTexto("PARABÉNS! Você escapou de Nýx! Aperte R para jogar novamente.");
    }

    void OnGUI()
    {
        if (!jogoFinalizado) return;

        Rect caixa = new Rect(Screen.width * 0.5f - 210f, Screen.height * 0.5f - 45f, 420f, 90f);
        GUI.Box(caixa, "\nPARABÉNS! VOCÊ ESCAPOU DE NÝX!\n\nAperte R ou Enter para jogar novamente");
    }

    void AtualizarTexto(string mensagem)
    {
        if (textoStatus != null)
            textoStatus.text = mensagem;
        Debug.Log(mensagem);
    }
}
