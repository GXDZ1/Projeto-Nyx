using System.Collections.Generic;
using UnityEngine;

namespace Nyx
{
    public class InventarioJogador : MonoBehaviour
    {
        private float escalaHud = 0.75f;

        public MaintenanceLevel fase;
        public int capacidadeCarregador = 12;
        public int reservaInicial = 36;
        public int limiteReserva = 120;
        public float tempoRecarga = 1.1f;
        public float intervaloTiro = 0.4f;
        public Texture2D somentePortal;
        public Texture2D selecionadoPortal;
        public Texture2D selecionadoPistola;
        public Texture2D hudCheio;
        public Texture2D hudParcial;
        public Texture2D[] animacaoTroca;
        public Texture2D[] hudBaixo;
        public Texture2D[] hudVazio;
        public Texture2D[] hudSemMunicao;
        public Texture2D[] hudRecarregando;
        public Texture2D teclaR;

        public int Carregador { get; private set; }
        public int Reserva { get; private set; }
        public int TirosDisparados { get; private set; }
        public int MunicaoColetada { get; private set; }
        public bool JaRecarregou { get; private set; }
        public bool Recarregando { get; private set; }

        private float inicioRecarga;
        private float proximoTiro;
        private float avisoVazio;
        private float trocaAte;
        private int salvoCarregador;
        private int salvaReserva;

        private List<CaixaMunicao> caixasSalvas = new List<CaixaMunicao>();
        private List<int> quantidadesSalvas = new List<int>();

        private GUIStyle numero;
        private GUIStyle contadorReserva;
        private GUIStyle legenda;

        public float ObterProgressoRecarga()
        {
            if (!Recarregando)
            {
                return 0f;
            }
            return Mathf.Clamp01((Time.time - inicioRecarga) / tempoRecarga);
        }

        public float ObterAlturaHud()
        {
            if (fase != null && fase.weaponUnlocked)
            {
                return 244f * escalaHud;
            }
            return 100f * escalaHud;
        }

        void Awake()
        {
            capacidadeCarregador = Mathf.Max(1, capacidadeCarregador);
            limiteReserva = Mathf.Max(reservaInicial, limiteReserva);
            tempoRecarga = Mathf.Max(0.15f, tempoRecarga);
            intervaloTiro = Mathf.Max(0.4f, intervaloTiro);

            Carregador = capacidadeCarregador;
            Reserva = reservaInicial;
            salvoCarregador = Carregador;
            salvaReserva = Reserva;
        }

        void Update()
        {
            if (fase == null || fase.completed)
            {
                Recarregando = false;
                return;
            }

            if (Recarregando && Time.time - inicioRecarga >= tempoRecarga)
            {
                int faltam = capacidadeCarregador - Carregador;
                int quantidade = Mathf.Min(faltam, Reserva);
                Carregador += quantidade;
                Reserva -= quantidade;
                Recarregando = false;
                JaRecarregou = true;
            }
        }

        public bool TentarAtirar()
        {
            if (fase == null || fase.completed || !fase.weaponUnlocked || !fase.firearmMode)
            {
                return false;
            }
            if (Recarregando || Time.time < proximoTiro)
            {
                return false;
            }

            if (Carregador <= 0)
            {
                if (Time.time >= avisoVazio)
                {
                    if (Reserva > 0)
                    {
                        fase.Avisar("Carregador vazio. Aperte R para recarregar.");
                    }
                    else
                    {
                        fase.Avisar("Sem munição. Procure uma caixa verde ou use os portais.");
                    }
                    avisoVazio = Time.time + 0.8f;
                }
                return false;
            }

            Carregador--;
            TirosDisparados++;
            proximoTiro = Time.time + intervaloTiro;
            return true;
        }

        public bool TentarRecarregar()
        {
            if (fase == null || !fase.weaponUnlocked || Recarregando || fase.completed)
            {
                return false;
            }
            if (!fase.firearmMode)
            {
                fase.Avisar("Use Q para equipar a pistola antes de recarregar.");
                return false;
            }
            if (Carregador >= capacidadeCarregador)
            {
                fase.Avisar("O carregador já está cheio.");
                return false;
            }
            if (Reserva <= 0)
            {
                fase.Avisar("A reserva acabou. As caixas verdes fornecem mais munição.");
                return false;
            }

            inicioRecarga = Time.time;
            Recarregando = true;
            return true;
        }

