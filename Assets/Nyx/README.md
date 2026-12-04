# Projeto Nyx — Guia Simples

O projeto segue o mesmo padrão ensinado nas aulas com **O Aventureiro**: apenas **6 scripts C# curtos e em português**, usando recursos nativos da Unity (Cenas, Tags, Colliders, Rigidbody2D, Prefabs, `Instantiate`, `Invoke`, Input Actions, Animator e UI/Canvas).

## Scripts (`Assets/Nyx/Scripts/`)

| Script | O que faz |
| --- | --- |
| `GameManager.cs` | Singleton da fase (`GameManager.instancia`); controla câmera, portais via Prefabs, célula de energia, terminal, porta, checkpoints, troca de cena e botões de menu (`IniciarJogo`, `MenuOpcoes`, `SairDoJogo`). |
| `Jogador.cs` | Movimento com `rig.linearVelocity`, pulo, interação (`E`), troca de arma (`Q`), portais e disparo do prefab `Tiro`. Compatível com `PlayerInput` (`MapaNyx.inputactions`). |
| `Portal.cs` | Teleporta o jogador (`tag == "Player"`) para o `outroPortal` e usa `Invoke("LiberarPortal", 0.5f)` para evitar loop. |
| `Guarda.cs` | Patrulha entre `pontoA` e `pontoB` com `Vector2.MoveTowards`; pisca vermelho com `Invoke("Normalizar", 0.5f)` ao levar dano e é destruído após 3 tiros. |
| `Perigo.cs` | Fogo, ácido, espinhos ou armadilhas (com opção `alternar` liga/desliga); ao encostar no `Player`, chama `GameManager.instancia.Morrer()`. |
| `Tiro.cs` | Move o projétil em linha reta; se encostar na tag `Inimigo`, chama `LevarDano()` no `Guarda` e se destrói. |

## Prefabs (`Assets/Nyx/Prefabs/`)

- `PortalRoxo.prefab` e `PortalVerde.prefab`: instanciados pelo `GameManager` ao abrir portais.
- `Tiro.prefab`: instanciado pelo `Jogador` ao atirar com a pistola.

## Tags da Unity usadas

Configuradas em **Project Settings > Tags and Layers**:
- `Player`: personagem `Prisioneiro`.
- `PlacaPortal`: placas brancas onde o jogador pode abrir portais.
- `Checkpoint`: pontos de retorno da fase.
- `Perigo`: fogo, ácido e armadilhas.
- `Inimigo`: guardas.

## Controles

- **A / D** ou **Setas**: andar.
- **Espaço**: pular.
- **Mouse esquerdo**: abrir portal roxo (ou atirar quando estiver com a pistola).
- **Mouse direito**: abrir portal verde.
- **E**: pegar célula/pistola, ativar terminal e entrar na porta.
- **Q**: alternar entre portais e pistola (após pegar a pistola).
- **F5**: reiniciar a fase.
