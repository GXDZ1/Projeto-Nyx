using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nyx
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager instancia { private set; get; }

        public int quedasTotais;
        public int inimigosDerrotados;
        private int faseAtual = 0;

        [Header("Menus")]
        [SerializeField] private GameObject menu;
        [SerializeField] private GameObject menuOpcoes;

        [Header("Configuração das Fases")]
        [SerializeField] private List<Fase> fases = new List<Fase>();

        void Awake()
        {
            if (instancia != null && instancia != this)
            {
                Destroy(gameObject);
            }
            else
            {
                instancia = this;
                DontDestroyOnLoad(gameObject);
                GarantirFasesPadrao();
                AtualizarIndiceDaCenaAtual();
            }
        }

        void Start()
        {
            if (menuOpcoes != null)
            {
                menuOpcoes.SetActive(false);
            }
        }

        void GarantirFasesPadrao()
        {
            if (fases == null)
            {
                fases = new List<Fase>();
            }

            if (fases.Count == 0)
            {
                Fase fase1 = new Fase();
                fase1.nome = "Manutencao_Interativa";
                fase1.titulo = "Setor de Manutenção";
                fases.Add(fase1);

                Fase fase2 = new Fase();
                fase2.nome = "Fuga_02";
                fase2.titulo = "Ala de Segurança";
                fases.Add(fase2);

                Fase fase3 = new Fase();
                fase3.nome = "Nucleo_03";
                fase3.titulo = "Núcleo da Prisão";
                fases.Add(fase3);
            }
        }

        public void AtualizarIndiceDaCenaAtual()
        {
            string cenaAtiva = SceneManager.GetActiveScene().name;
            for (int i = 0; i < fases.Count; i++)
            {
                if (fases[i].nome == cenaAtiva)
                {
                    faseAtual = i;
                    return;
                }
            }
        }

        public void RegistrarQueda()
        {
            quedasTotais++;
        }

        public void RegistrarInimigoDerrotado()
        {
            inimigosDerrotados++;
        }

        public bool TrocarDeFase()
        {
            AtualizarIndiceDaCenaAtual();
            int proxima = faseAtual + 1;
            if (proxima < fases.Count && Application.CanStreamedLevelBeLoaded(fases[proxima].nome))
            {
                faseAtual = proxima;
                SceneManager.LoadScene(fases[faseAtual].nome);
                return true;
            }
            return false;
        }

        public bool TrocarDeFase(string nomeCena)
        {
            if (string.IsNullOrEmpty(nomeCena))
            {
                return TrocarDeFase();
            }

            if (Application.CanStreamedLevelBeLoaded(nomeCena))
            {
                SceneManager.LoadScene(nomeCena);
                return true;
            }
            return false;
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

            if (fases.Count > 0 && SceneManager.GetActiveScene().name != fases[0].nome)
            {
                faseAtual = 0;
                if (Application.CanStreamedLevelBeLoaded(fases[0].nome))
                {
                    SceneManager.LoadScene(fases[0].nome);
                }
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
    }
}
