using System;
using UnityEngine;

namespace Nyx
{
    public enum AssuntoTutorial
    {
        Orientacao,
        Portais,
        Celula,
        Terminal,
        Porta,
        Equipamento,
        Municao
    }

    [System.Serializable]
    public class TrechoTutorial
    {
        public float inicio;
        public float fim;
        public string setor;
        public string titulo;
        [TextArea] public string dica;
        public AssuntoTutorial assunto;
        public Texture2D[] quadros;
    }

    public class TutorialPercurso : MonoBehaviour
    {
        public MaintenanceLevel fase;
        public TrechoTutorial[] trechos;
        public Texture2D teclaE;
        public Texture2D mouseEsquerdo;
        public Texture2D mouseDireito;
        public Texture2D[] trocarArma;
        public Texture2D teclaR;
        public Texture2D caixaMunicao;

        private TrechoTutorial trechoAtual;
        private float entrada;
        private float mensagemAte;
        private string mensagem;
        private GUIStyle legenda;
        private GUIStyle titulo;
        private GUIStyle texto;

        public void Avisar(string aviso)
        {
            mensagem = aviso;
            mensagemAte = Time.unscaledTime + 3f;
        }

        void OnGUI()
        {
            if (fase == null || fase.player == null)
            {
                return;
            }

            float agora = Time.unscaledTime;
            TrechoTutorial trecho = null;
            if (!fase.completed)
            {
                trecho = AcharTrecho(fase.player.transform.position.x);
            }

            bool temMensagem = agora < mensagemAte;
            if (trecho == null && !temMensagem)
            {
                return;
            }

            if (trechoAtual != trecho)
            {
                trechoAtual = trecho;
                entrada = agora;
            }

            if (texto == null)
            {
                CriarEstilos();
            }

            Matrix4x4 matrizOriginal = GUI.matrix;
            Color corOriginal = GUI.color;

            float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

            if (trecho != null)
            {
                DesenharTrecho(trecho, agora - entrada);
            }

            if (temMensagem)
            {
                float alturaTexto = texto.CalcHeight(new GUIContent(mensagem), 432f);
                float altura = alturaTexto + 16f;
                float y = Screen.height / escala - altura - 22f;
                if (fase.inventario != null)
                {
                    y -= fase.inventario.ObterAlturaHud() + 12f;
                }

                DesenharFundo(new Rect(22f, y, 462f, altura), new Color(0.027f, 0.045f, 0.075f, 0.94f));
                GUI.color = new Color(1f, 0.86f, 0.66f);
                GUI.Label(new Rect(37f, y + 8f, 432f, alturaTexto), mensagem, texto);
            }

            GUI.matrix = matrizOriginal;
            GUI.color = corOriginal;
        }

        TrechoTutorial AcharTrecho(float x)
        {
            if (trechos == null)
            {
                return null;
            }

            for (int i = 0; i < trechos.Length; i++)
            {
                TrechoTutorial trecho = trechos[i];
                if (x >= trecho.inicio && x < trecho.fim)
                {
                    return trecho;
                }
            }
            return null;
        }

        public bool EnsinaEquipamento(float x)
        {
            TrechoTutorial trecho = AcharTrecho(x);
            if (trecho == null)
            {
                return false;
            }
            return trecho.assunto == AssuntoTutorial.Equipamento || trecho.assunto == AssuntoTutorial.Municao;
        }

