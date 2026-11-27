using UnityEngine;
using UnityEngine.InputSystem;

namespace Nyx
{
    public class Prisoner : MonoBehaviour
    {
        public MaintenanceLevel level;
        public Transform visual;
        public Transform weapon;
        public Transform arm;
        public Transform portalWeapon;
        public Transform firearm;
        public SpriteRenderer sprite;
        public Rigidbody2D body;
        public Collider2D bodyCollider;
        public LayerMask groundMask = 257; // Layers 0 (Default) e 8 (cenário)

        public float moveSpeed = 5.5f;
        public float jumpSpeed = 8.6f;
        public float jumpBufferDuration = 0.16f;
        public float coyoteDuration = 0.14f;

        public bool Grounded { get; private set; }
        public bool HasJumped { get; private set; }
        public bool WalkingBackward { get; private set; }
        public int Facing { get; private set; }
        public Vector2 AimDirection { get; private set; }
        public int AimFacing { get; private set; }

        private float horizontalInput;
        private float jumpBufferTime;
        private float coyoteTimer;
        private bool jumpButtonHeld;
        private bool usandoPlayerInput;

        void Awake()
        {
            Facing = 1;
            AimFacing = 1;
            AimDirection = Vector2.right;

            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }
            if (bodyCollider == null)
            {
                bodyCollider = GetComponent<Collider2D>();
            }
            if (portalWeapon == null)
            {
                portalWeapon = weapon;
            }

            if (body != null)
            {
                body.bodyType = RigidbodyType2D.Dynamic;
                body.freezeRotation = true;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                body.WakeUp();
            }

            if (groundMask.value == 0)
            {
                groundMask = 257;
            }

            usandoPlayerInput = GetComponent<PlayerInput>() != null;
        }

        public Vector2 GetBodyCenter()
        {
            if (bodyCollider != null)
            {
                return bodyCollider.bounds.center;
            }
            return body.position + Vector2.up * 0.9f;
        }

        // Eventos compatíveis com o componente PlayerInput (MapaNyx.inputactions)
        public void OnMove(InputAction.CallbackContext input)
        {
            Vector2 leitura = input.ReadValue<Vector2>();
            horizontalInput = leitura.x;
        }

        public void OnJump(InputAction.CallbackContext input)
        {
            if (input.performed)
            {
                jumpBufferTime = jumpBufferDuration;
                jumpButtonHeld = true;
            }
            else if (input.canceled)
            {
                jumpButtonHeld = false;
            }
        }

        void Update()
        {
            if (level != null && level.completed)
            {
                return;
            }

            if (body == null || !body.simulated)
            {
                horizontalInput = 0f;
                jumpBufferTime = 0f;
                jumpButtonHeld = false;
                return;
            }

            if (!usandoPlayerInput)
            {
                LerTeclado();
            }

            AtualizarMira();
            AtualizarDirecaoVisual();
        }

        void LerTeclado()
        {
            Keyboard teclado = Keyboard.current;
            if (teclado == null)
            {
                horizontalInput = 0f;
                jumpButtonHeld = false;
                return;
            }

            bool direita = teclado.dKey.isPressed || teclado.rightArrowKey.isPressed;
            bool esquerda = teclado.aKey.isPressed || teclado.leftArrowKey.isPressed;

            horizontalInput = 0f;
            if (direita)
            {
                horizontalInput += 1f;
            }
            if (esquerda)
            {
                horizontalInput -= 1f;
            }

            if (teclado.spaceKey.wasPressedThisFrame)
            {
                jumpBufferTime = jumpBufferDuration;
            }

            jumpButtonHeld = teclado.spaceKey.isPressed;
        }

