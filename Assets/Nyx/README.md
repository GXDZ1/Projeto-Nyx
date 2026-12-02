# Projeto Nyx — Guia Simples

O projeto foi simplificado no mesmo estilo de **O Aventureiro**: apenas **6 scripts C# curtos e em português**, usando os recursos nativos da própria Unity (Cenas, Tags, Colliders, Rigidbody2D, Prefabs, Animator e UI/Canvas).

## Scripts (`Assets/Nyx/Scripts/`)

| Script | O que faz |
| --- | --- |
| `GameManager.cs` | Controla a fase atual, câmera, portais, célula de energia, terminal, porta, checkpoints e troca de cena. |
| `Jogador.cs` | Andar (`A/D`), pular (`Espaço`), abrir portais (`Mouse Esq/Dir`), atirar (`Mouse Esq` com pistola), interagir (`E`) e trocar arma (`Q`). |
| `Portal.cs` | Teleporta o jogador de um portal para o outro ao encostar no trigger. |
| `Guarda.cs` | Patrulha simples entre `pontoA` e `pontoB`; encostou no jogador, volta ao checkpoint; 3 tiros derrotam. |
| `Perigo.cs` | Fogo, ácido, espinhos, laser ou esmagador; encostou no jogador, volta ao checkpoint (pode alternar liga/desliga). |
| `Tiro.cs` | Projétil simples da pistola que anda reto e dá dano no `Guarda`. |

## Tags da Unity usadas

Configuradas em **Project Settings > Tags and Layers**:
- `Player`: o personagem `Prisioneiro`.
- `PlacaPortal`: placas brancas onde o jogador pode abrir portais.
- `Checkpoint`: pontos de retorno da fase.
- `Perigo`: fogo, ácido e armadilhas.
- `Inimigo`: guardas.

## Como expandir direto na Unity (sem código extra)

- **Editar fases:** abra `Manutencao_Interativa`, `Fuga_02` ou `Nucleo_03` em `Assets/Nyx/Scenes/` e mova/duplique objetos direto na cena.
- **Criar novas placas de portal ou checkpoints:** basta colocar um objeto com `BoxCollider2D` (`Is Trigger`) e escolher a Tag `PlacaPortal` ou `Checkpoint` no Inspector.
- **Animações:** adicione um `Animator` com `.controller` no `Prisioneiro` (com parâmetro bool `andando`) ou nos guardas.
- **UI:** crie um `Canvas` com um `Text` na Unity e arraste para o campo `Texto Status` no `GameManager`.
- **Prefabs:** arraste Prefabs opcionais em `Portal Roxo Prefab`, `Portal Verde Prefab` e `Tiro Prefab` no `GameManager`.

## Controles

- **A / D** ou **Setas**: andar.
- **Espaço**: pular.
- **Mouse esquerdo**: abrir portal roxo (ou atirar quando estiver com a pistola).
- **Mouse direito**: abrir portal verde.
- **E**: pegar célula/pistola, ativar terminal e entrar na porta.
- **Q**: alternar entre portais e pistola (após pegar a pistola).
- **F5**: reiniciar a fase.