        void DesenharTrecho(TrechoTutorial trecho, float tempo)
        {
            string chamada = trecho.titulo;
            string dica = trecho.dica;
            Texture2D arte = PegarQuadro(trecho.quadros, tempo);

            if (trecho.assunto == AssuntoTutorial.Portais)
            {
                dica = ObterDicaDosPortais();
                arte = ObterArteDosPortais();
            }
            else if (trecho.assunto == AssuntoTutorial.Celula)
            {
                if (fase.Carrying)
                {
                    dica = "Peguei a célula. O terminal fica mais adiante, à direita.";
                }
                if (fase.powerOn)
                {
                    dica = "O terminal já tem energia. A saída está à direita.";
                }
            }
            else if (trecho.assunto == AssuntoTutorial.Terminal)
            {
                if (fase.powerOn)
                {
                    dica = "A luz ficou verde. A porta deve estar liberada.";
                }
                else if (!fase.Carrying)
                {
                    dica = "Falta a célula. Ela está na bancada que você acabou de passar.";
                }
            }
            else if (trecho.assunto == AssuntoTutorial.Porta)
            {
                if (!fase.powerOn)
                {
                    dica = "A porta ainda está trancada. Volte ao terminal com a célula.";
                }
            }
            else if (trecho.assunto == AssuntoTutorial.Equipamento)
            {
                if (fase.weaponUnlocked)
                {
                    chamada = "Duas ferramentas";
                    if (fase.firearmMode)
                    {
                        dica = "A pistola está na mão. Use <b>Q</b> para voltar aos portais.";
                    }
                    else
                    {
                        dica = "O lançador está na mão. Use <b>Q</b> para sacar a pistola.";
                    }
                    arte = PegarQuadro(trocarArma, tempo);
                }
            }
            else if (trecho.assunto == AssuntoTutorial.Municao)
            {
                InventarioJogador inv = fase.inventario;
                if (!fase.weaponUnlocked)
                {
                    chamada = "Falta pegar a pistola";
                    dica = "Ela está no chão, logo atrás. Chegue perto e aperte <b>E</b>.";
                }
                else
                {
                    arte = teclaR;
                    if (inv.TirosDisparados == 0)
                    {
                        chamada = "Cada tiro conta";
                        dica = "A pistola leva <b>12 tiros</b>. Mire com o mouse e use o <b>clique esquerdo</b>. Se o lançador estiver na mão, <b>Q</b> troca de arma.";
                    }
                    else if (!inv.JaRecarregou)
                    {
                        chamada = "Abasteça o carregador";
                        if (inv.Recarregando)
                        {
                            dica = "Espere a barra terminar. Você pode continuar andando enquanto recarrega.";
                        }
                        else
                        {
                            dica = "Use <b>R</b> para passar munição da reserva para o carregador. O número depois da barra é sua reserva.";
                        }
                    }
                    else if (inv.MunicaoColetada == 0)
                    {
                        chamada = "Uma caixa de munição";
                        dica = "Passe por cima da caixa verde para recolher <b>12 munições</b> para a reserva. É automático, basta encostar.";
                        arte = caixaMunicao;
                    }
                    else
                    {
                        chamada = "Pronto para seguir";
                        dica = "Acompanhe os números no inventário. <b>R</b> recarrega, <b>Q</b> troca de arma e as caixas verdes repõem a reserva.";
                        arte = PegarQuadro(trocarArma, tempo);
                    }
                }
            }

            if (arte == null && (trecho.assunto == AssuntoTutorial.Celula ||
                trecho.assunto == AssuntoTutorial.Terminal || trecho.assunto == AssuntoTutorial.Porta))
            {
                arte = teclaE;
            }

            float x = 22f;
            float y = 24f;
            float largura = 496f;

            float larguraArte = 0f;
            if (arte != null)
            {
                larguraArte = Mathf.Min(212f, Mathf.Max(38f, arte.width));
            }

            float espacoArte = 0f;
            if (larguraArte > 0f)
            {
                espacoArte = larguraArte + 16f;
            }

            float larguraTexto = largura - 34f - espacoArte;
            float alturaTexto = texto.CalcHeight(new GUIContent(dica), larguraTexto);
            float alturaMinimaArte = 0f;
            if (larguraArte > 38f)
            {
                alturaMinimaArte = 100f;
            }

            float altura = Mathf.Max(70f + alturaTexto, alturaMinimaArte);
            float opacidade = Mathf.Clamp01(tempo / 0.18f);

            DesenharFundo(new Rect(x, y, largura, altura), new Color(0.027f, 0.045f, 0.075f, 0.94f * opacidade));
            DesenharFundo(new Rect(x, y, 4f, altura), new Color(0.68f, 0.44f, 1f, opacidade));

            GUI.color = new Color(1f, 1f, 1f, opacidade);
            GUI.Label(new Rect(x + 16f, y + 9f, larguraTexto, 19f), trecho.setor, legenda);
            GUI.Label(new Rect(x + 16f, y + 28f, larguraTexto, 26f), chamada, titulo);
            GUI.Label(new Rect(x + 16f, y + 55f, larguraTexto, alturaTexto), dica, texto);

            if (arte != null)
            {
                GUI.DrawTexture(new Rect(x + largura - 14f - larguraArte, y + 11f, larguraArte, 74f), arte, ScaleMode.ScaleToFit, true);
            }
        }

        string ObterDicaDosPortais()
        {
            if (fase.FirstPortal != null && fase.SecondPortal != null)
            {
                return "Os dois estão ligados. Pise na abertura do chão e siga à direita ao sair pelo teto.";
            }

            PortalPad ativo = fase.FirstPortal;
            if (ativo == null)
            {
                ativo = fase.SecondPortal;
            }

            if (ativo == null)
            {
                return "Mire na placa branca do chão e abra o portal roxo com o <b>clique esquerdo</b>.";
            }

            string placa = "chão";
            if (ativo.normal.y > 0.7f)
            {
                placa = "teto do outro lado";
            }

            string clique = "esquerdo";
            if (fase.FirstPortal != null)
            {
                clique = "direito";
            }

            return "Falta a outra ponta. Mire na placa do " + placa + " e use o <b>clique " + clique + "</b>.";
        }

        Texture2D ObterArteDosPortais()
        {
            if (fase.FirstPortal != null && fase.SecondPortal != null)
            {
                return null;
            }
            if (fase.FirstPortal != null)
            {
                return mouseDireito;
            }
            return mouseEsquerdo;
        }

        Texture2D PegarQuadro(Texture2D[] imagens, float tempo)
        {
            if (imagens == null || imagens.Length == 0)
            {
                return null;
            }
            int indice = (int)(Mathf.Max(0f, tempo) * 7f) % imagens.Length;
            return imagens[indice];
        }

        void CriarEstilos()
        {
            legenda = new GUIStyle(GUI.skin.label);
            legenda.fontSize = 12;
            legenda.fontStyle = FontStyle.Bold;
            legenda.normal.textColor = new Color(0.79f, 0.71f, 1f);

            titulo = new GUIStyle(GUI.skin.label);
            titulo.fontSize = 21;
            titulo.fontStyle = FontStyle.Bold;
            titulo.normal.textColor = Color.white;

            texto = new GUIStyle(GUI.skin.label);
            texto.fontSize = 16;
            texto.wordWrap = true;
            texto.richText = true;
            texto.normal.textColor = new Color(0.88f, 0.92f, 1f);
        }

        void DesenharFundo(Rect area, Color cor)
        {
            GUI.color = cor;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
        }
    }
}
