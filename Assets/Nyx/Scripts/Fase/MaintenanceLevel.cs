using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Nyx
{
    public class MaintenanceLevel : MonoBehaviour
    {
        private float alcanceTiroPortal = 48f;
        private float alcanceTiroPistola = 18f;
        private float toleranciaBordaPortal = 0.02f;
        private int mascaraTiroPortal = 768; // Layers 8 (cenário) e 9 (portais)

        public Prisoner player;
        public Camera gameCamera;
        public PortalPad[] pads;
        public Rigidbody2D energyCell;
        public Transform handCell;
        public Transform socket;
        public Transform exit;
        public GameObject securityDoor;
        public SpriteRenderer doorRenderer;
        public Sprite closedDoorSprite;
        public Sprite openDoorSprite;
        public Sprite weaponBulletSprite;
        public Sprite energyCellSprite;
        public GameObject weaponPickup;
        public SpriteRenderer socketIndicator;
        public Sprite boltSprite;
        public Sprite[] purplePortalFrames;
        public Sprite[] greenPortalFrames;
        public bool powerOn;
        public bool completed;
        public bool checkpointReached;
        public bool phaseTwo;
        public bool weaponUnlocked;
        public bool firearmMode;
        public bool followVertical;
        public float fallLimit = -3f;
        public string nextScene;
        public Transform[] exitControls;
        public SpriteRenderer[] exitControlLamps;
        public InventarioJogador inventario;
        public float cameraMinX = 14f;
        public float cameraMaxX = 132f;
        public Rect cameraRoom;
        public int falls;

        public bool Carrying { get; private set; }
        public PortalPad FirstPortal { get; private set; }
        public PortalPad SecondPortal { get; private set; }

        private List<Transform> controlesAtivados = new List<Transform>();
        private Vector2 checkpoint = new Vector2(3f, 0.15f);
        private Vector2 cellHome = new Vector2(36f, 0.5f);
        private float teleportReady;
        private bool portalTraversalActive;
        private bool portalReentryLocked;
        private float portalCameraX;
        private float cameraDesignSize;
        private TutorialPercurso tutorial;

        void Start()
        {
            GarantirGameManager();

            tutorial = GetComponent<TutorialPercurso>();
            if (inventario == null)
            {
                inventario = GetComponent<InventarioJogador>();
            }
            if (inventario == null)
            {
                inventario = gameObject.AddComponent<InventarioJogador>();
            }
            inventario.fase = this;

            if (!phaseTwo && energyCell == null)
            {
                CriarCelulaReserva();
            }

            if (pads != null)
            {
                for (int i = 0; i < pads.Length; i++)
                {
                    if (pads[i] != null)
                    {
                        pads[i].level = this;
                    }
                }
                if (pads.Length > 1 && pads[0] != null && pads[1] != null)
                {
                    pads[0].normal = Vector2.left;
                    pads[1].normal = Vector2.right;
                }
            }

            if (securityDoor != null)
            {
                securityDoor.SetActive(true);
            }
            if (doorRenderer == null && securityDoor != null)
            {
                doorRenderer = securityDoor.GetComponent<SpriteRenderer>();
            }
            DefinirPortaAberta(powerOn);

            if (energyCell != null)
            {
                cellHome = energyCell.position;
                if (!powerOn)
                {
                    energyCell.gameObject.SetActive(true);
                }
            }

            if (player != null)
            {
                player.SetWeaponMode(false);
                checkpoint = player.transform.position;
            }

            inventario.SalvarPontoDeRetorno();

            if (gameCamera != null)
            {
                cameraDesignSize = gameCamera.orthographicSize;
                SeguirCamera(1f);
            }
        }

        void GarantirGameManager()
        {
            if (GameManager.instancia == null)
            {
                GameObject objetoGerenciador = new GameObject("GameManager");
                objetoGerenciador.AddComponent<GameManager>();
            }
            else
            {
                GameManager.instancia.AtualizarIndiceDaCenaAtual();
            }
        }

        void CriarCelulaReserva()
        {
            GameObject celula = new GameObject("Célula auxiliar");
            celula.transform.position = cellHome;
            celula.layer = 8;

            SpriteRenderer renderizador = celula.AddComponent<SpriteRenderer>();
            renderizador.sprite = energyCellSprite;
            renderizador.color = Color.white;
            renderizador.sortingOrder = 8;

            BoxCollider2D colisor = celula.AddComponent<BoxCollider2D>();
            colisor.size = new Vector2(0.8f, 0.8f);

            Rigidbody2D rig = celula.AddComponent<Rigidbody2D>();
            rig.gravityScale = 0.8f;
            rig.constraints = RigidbodyConstraints2D.FreezeRotation;
            energyCell = rig;
        }

        void Update()
        {
            Keyboard teclado = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (portalReentryLocked && Time.time >= teleportReady && !JogadorSobrePortal())
            {
                portalReentryLocked = false;
            }

            if (teclado != null && teclado.f5Key.wasPressedThisFrame)
            {
                if (GameManager.instancia != null)
                {
                    GameManager.instancia.ReiniciarFase();
                }
                else
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
                return;
            }

            if (completed || player == null || portalTraversalActive)
            {
                return;
            }

            if (teclado != null && teclado.qKey.wasPressedThisFrame && weaponUnlocked)
            {
                firearmMode = !firearmMode;
                inventario.ArmaTrocada();
                player.SetWeaponMode(firearmMode);

                if (tutorial != null && tutorial.EnsinaEquipamento(player.transform.position.x))
                {
                    if (firearmMode)
                    {
                        Avisar("Pistola equipada. Q alterna para o lançador de portais.");
                    }
                    else
                    {
                        Avisar("Lançador de portais equipado. Q alterna para a pistola.");
                    }
                }
            }

            if (teclado != null && teclado.rKey.wasPressedThisFrame)
            {
                inventario.TentarRecarregar();
            }

            if (player.transform.position.y < fallLimit)
            {
                Respawn("Você voltou ao último ponto seguro.");
            }

            if (energyCell != null && !powerOn && !Carrying && energyCell.position.y < -3f)
            {
                ReiniciarCelula();
                Avisar("A célula voltou ao ponto onde você a encontrou.");
            }

            if (Carrying && handCell != null)
            {
                handCell.position = (Vector2)player.transform.position + new Vector2(player.Facing * 0.48f, 1.08f);
                handCell.localScale = new Vector3(player.Facing * 0.52f, 0.62f, 1f);
            }

            if (teclado != null && teclado.eKey.wasPressedThisFrame)
            {
                Interact();
            }

            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                if (firearmMode)
                {
                    FireWeapon();
                }
                else
                {
                    AtirarPortal(1);
                }
            }

            if (mouse != null && mouse.rightButton.wasPressedThisFrame && !firearmMode)
            {
                AtirarPortal(2);
            }
            if (teclado != null && teclado.digit1Key.wasPressedThisFrame && !firearmMode)
            {
                AtirarPortal(1);
            }
            if (teclado != null && teclado.digit2Key.wasPressedThisFrame && !firearmMode)
            {
                AtirarPortal(2);
            }
        }

        void LateUpdate()
        {
            float velocidadeCamera = 7f;
            if (portalTraversalActive)
            {
                velocidadeCamera = 11f;
            }
            float fator = Mathf.Clamp01(velocidadeCamera * Time.deltaTime);
            SeguirCamera(fator);
        }

        void SeguirCamera(float suavidade)
        {
            if (player == null || gameCamera == null)
            {
                return;
            }

            float alvoX = player.transform.position.x + 3f;
            if (portalTraversalActive)
            {
                alvoX = portalCameraX + 3f;
            }

            if (cameraRoom.width <= 0f || cameraRoom.height <= 0f)
            {
                Vector3 destino = new Vector3(Mathf.Clamp(alvoX, cameraMinX, cameraMaxX), 4.2f, -10f);
                gameCamera.transform.position = Vector3.Lerp(gameCamera.transform.position, destino, suavidade);
                return;
            }

            float proporcao = Mathf.Max(0.01f, gameCamera.aspect);
            float altura = Mathf.Min(cameraDesignSize, cameraRoom.height * 0.5f, cameraRoom.width / (2f * proporcao));
            gameCamera.orthographicSize = altura;

            float meiaLargura = altura * proporcao;
            float x = Mathf.Lerp(gameCamera.transform.position.x, alvoX, suavidade);
            float minX = cameraRoom.xMin + meiaLargura;
            float maxX = cameraRoom.xMax - meiaLargura;
            float minY = cameraRoom.yMin + altura;
            float maxY = cameraRoom.yMax - altura;

            float y = 4.2f;
            if (followVertical)
            {
                y = Mathf.Lerp(gameCamera.transform.position.y, player.transform.position.y + 3f, suavidade);
            }

            float finalX = cameraRoom.center.x;
            if (minX < maxX)
            {
                finalX = Mathf.Clamp(x, minX, maxX);
            }

            float finalY = cameraRoom.center.y;
            if (minY < maxY)
            {
                finalY = Mathf.Clamp(y, minY, maxY);
            }

            gameCamera.transform.position = new Vector3(finalX, finalY, -10f);
        }

        void AtirarPortal(int slot)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || gameCamera == null)
            {
                return;
            }

            Vector2 cursor = gameCamera.ScreenToWorldPoint(mouse.position.ReadValue());
            player.AimAt(cursor);

            Vector2 origem = player.GetWeaponTip();
            Vector2 paraCursor = cursor - origem;
            Vector2 direcao = player.AimDirection;
            if (Vector2.Dot(paraCursor, player.AimDirection) > 0.001f)
            {
                direcao = paraCursor.normalized;
            }

            RaycastHit2D bloqueio = new RaycastHit2D();
            RaycastHit2D[] acertos = Physics2D.RaycastAll(origem, direcao, alcanceTiroPortal, mascaraTiroPortal);

            for (int i = 0; i < acertos.Length; i++)
            {
                RaycastHit2D acerto = acertos[i];
                if (bloqueio.collider != null && acerto.distance > bloqueio.distance + toleranciaBordaPortal)
                {
                    break;
                }

                PortalSurface superficie = acerto.collider.GetComponent<PortalSurface>();
                if (superficie != null && superficie.enabledSurface)
                {
                    Vector2 normalPlaca = superficie.ObterNormalDePosicionamento();
                    if (!superficie.snapToEdge && Vector2.Dot(direcao, normalPlaca) >= -0.005f)
                    {
                        if (!acerto.collider.isTrigger && bloqueio.collider == null)
                        {
                            bloqueio = acerto;
                        }
                        continue;
                    }

                    Vector2 pontoPortal = superficie.CalcularPontoPortal(acerto.point, acerto.normal);
                    Vector2 normalPortal = superficie.CalcularNormalPortal(acerto.normal);
                    DispararRaioPortal(slot, superficie, origem, acerto.point, pontoPortal, normalPortal);
                    return;
                }

                if (!acerto.collider.isTrigger && bloqueio.collider == null)
                {
                    bloqueio = acerto;
                }
            }

            if (bloqueio.collider != null && bloqueio.collider.GetComponentInParent<NyxCrate>() != null)
            {
                Avisar("Uma caixa está no caminho do disparo.");
                return;
            }

            Avisar("Mire na direção de uma placa branca para abrir um portal.");
        }

        public void FireWeapon()
        {
            if (!weaponUnlocked || player == null || gameCamera == null)
            {
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (!inventario.TentarAtirar())
            {
                return;
            }

            Vector2 cursor = gameCamera.ScreenToWorldPoint(mouse.position.ReadValue());
            player.AimAt(cursor);

            Vector2 origem = player.GetWeaponTip();
            Vector2 direcao = player.AimDirection;
            if ((cursor - origem).sqrMagnitude > 0.001f)
            {
                direcao = (cursor - origem).normalized;
            }

            Vector2 fim = origem + direcao * alcanceTiroPistola;
            RaycastHit2D[] acertos = Physics2D.RaycastAll(origem, direcao, alcanceTiroPistola);

            for (int i = 0; i < acertos.Length; i++)
            {
                RaycastHit2D acerto = acertos[i];
                if (acerto.collider == null || acerto.collider.transform.IsChildOf(player.transform))
                {
                    continue;
                }

                GuardaSeguranca guarda = acerto.collider.GetComponentInParent<GuardaSeguranca>();
                if (guarda != null)
                {
                    guarda.TakeDamage(25f, direcao);
                    fim = acerto.point;
                    break;
                }

                if (!acerto.collider.isTrigger)
                {
                    fim = acerto.point;
                    break;
                }
            }

            if (weaponBulletSprite != null)
            {
                GameObject disparo = new GameObject("Disparo da pistola");
                SpriteRenderer render = disparo.AddComponent<SpriteRenderer>();
                render.sprite = weaponBulletSprite;
                render.sortingOrder = 30;
                disparo.transform.position = origem;
                disparo.transform.localScale = Vector3.one * 0.36f;
                StartCoroutine(AnimarDisparoPistola(disparo.transform, origem, fim));
            }

            PrisonerSpriteAnimator animador = player.GetComponent<PrisonerSpriteAnimator>();
            if (animador != null)
            {
                animador.Fire();
            }
        }

        IEnumerator AnimarDisparoPistola(Transform tiro, Vector2 inicio, Vector2 fim)
        {
            float duracao = 0.12f;
            float tempo = 0f;
            while (tempo < duracao && tiro != null)
            {
                tempo += Time.deltaTime;
                float progresso = Mathf.Clamp01(tempo / duracao);
                tiro.position = Vector2.Lerp(inicio, fim, progresso);
                yield return null;
            }
            if (tiro != null)
            {
                Destroy(tiro.gameObject);
            }
        }

        void DispararRaioPortal(int slot, PortalSurface superficie, Vector2 origem, Vector2 impacto, Vector2 ponto, Vector2 normal)
        {
            PrisonerSpriteAnimator animador = player.GetComponent<PrisonerSpriteAnimator>();
            if (animador != null)
            {
                animador.Fire();
            }

            GameObject objetoRaio = new GameObject("Raio do portal");
            PortalBolt raio = objetoRaio.AddComponent<PortalBolt>();
            SpriteRenderer render = objetoRaio.AddComponent<SpriteRenderer>();
            render.sprite = boltSprite;
            if (slot == 1)
            {
                render.color = new Color(0.78f, 0.55f, 1f);
            }
            else
            {
                render.color = new Color(0.35f, 1f, 0.88f);
            }
            render.sortingOrder = 40;
            objetoRaio.transform.localScale = Vector3.one * 0.28f;

            raio.Launch(this, superficie, origem, impacto, ponto, normal, slot);
        }

        public void PlacePortal(PortalPad pad, int slot)
        {
            if (slot == 1)
            {
                if (FirstPortal != null && FirstPortal != pad)
                {
                    PortalSurface superficieAntiga = FirstPortal.surfaceOwner;
                    FirstPortal.SetSlot(0);
                    if (superficieAntiga != null)
                    {
                        superficieAntiga.RefreshPhysics();
                    }
                }
                if (SecondPortal == pad)
                {
                    SecondPortal = null;
                }
                FirstPortal = pad;
            }
            else
            {
                if (SecondPortal != null && SecondPortal != pad)
                {
                    PortalSurface superficieAntiga = SecondPortal.surfaceOwner;
                    SecondPortal.SetSlot(0);
                    if (superficieAntiga != null)
                    {
                        superficieAntiga.RefreshPhysics();
                    }
                }
                if (FirstPortal == pad)
                {
                    FirstPortal = null;
                }
                SecondPortal = pad;
            }

            pad.level = this;
            pad.gameObject.SetActive(true);
            pad.SetSlot(slot);

            if (pad.surfaceOwner != null)
            {
                pad.surfaceOwner.RefreshPhysics();
            }
            if (FirstPortal != null && FirstPortal.surfaceOwner != null)
            {
                FirstPortal.surfaceOwner.RefreshPhysics();
            }
            if (SecondPortal != null && SecondPortal.surfaceOwner != null)
            {
                SecondPortal.surfaceOwner.RefreshPhysics();
            }
        }

        public void PlacePortal(PortalSurface superficie, int slot, Vector2 ponto, Vector2 normal)
        {
            PortalPad outroPortal = SecondPortal;
            if (slot != 1)
            {
                outroPortal = FirstPortal;
            }

            if (outroPortal != null && outroPortal.surfaceOwner == superficie)
            {
                outroPortal.SetSlot(0);
                if (slot == 1)
                {
                    SecondPortal = null;
                }
                else
                {
                    FirstPortal = null;
                }
            }

            PortalPad pad = superficie.GetPortal(slot);
            if (pad == null)
            {
                GameObject obj = new GameObject("Abertura de portal");
                obj.layer = 9;

                BoxCollider2D gatilho = obj.AddComponent<BoxCollider2D>();
                gatilho.isTrigger = true;
                gatilho.size = new Vector2(0.92f, 2.05f);

                pad = obj.AddComponent<PortalPad>();
                pad.runtimeSpawned = true;
                pad.pixelArt = true;
                pad.level = this;

                GameObject visual = new GameObject("Brilho do portal");
                visual.transform.SetParent(obj.transform, false);
                visual.transform.localScale = new Vector3(1.55f, 1.55f, 1f);

                pad.glow = visual.AddComponent<SpriteRenderer>();
                pad.glow.sortingOrder = 20;

                if (superficie.purpleFrames != null)
                {
                    pad.purpleFrames = superficie.purpleFrames;
                }
                else
                {
                    pad.purpleFrames = purplePortalFrames;
                }

                if (superficie.greenFrames != null)
                {
                    pad.greenFrames = superficie.greenFrames;
                }
                else
                {
                    pad.greenFrames = greenPortalFrames;
                }

                if (slot == 1 && pad.purpleFrames != null && pad.purpleFrames.Length > 0)
                {
                    pad.glow.sprite = pad.purpleFrames[0];
                }
                else if (pad.greenFrames != null && pad.greenFrames.Length > 0)
                {
                    pad.glow.sprite = pad.greenFrames[0];
                }

                superficie.SetPortal(slot, pad);
            }

            if (pad.surfaceOwner != null && pad.surfaceOwner != superficie)
            {
                pad.surfaceOwner.ForgetPortal(pad);
            }

            pad.surfaceOwner = superficie;
            if (superficie.GetComponent<Rigidbody2D>() != null)
            {
                pad.transform.SetParent(superficie.transform, true);
            }
            else
            {
                pad.transform.SetParent(null, true);
            }

            superficie.SetPortal(slot, pad);
            pad.SetPose(ponto, normal);
            PlacePortal(pad, slot);
            superficie.RefreshPhysics();
        }

        public void EnterPortal(PortalPad origem)
        {
            if (completed || portalTraversalActive || portalReentryLocked || Time.time < teleportReady)
            {
                return;
            }
            if (FirstPortal == null || SecondPortal == null || player == null || player.bodyCollider == null || !player.body.simulated)
            {
                return;
            }

            PortalPad destino = ObterPortalDestino(origem);
            if (destino == null)
            {
                return;
            }

            Vector2 normalEntrada = origem.normal.normalized;
            Vector2 centroRelativo = player.GetBodyCenter() - (Vector2)origem.transform.position;
            if (origem.surfaceOwner != null)
            {
                if (Vector2.Dot(centroRelativo, normalEntrada) < 0f || !player.IsMovingIntoPortal(normalEntrada))
                {
                    return;
                }
            }

            Vector2 normalSaida = destino.normal.normalized;
            if (destino.surfaceOwner == null && Mathf.Abs(normalEntrada.x) > 0.7f && Mathf.Abs(normalSaida.x) > 0.7f)
            {
                normalSaida = -normalEntrada;
            }

            Bounds limites = player.bodyCollider.bounds;
            Bounds corpoSaida = new Bounds((Vector2)limites.center - player.body.position, limites.size);

            Vector2 pontoSaida = CalcularPontoSaidaPortal(origem, destino, normalSaida, player.body, limites);
            if (!SaidaPortalLivre(pontoSaida, corpoSaida, player.body))
            {
                Avisar("A saída do portal está bloqueada.");
                teleportReady = Time.time + 0.35f;
                return;
            }

            Vector2 velocidadeSaida = CalcularVelocidadeSaidaPortal(origem, normalSaida, player.body.linearVelocity);

            portalTraversalActive = true;
            portalReentryLocked = true;
            StartCoroutine(AtravessarPortal(origem, destino, normalEntrada, normalSaida, pontoSaida, velocidadeSaida, corpoSaida));
        }

        public void EnterPortal(PortalPad origem, NyxCrate caixa)
        {
            if (completed || !caixa.CanEnterPortal(origem))
            {
                return;
            }

            PortalPad destino = ObterPortalDestino(origem);
            if (destino == null || destino == origem)
            {
                return;
            }

            Bounds limites = caixa.Collider.bounds;
            Bounds corpoSaida = new Bounds((Vector2)limites.center - caixa.Body.position, limites.size);
            Vector2 pontoSaida = CalcularPontoSaidaPortal(origem, destino, destino.normal, caixa.Body, limites);

            if (SaidaPortalLivre(pontoSaida, corpoSaida, caixa.Body))
            {
                Vector2 velocidadeSaida = CalcularVelocidadeSaidaPortal(origem, destino.normal, caixa.Body.linearVelocity);
                caixa.ExitPortal(destino, pontoSaida, velocidadeSaida);
            }
        }

        PortalPad ObterPortalDestino(PortalPad origem)
        {
            if (origem == FirstPortal)
            {
                return SecondPortal;
            }
            if (origem == SecondPortal)
            {
                return FirstPortal;
            }
            return null;
        }

        float ExtensaoNaDirecao(Vector2 tamanho, Vector2 direcao)
        {
            return (Mathf.Abs(direcao.x) * tamanho.x + Mathf.Abs(direcao.y) * tamanho.y) * 0.5f;
        }

        Vector2 CalcularPontoSaidaPortal(PortalPad origem, PortalPad destino, Vector2 normalSaida, Rigidbody2D viajante, Bounds limites)
        {
            Vector2 normalOrigem = origem.normal;
            Vector2 tangenteOrigem = new Vector2(-normalOrigem.y, normalOrigem.x);
            Vector2 tangenteSaida = new Vector2(-normalSaida.y, normalSaida.x);
            Vector2 deslocamentoCentro = (Vector2)limites.center - viajante.position;
            Vector2 centroRelativo = (Vector2)limites.center - (Vector2)origem.transform.position;

            float abertura = 1.02f;
            Collider2D gatilhoDestino = destino.GetComponent<Collider2D>();
            if (gatilhoDestino != null)
            {
                abertura = ExtensaoNaDirecao(gatilhoDestino.bounds.size, tangenteSaida);
            }

            float folga = Mathf.Max(0f, abertura - ExtensaoNaDirecao(limites.size, tangenteSaida) - 0.04f);
            float ajusteLateral = Mathf.Clamp(-Vector2.Dot(centroRelativo, tangenteOrigem), -folga, folga);
            float profundidade = ExtensaoNaDirecao(limites.size, normalSaida);

            Vector2 baseSaida = (Vector2)destino.transform.position + normalSaida * (profundidade + 0.13f) - deslocamentoCentro;
            Bounds corpoSaida = new Bounds(deslocamentoCentro, limites.size);

            Vector2 candidato1 = baseSaida + tangenteSaida * ajusteLateral;
            if (SaidaPortalLivre(candidato1, corpoSaida, viajante))
            {
                return candidato1;
            }

            if (SaidaPortalLivre(baseSaida, corpoSaida, viajante))
            {
                return baseSaida;
            }

            if (folga > 0.01f)
            {
                Vector2 candidato2 = baseSaida + tangenteSaida * folga;
                if (SaidaPortalLivre(candidato2, corpoSaida, viajante))
                {
                    return candidato2;
                }

                Vector2 candidato3 = baseSaida - tangenteSaida * folga;
                if (SaidaPortalLivre(candidato3, corpoSaida, viajante))
                {
                    return candidato3;
                }
            }

            return candidato1;
        }

        Vector2 CalcularVelocidadeSaidaPortal(PortalPad origem, Vector2 normalSaida, Vector2 velocidadeEntrada)
        {
            Vector2 normalOrigem = origem.normal;
            Vector2 tangenteOrigem = new Vector2(-normalOrigem.y, normalOrigem.x);
            Vector2 tangenteSaida = new Vector2(-normalSaida.y, normalSaida.x);

            float velocidadeSaida = Mathf.Clamp(-Vector2.Dot(velocidadeEntrada, normalOrigem), 2.8f, 10f);
            float velocidadeLateral = Mathf.Clamp(-Vector2.Dot(velocidadeEntrada, tangenteOrigem), -4.5f, 4.5f);
            return normalSaida * velocidadeSaida + tangenteSaida * velocidadeLateral;
        }

        bool SaidaPortalLivre(Vector2 posicao, Bounds corpo, Rigidbody2D viajante)
        {
            Vector2 centro = posicao + (Vector2)corpo.center;
            Collider2D[] colisoes = Physics2D.OverlapBoxAll(centro, corpo.size, 0f, player.groundMask);

            for (int i = 0; i < colisoes.Length; i++)
            {
                Collider2D col = colisoes[i];
                if (col.attachedRigidbody == viajante)
                {
                    continue;
                }
                if (!col.isTrigger || col.GetComponent<NyxDamageZone>() != null)
                {
                    return false;
                }
            }
            return true;
        }

        bool JogadorSobrePortal()
        {
            if (player == null || player.bodyCollider == null)
            {
                return false;
            }

            Bounds limitesJogador = player.bodyCollider.bounds;
            if (FirstPortal != null)
            {
                Collider2D col1 = FirstPortal.GetComponent<Collider2D>();
                if (col1 != null && col1.enabled && limitesJogador.Intersects(col1.bounds))
                {
                    return true;
                }
            }
            if (SecondPortal != null)
            {
                Collider2D col2 = SecondPortal.GetComponent<Collider2D>();
                if (col2 != null && col2.enabled && limitesJogador.Intersects(col2.bounds))
                {
                    return true;
                }
            }
            return false;
        }

        IEnumerator AtravessarPortal(PortalPad origem, PortalPad destino, Vector2 normalEntrada, Vector2 normalSaida, Vector2 pontoSaida, Vector2 velocidadeSaida, Bounds corpoSaida)
        {
            Rigidbody2D rig = player.body;
            Collider2D col = player.bodyCollider;

            Vector2 inicio = rig.position;
            Vector2 pontoEntrada = (Vector2)origem.transform.position - normalEntrada * 0.4f;
            Vector2 pontoEmergir = pontoSaida - normalSaida * 0.5f;

            portalCameraX = player.transform.position.x;
            rig.simulated = false;
            if (col != null)
            {
                col.enabled = false;
            }

            // Entra no primeiro portal
            float tempo = 0f;
            float duracaoEntrada = 0.18f;
            while (tempo < duracaoEntrada)
            {
                tempo += Time.deltaTime;
                float t = Mathf.Clamp01(tempo / duracaoEntrada);
                Vector2 p = Vector2.Lerp(inicio, pontoEntrada, t);
                player.transform.position = new Vector3(p.x, p.y, player.transform.position.z);
                portalCameraX = Mathf.Lerp(inicio.x, pontoEntrada.x, t * 0.35f);
                yield return null;
            }

            // Sai pelo segundo portal
            rig.position = pontoEmergir;
            player.transform.position = new Vector3(pontoEmergir.x, pontoEmergir.y, player.transform.position.z);
            portalCameraX = Mathf.Lerp(inicio.x, pontoSaida.x, 0.72f);

            tempo = 0f;
            float duracaoSaida = 0.22f;
            while (tempo < duracaoSaida)
            {
                tempo += Time.deltaTime;
                float t = Mathf.Clamp01(tempo / duracaoSaida);
                Vector2 p = Vector2.Lerp(pontoEmergir, pontoSaida, t);
                player.transform.position = new Vector3(p.x, p.y, player.transform.position.z);
                portalCameraX = Mathf.Lerp(portalCameraX, pontoSaida.x, t);
                yield return null;
            }

            if (rig != null)
            {
                bool livre = SaidaPortalLivre(pontoSaida, corpoSaida, rig);
                Vector2 posicaoFinal = checkpoint;
                if (livre)
                {
                    posicaoFinal = pontoSaida;
                }
                else if (SaidaPortalLivre(inicio, corpoSaida, rig))
                {
                    posicaoFinal = inicio;
                }

                rig.position = posicaoFinal;
                player.transform.position = new Vector3(posicaoFinal.x, posicaoFinal.y, player.transform.position.z);
                rig.simulated = true;
                if (col != null)
                {
                    col.enabled = true;
                }

                if (livre)
                {
                    player.Teleport(posicaoFinal, velocidadeSaida);
                    if (Mathf.Abs(velocidadeSaida.x) > 0.08f)
                    {
                        player.AimAt(player.GetBodyCenter() + Vector2.right * Mathf.Sign(velocidadeSaida.x));
                    }
                    teleportReady = Time.time + 0.5f;
                    portalReentryLocked = true;
                }
                else
                {
                    player.Teleport(posicaoFinal, Vector2.zero);
                    teleportReady = Time.time + 0.35f;
                    portalReentryLocked = false;
                    Avisar("A saída do portal foi bloqueada.");
                }
            }

            portalTraversalActive = false;
        }

        void DefinirCelulaCarregada(bool carregando)
        {
            if (energyCell == null)
            {
                return;
            }

            Carrying = carregando;
            energyCell.simulated = !carregando;

            Collider2D colisor = energyCell.GetComponent<Collider2D>();
            if (colisor != null)
            {
                colisor.enabled = !carregando;
            }

            SpriteRenderer renderizador = energyCell.GetComponent<SpriteRenderer>();
            if (renderizador != null)
            {
                renderizador.enabled = !carregando && !powerOn;
            }

            if (handCell != null)
            {
                handCell.gameObject.SetActive(carregando);
            }
        }

        public void Interact()
        {
            if (weaponPickup != null && !weaponUnlocked && Vector2.Distance(player.transform.position, weaponPickup.transform.position) < 2.2f)
            {
                weaponUnlocked = true;
                firearmMode = true;
                player.SetWeaponMode(true);
                inventario.ArmaTrocada();
                weaponPickup.SetActive(false);
                Avisar("Pistola coletada. R recarrega e Q troca entre a pistola e os portais.");
                return;
            }

            if (phaseTwo)
            {
                if (AtivarTerminalDeSaida())
                {
                    return;
                }

                if (exit != null && Vector2.Distance(player.transform.position, exit.position) < 2.6f)
                {
                    if (exitControls != null && controlesAtivados.Count < exitControls.Length)
                    {
                        Avisar("Saída bloqueada. Ative os terminais de emergência (" + controlesAtivados.Count + "/" + exitControls.Length + ").");
                        return;
                    }

                    if (!string.IsNullOrEmpty(nextScene) && GameManager.instancia != null && GameManager.instancia.TrocarDeFase(nextScene))
                    {
                        completed = true;
                        player.Stop();
                        return;
                    }

                    completed = true;
                    player.Stop();
                    Avisar("Fim desta parte da fuga. A saída foi alcançada.");

                    SpriteRenderer renderSaida = exit.GetComponent<SpriteRenderer>();
                    if (renderSaida != null && openDoorSprite != null)
                    {
                        renderSaida.sprite = openDoorSprite;
                    }
                }
                else if (weaponPickup != null && !weaponUnlocked && Vector2.Distance(player.transform.position, weaponPickup.transform.position) < 3.2f)
                {
                    Avisar("Aperte E para pegar a pistola.");
                }
                return;
            }

            if (energyCell == null || socket == null || securityDoor == null)
            {
                return;
            }

            if (Carrying && Vector2.Distance(player.transform.position, socket.position) < 2.3f)
            {
                DefinirCelulaCarregada(false);
                powerOn = true;
                energyCell.gameObject.SetActive(false);
                DefinirPortaAberta(true);

                if (socketIndicator != null)
                {
                    socketIndicator.color = Color.green;
                }
            }
            else if (!powerOn && !Carrying && Vector2.Distance(player.transform.position, energyCell.position) < 2f)
            {
                DefinirCelulaCarregada(true);
            }
            else if (powerOn && ((exit != null && Vector2.Distance(player.transform.position, exit.position) < 2.6f) ||
                Vector2.Distance(player.transform.position, securityDoor.transform.position) < 3.2f))
            {
                if (GameManager.instancia != null && GameManager.instancia.TrocarDeFase("Fuga_02"))
                {
                    completed = true;
                    player.Stop();
                }
                else
                {
                    Avisar("A segunda fase ainda não está habilitada nas cenas do jogo.");
                }
            }
            else if (!powerOn && Vector2.Distance(player.transform.position, securityDoor.transform.position) < 3.2f)
            {
                Avisar("A porta está sem energia. Leve a célula até o terminal.");
            }
            else if (Carrying)
            {
                DefinirCelulaCarregada(false);
                energyCell.gameObject.SetActive(true);
                energyCell.position = (Vector2)player.transform.position + Vector2.up * 1.35f + Vector2.right * player.Facing * 0.45f;
                energyCell.linearVelocity = Vector2.zero;
            }
        }

        bool AtivarTerminalDeSaida()
        {
            if (exitControls == null)
            {
                return false;
            }

            for (int i = 0; i < exitControls.Length; i++)
            {
                Transform controle = exitControls[i];
                if (controle == null || Vector2.Distance(player.transform.position, controle.position) >= 2f)
                {
                    continue;
                }

                if (!controlesAtivados.Contains(controle))
                {
                    controlesAtivados.Add(controle);
                    if (exitControlLamps != null && i < exitControlLamps.Length && exitControlLamps[i] != null)
                    {
                        exitControlLamps[i].color = new Color(0.36f, 1f, 0.57f);
                    }
                }

                if (controlesAtivados.Count == exitControls.Length)
                {
                    Avisar("Saída liberada. Siga para a porta da doca.");
                }
                else
                {
                    Avisar("Terminal ativado (" + controlesAtivados.Count + "/" + exitControls.Length + "). Procure o outro.");
                }
                return true;
            }
            return false;
        }

        void ReiniciarCelula()
        {
            if (energyCell == null)
            {
                return;
            }

            energyCell.gameObject.SetActive(true);
            energyCell.position = cellHome;
            energyCell.simulated = true;
            energyCell.linearVelocity = Vector2.zero;

            Collider2D colisor = energyCell.GetComponent<Collider2D>();
            if (colisor != null)
            {
                colisor.enabled = true;
            }

            SpriteRenderer renderizador = energyCell.GetComponent<SpriteRenderer>();
            if (renderizador != null)
            {
                renderizador.enabled = true;
            }

            if (handCell != null)
            {
                handCell.gameObject.SetActive(false);
            }
            Carrying = false;
        }

        public void Respawn(string mensagem = "Você voltou ao último ponto seguro.")
        {
            if (portalTraversalActive || completed)
            {
                return;
            }

            falls++;
            if (GameManager.instancia != null)
            {
                GameManager.instancia.RegistrarQueda();
            }

            DefinirCelulaCarregada(false);
            if (energyCell != null && !powerOn)
            {
                ReiniciarCelula();
            }

            player.Teleport(checkpoint, Vector2.zero);
            inventario.RestaurarPontoDeRetorno();

            if (!portalReentryLocked)
            {
                teleportReady = Time.time + 0.38f;
            }

            Avisar(mensagem);
        }

        void DefinirPortaAberta(bool aberta)
        {
            if (securityDoor != null)
            {
                securityDoor.SetActive(true);
            }
            if (doorRenderer == null && securityDoor != null)
            {
                doorRenderer = securityDoor.GetComponent<SpriteRenderer>();
            }
            if (doorRenderer != null)
            {
                Sprite spritePorta = closedDoorSprite;
                if (aberta)
                {
                    spritePorta = openDoorSprite;
                }
                if (spritePorta != null)
                {
                    doorRenderer.sprite = spritePorta;
                }
                doorRenderer.enabled = true;
            }
            if (securityDoor != null)
            {
                Collider2D colisor = securityDoor.GetComponent<Collider2D>();
                if (colisor != null)
                {
                    colisor.enabled = false;
                }
            }
        }

        public void SetCheckpoint(Vector2 posicao)
        {
            if (Vector2.Distance(checkpoint, posicao) < 0.5f)
            {
                return;
            }
            checkpoint = posicao;
            checkpointReached = true;
            inventario.SalvarPontoDeRetorno();
            Avisar("Ponto de retorno salvo.");
        }

        public void Avisar(string mensagem)
        {
            if (tutorial != null)
            {
                tutorial.Avisar(mensagem);
            }
        }
    }
}