        void AtualizarMira()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null && level != null && level.gameCamera != null)
            {
                Vector2 posicaoMouse = mouse.position.ReadValue();
                Vector2 pontoMundo = level.gameCamera.ScreenToWorldPoint(posicaoMouse);
                AimAt(pontoMundo);
                return;
            }

            if (Mathf.Abs(horizontalInput) > 0.01f)
            {
                if (horizontalInput > 0f)
                {
                    AimFacing = 1;
                }
                else
                {
                    AimFacing = -1;
                }
            }

            AtualizarArma();
        }

        void AtualizarDirecaoVisual()
        {
            Facing = AimFacing;
            WalkingBackward = Mathf.Abs(horizontalInput) > 0.01f && (horizontalInput * Facing) < -0.01f;

            if (sprite != null)
            {
                sprite.flipX = Facing < 0;
            }
        }

        void FixedUpdate()
        {
            if (body == null || !body.simulated || (level != null && level.completed))
            {
                return;
            }

            Grounded = EstaNoChao();
            if (Grounded)
            {
                coyoteTimer = coyoteDuration;
            }
            else
            {
                coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.fixedDeltaTime);
            }

            Vector2 velocidade = body.linearVelocity;

            if (jumpBufferTime > 0f && coyoteTimer > 0f)
            {
                velocidade.y = jumpSpeed;
                Grounded = false;
                HasJumped = true;
                coyoteTimer = 0f;
                jumpBufferTime = 0f;
            }
            else
            {
                jumpBufferTime = Mathf.Max(0f, jumpBufferTime - Time.fixedDeltaTime);
            }

            float aceleracao = 24f;
            if (Grounded)
            {
                if (Mathf.Abs(horizontalInput) > 0.01f)
                {
                    aceleracao = 38f;
                }
                else
                {
                    aceleracao = 46f;
                }
            }

            velocidade.x = Mathf.MoveTowards(velocidade.x, horizontalInput * moveSpeed, aceleracao * Time.fixedDeltaTime);

            if (Grounded && velocidade.y < 0f)
            {
                velocidade.y = -1.1f;
            }

            if (velocidade.y < -22f)
            {
                velocidade.y = -22f;
            }

            body.linearVelocity = velocidade;

            if (Grounded)
            {
                body.gravityScale = 2f;
            }
            else if (velocidade.y > 0.15f)
            {
                if (jumpButtonHeld)
                {
                    body.gravityScale = 1.6f;
                }
                else
                {
                    body.gravityScale = 3.7f;
                }
            }
            else
            {
                body.gravityScale = 3.1f;
            }

            if (Grounded && Mathf.Abs(horizontalInput) > 0.01f)
            {
                EmpurrarCaixaAFrente();
            }
        }

        void EmpurrarCaixaAFrente()
        {
            if (bodyCollider == null)
            {
                return;
            }

            Bounds limites = bodyCollider.bounds;
            float lado = Mathf.Sign(horizontalInput);
            Vector2 centro = new Vector2(limites.center.x + lado * (limites.extents.x + 0.08f), limites.center.y);
            Vector2 tamanho = new Vector2(0.22f, limites.size.y * 0.62f);

            Collider2D[] colisoes = Physics2D.OverlapBoxAll(centro, tamanho, 0f, 256);
            for (int i = 0; i < colisoes.Length; i++)
            {
                if (colisoes[i] == null)
                {
                    continue;
                }

                NyxCrate caixa = colisoes[i].GetComponentInParent<NyxCrate>();
                if (caixa != null)
                {
                    caixa.Push(horizontalInput);
                    return;
                }
            }
        }

        bool EstaNoChao()
        {
            if (bodyCollider == null || body.linearVelocity.y > 0.1f)
            {
                return false;
            }

            Bounds limites = bodyCollider.bounds;

            for (int pe = -1; pe <= 1; pe++)
            {
                Vector2 origem = new Vector2(limites.center.x + pe * limites.extents.x * 0.72f, limites.min.y + 0.08f);
                RaycastHit2D[] acertos = Physics2D.RaycastAll(origem, Vector2.down, 0.17f, groundMask);
                for (int i = 0; i < acertos.Length; i++)
                {
                    RaycastHit2D acerto = acertos[i];
                    if (acerto.collider == null || acerto.collider.isTrigger)
                    {
                        continue;
                    }
                    if (acerto.fraction > 0f && acerto.normal.y > 0.55f && acerto.collider.attachedRigidbody != body)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool IsMovingIntoPortal(Vector2 normalSaida)
        {
            if (Vector2.Dot(body.linearVelocity, normalSaida) < -0.05f)
            {
                return true;
            }
            if (Mathf.Abs(normalSaida.x) > 0.7f)
            {
                return (horizontalInput * normalSaida.x) < 0f;
            }
            return normalSaida.y > 0.7f && body.linearVelocity.y <= 0.05f;
        }

        Vector3 ObterPosicaoOmbro()
        {
            return new Vector3(AimFacing * 0.23f, 0.64f, 0f);
        }

        Vector3 ObterPosicaoMao()
        {
            Vector3 ombro = ObterPosicaoOmbro();
            float ajusteCima = Mathf.Max(0f, AimDirection.y) * 0.24f;
            return ombro + (Vector3)AimDirection * 0.30f + Vector3.right * (AimFacing * ajusteCima);
        }

        Vector3 PontoNoSpriteDaArma(float x, float y)
        {
            return new Vector3((x - 16f) / 24f, (8f - y) / 24f, 0f);
        }

        void AtualizarArma()
        {
            float angulo = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
            Quaternion rotacao = Quaternion.Euler(0f, 0f, angulo);
            Vector3 ombro = ObterPosicaoOmbro();
            Vector3 mao = ObterPosicaoMao();

            if (arm != null)
            {
                arm.localPosition = (ombro + mao) * 0.5f;
                Vector3 alcance = mao - ombro;
                float anguloBraco = Mathf.Atan2(alcance.y, alcance.x) * Mathf.Rad2Deg;
                arm.localRotation = Quaternion.Euler(0f, 0f, anguloBraco);
                Vector3 escalaBraco = arm.localScale;
                escalaBraco.x = alcance.magnitude + 0.04f;
                arm.localScale = escalaBraco;
            }

            if (weapon == null)
            {
                return;
            }

            float escala = 0.82f;
            Vector3 cabo = PontoNoSpriteDaArma(10.5f, 12.5f);
            if (weapon == firearm)
            {
                escala = 0.72f;
                cabo = PontoNoSpriteDaArma(8.5f, 11.5f);
            }

            weapon.localScale = new Vector3(escala, escala * AimFacing, 1f);
            weapon.localRotation = rotacao;
            weapon.localPosition = mao - rotacao * Vector3.Scale(cabo, weapon.localScale);
        }

        public void SetWeaponMode(bool usarPistola)
        {
            if (portalWeapon == null)
            {
                portalWeapon = weapon;
            }

            if (portalWeapon != null)
            {
                portalWeapon.gameObject.SetActive(!usarPistola);
            }
            if (firearm != null)
            {
                firearm.gameObject.SetActive(usarPistola);
            }

            if (usarPistola && firearm != null)
            {
                weapon = firearm;
            }
            else
            {
                weapon = portalWeapon;
            }

            AtualizarArma();
        }

        public Vector2 GetWeaponTip()
        {
            if (weapon != null)
            {
                Vector3 ponta;
                if (weapon == firearm)
                {
                    ponta = PontoNoSpriteDaArma(30f, 5.5f);
                }
                else
                {
                    ponta = PontoNoSpriteDaArma(31f, 7.5f);
                }
                return weapon.TransformPoint(ponta);
            }
            return transform.TransformPoint(ObterPosicaoMao());
        }

        public void AimAt(Vector2 ponto)
        {
            float distanciaX = ponto.x - transform.position.x;
            if (Mathf.Abs(distanciaX) > 0.3f)
            {
                if (distanciaX > 0f)
                {
                    AimFacing = 1;
                }
                else
                {
                    AimFacing = -1;
                }
            }

            Vector2 ombro = transform.TransformPoint(ObterPosicaoOmbro());
            Vector2 direcao = ponto - ombro;
            if (direcao.sqrMagnitude > 0.001f)
            {
                AimDirection = direcao.normalized;
            }

            AtualizarArma();
        }

        public void Teleport(Vector2 ponto, Vector2 velocidade)
        {
            if (body == null)
            {
                return;
            }

            body.position = ponto;
            transform.position = new Vector3(ponto.x, ponto.y, transform.position.z);
            body.linearVelocity = velocidade;
            body.WakeUp();

            jumpBufferTime = 0f;
            coyoteTimer = 0f;
            Grounded = false;

            if (Mathf.Abs(velocidade.x) > 0.08f)
            {
                if (velocidade.x > 0f)
                {
                    Facing = 1;
                }
                else
                {
                    Facing = -1;
                }
            }
        }

        public void Teleport(Vector2 ponto)
        {
            Teleport(ponto, Vector2.zero);
        }

        public void Stop()
        {
            horizontalInput = 0f;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }
    }
}