        public void ArmaTrocada()
        {
            Recarregando = false;
            trocaAte = Time.time + 0.32f;
        }

        public int ReceberMunicao(int quantidade)
        {
            if (fase == null || !fase.weaponUnlocked)
            {
                return 0;
            }

            int espacoLivre = limiteReserva - Reserva;
            int recebida = Mathf.Clamp(quantidade, 0, espacoLivre);
            Reserva += recebida;
            MunicaoColetada += recebida;
            return recebida;
        }

        public void SalvarPontoDeRetorno()
        {
            salvoCarregador = Carregador;
            salvaReserva = Reserva;
            caixasSalvas.Clear();
            quantidadesSalvas.Clear();

            CaixaMunicao[] caixas = FindObjectsByType<CaixaMunicao>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < caixas.Length; i++)
            {
                caixasSalvas.Add(caixas[i]);
                quantidadesSalvas.Add(caixas[i].Restante);
            }
        }

        public void RestaurarPontoDeRetorno()
        {
            Recarregando = false;
            Carregador = salvoCarregador;
            Reserva = salvaReserva;
            proximoTiro = 0f;

            CaixaMunicao[] caixas = FindObjectsByType<CaixaMunicao>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < caixas.Length; i++)
            {
                int restanteSalvo = caixas[i].quantidade;
                int indice = caixasSalvas.IndexOf(caixas[i]);
                if (indice >= 0 && indice < quantidadesSalvas.Count)
                {
                    restanteSalvo = quantidadesSalvas[indice];
                }
                caixas[i].Restaurar(restanteSalvo);
            }
        }

        void CriarEstilos()
        {
            numero = new GUIStyle(GUI.skin.label);
            numero.fontSize = 30;
            numero.fontStyle = FontStyle.Bold;
            numero.alignment = TextAnchor.MiddleRight;
            numero.padding = new RectOffset();
            numero.normal.textColor = Color.white;

            contadorReserva = new GUIStyle(numero);
            contadorReserva.fontSize = 17;
            contadorReserva.fontStyle = FontStyle.Normal;

            legenda = new GUIStyle(GUI.skin.label);
            legenda.fontSize = 13;
            legenda.alignment = TextAnchor.MiddleRight;
            legenda.normal.textColor = Color.white;
        }

        void OnGUI()
        {
            if (fase == null || fase.player == null)
            {
                return;
            }
            if (numero == null)
            {
                CriarEstilos();
            }

            Matrix4x4 matrizAnterior = GUI.matrix;
            Color corAnterior = GUI.color;

            float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            Vector3 origem = new Vector3(22f * escala, Screen.height - 22f * escala, 0f);
            Vector3 escalaFinal = new Vector3(escala * escalaHud, escala * escalaHud, 1f);
            GUI.matrix = Matrix4x4.TRS(origem, Quaternion.identity, escalaFinal);
            GUI.color = Color.white;

            Texture2D imagemInventario = somentePortal;
            if (fase.weaponUnlocked)
            {
                if (fase.firearmMode)
                {
                    imagemInventario = selecionadoPistola;
                }
                else
                {
                    imagemInventario = selecionadoPortal;
                }

                if (Time.time < trocaAte && animacaoTroca != null && animacaoTroca.Length >= 12)
                {
                    float progressoTroca = 1f - (trocaAte - Time.time) / 0.32f;
                    int frame = Mathf.Clamp((int)(progressoTroca * 6f), 0, 5);
                    int deslocamento = 6;
                    if (fase.firearmMode)
                    {
                        deslocamento = 0;
                    }
                    imagemInventario = animacaoTroca[deslocamento + frame];
                }
            }

            if (imagemInventario != null)
            {
                float largura = 116f;
                float altura = 100f;
                if (fase.weaponUnlocked)
                {
                    largura = 256f;
                    altura = 124f;
                }

                Rect area = new Rect(0f, -altura, largura, altura);
                GUI.DrawTexture(area, imagemInventario, ScaleMode.StretchToFill, true);

                if (fase.weaponUnlocked)
                {
                    DesenharPainel(new Rect(area.x + 211f, area.y + 7f, 32f, 22f), new Color(0.057f, 0.076f, 0.127f));
                    if (fase.firearmMode)
                    {
                        GUI.color = new Color(1f, 0.8f, 0.35f);
                    }
                    else
                    {
                        GUI.color = new Color(0.52f, 0.59f, 0.68f);
                    }
                    GUI.Label(new Rect(area.x + 211f, area.y + 5f, 32f, 24f), Carregador.ToString("00"), contadorReserva);
                }
            }

            if (fase.weaponUnlocked)
            {
                DesenharMunicao(new Rect(0f, -220f, 256f, 88f));
            }

            GUI.matrix = matrizAnterior;
            GUI.color = corAnterior;
        }

        void DesenharMunicao(Rect area)
        {
            Texture2D imagem = hudParcial;
            if (Carregador == capacidadeCarregador)
            {
                imagem = hudCheio;
            }

            if (Recarregando)
            {
                imagem = PegarQuadro(hudRecarregando, ObterProgressoRecarga());
            }
            else if (Carregador == 0)
            {
                if (Reserva == 0)
                {
                    imagem = PegarQuadroPiscando(hudSemMunicao);
                }
                else
                {
                    imagem = PegarQuadroPiscando(hudVazio);
                }
            }
            else if (Carregador <= 3)
            {
                imagem = PegarQuadroPiscando(hudBaixo);
            }

            GUI.color = Color.white;
            if (imagem != null)
            {
                GUI.DrawTexture(area, imagem);
            }
            else
            {
                DesenharPainel(area, new Color(0.057f, 0.076f, 0.127f));
            }

            DesenharPainel(new Rect(area.x + 82f, area.y + 6f, 114f, 45f), new Color(0.057f, 0.076f, 0.127f));

            if (Carregador <= 3)
            {
                GUI.color = new Color(1f, 0.25f, 0.29f);
            }
            else
            {
                GUI.color = Color.white;
            }
            GUI.Label(new Rect(area.x + 83f, area.y + 3f, 47f, 44f), Carregador.ToString("00"), numero);

            GUI.color = new Color(0.65f, 0.7f, 0.78f);
            GUI.Label(new Rect(area.x + 132f, area.y + 15f, 61f, 29f), "/ " + Reserva, contadorReserva);

            if (Recarregando)
            {
                DesenharPainel(new Rect(area.x + 91f, area.y + 74f, 148f, 9f), new Color(0.12f, 0.16f, 0.23f));
                DesenharPainel(new Rect(area.x + 93f, area.y + 76f, 144f * ObterProgressoRecarga(), 5f), new Color(0.15f, 0.88f, 0.82f));
            }
            else if (Carregador > 3)
            {
                DesenharPainel(new Rect(area.x + 86f, area.y + 54f, 153f, 25f), new Color(0.057f, 0.076f, 0.127f));
                for (int i = 0; i < capacidadeCarregador; i++)
                {
                    Color corBala = new Color(0.22f, 0.26f, 0.34f);
                    if (i < Carregador)
                    {
                        corBala = new Color(1f, 0.69f, 0.23f);
                    }
                    DesenharPainel(new Rect(area.x + 92f + i * 11f, area.y + 60f, 8f, 13f), corBala);
                }
            }

            GUI.color = new Color(0.85f, 0.89f, 0.96f);
            GUI.Label(new Rect(area.x, area.y - 24f, 256f, 20f), "R recarrega  •  Q troca de arma", legenda);
        }

        Texture2D PegarQuadro(Texture2D[] frames, float progresso)
        {
            if (frames == null || frames.Length == 0)
            {
                return null;
            }
            int indice = Mathf.Min(frames.Length - 1, (int)(progresso * frames.Length));
            return frames[indice];
        }

        Texture2D PegarQuadroPiscando(Texture2D[] frames)
        {
            float ciclo = Mathf.PingPong(Time.unscaledTime * 2f, 0.99f);
            return PegarQuadro(frames, ciclo);
        }

        void DesenharPainel(Rect area, Color cor)
        {
            GUI.color = cor;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
        }
    }
}
