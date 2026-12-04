using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { private set; get; }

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

    [Header("Prefabs")]
    public Sprite spritePortalRoxo;
    public Sprite spritePortalVerde;
    public Sprite spriteTiro;
    public GameObject portalRoxoPrefab;
    public GameObject portalVerdePrefab;
    public GameObject tiroPrefab;

    [Header("UI e Menus (opcional)")]
    public Text textoStatus;
    public GameObject menu;
    public GameObject menuOpcoes;
    public GameObject painelVitoria;

    [Header("Configuração")]
    public bool energiaLigada;
    public bool temCelula;
    public bool temPistola;
    public bool seguirVertical;
    public float limiteQueda = -5f;

    private Portal portalRoxo;
    private Portal portalVerde;
    private Vector2 checkpoint;
    private Vector2 posicaoInicialCelula;
    public bool jogoFinalizado { private set; get; }

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        if (jogador != null)
        {
            checkpoint = jogador.transform.position;
        }

        if (celulaEnergia != null)
        {
            posicaoInicialCelula = celulaEnergia.transform.position;
        }

        if (cameraJogo == null)
        {
            cameraJogo = Camera.main;
        }

        if (menuOpcoes != null)
        {
            menuOpcoes.SetActive(false);
        }

        if (painelVitoria != null)
        {
            painelVitoria.SetActive(false);
        }

        AtualizarTexto("Use A/D para andar, Espaço para pular e Mouse para portais.");
    }

    void Update()
    {
        if (jogoFinalizado)
        {
            Keyboard teclado = Keyboard.current;
            if (teclado != null && (teclado.rKey.wasPressedThisFrame || teclado.enterKey.wasPressedThisFrame))
            {
                SceneManager.LoadScene("Manutencao_Interativa");
            }
            return;
        }

        if (jogador == null)
        {
            return;
        }

        Vector2 pos = jogador.transform.position;

        if (celulaEnergia != null && !temCelula && !energiaLigada && Vector2.Distance(pos, celulaEnergia.transform.position) < 1.4f)
        {
            Interagir();
        }
        else if (terminal != null && temCelula && !energiaLigada && Vector2.Distance(pos, terminal.position) < 1.8f)
        {
            Interagir();
        }

        AtualizarCamera();
    }

    void AtualizarCamera()
    {
        if (cameraJogo == null || jogador == null)
        {
            return;
        }

        float destinoY = 4f;
        if (seguirVertical)
        {
            destinoY = jogador.transform.position.y + 2f;
        }

        Vector3 destino = new Vector3(jogador.transform.position.x + 2f, destinoY, -10f);
        cameraJogo.transform.position = Vector3.MoveTowards(cameraJogo.transform.position, destino, 18f * Time.deltaTime);
    }

    public void AbrirPortal(bool ehRoxo, Vector2 ponto, Vector2 normal)
    {
        Portal portal = portalVerde;
        if (ehRoxo)
        {
            portal = portalRoxo;
        }

        if (portal == null)
        {
            GameObject prefab = portalVerdePrefab;
            if (ehRoxo)
            {
                prefab = portalRoxoPrefab;
            }

            if (prefab == null)
            {
                Debug.Log("Arraste os prefabs de portal no GameManager!");
                return;
            }

            GameObject obj = Instantiate(prefab, ponto, Quaternion.identity);
            portal = obj.GetComponent<Portal>();

            if (ehRoxo)
            {
                portalRoxo = portal;
            }
            else
            {
                portalVerde = portal;
            }
        }

        portal.gameObject.SetActive(true);
        portal.transform.position = ponto + normal * 0.4f;
        portal.direcaoSaida = normal;

        float anguloZ = 0f;
        if (normal.y > 0.5f)
        {
            anguloZ = 90f;
        }
        else if (normal.y < -0.5f)
        {
            anguloZ = -90f;
        }
        else if (normal.x < -0.5f)
        {
            anguloZ = 180f;
        }
        portal.transform.rotation = Quaternion.Euler(0f, 0f, anguloZ);

        if (portalRoxo != null && portalVerde != null)
        {
            portalRoxo.outroPortal = portalVerde;
            portalVerde.outroPortal = portalRoxo;
        }
    }

    public void Interagir()
    {
        if (jogador == null)
        {
            return;
        }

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
            {
                portaRenderer.sprite = spritePortaAberta;
            }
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
        if (jogador == null)
        {
            return;
        }

        jogador.transform.position = checkpoint;
        if (jogador.rig != null)
        {
            jogador.rig.linearVelocity = Vector2.zero;
        }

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
        {
            portaRenderer.sprite = spritePortaAberta;
        }
        if (jogador != null && jogador.rig != null)
        {
            jogador.rig.linearVelocity = Vector2.zero;
        }
        if (painelVitoria != null)
        {
            painelVitoria.SetActive(true);
        }

        AtualizarTexto("PARABÉNS! Você escapou de Nýx! Aperte R para jogar novamente.");
    }

    public void ReiniciarFase()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IniciarJogo()
    {
        if (menu != null)
        {
            menu.SetActive(false);
        }
        if (menuOpcoes != null)
        {
            menuOpcoes.SetActive(false);
        }
    }

    public void MenuOpcoes()
    {
        if (menuOpcoes == null)
        {
            return;
        }

        if (menuOpcoes.activeSelf)
        {
            menuOpcoes.SetActive(false);
        }
        else
        {
            menuOpcoes.SetActive(true);
        }
    }

    public void SairDoJogo()
    {
        Debug.Log("O jogo está sendo encerrado!");
        Application.Quit();
    }

    void AtualizarTexto(string mensagem)
    {
        if (textoStatus != null)
        {
            textoStatus.text = mensagem;
        }
        Debug.Log(mensagem);
    }
}
