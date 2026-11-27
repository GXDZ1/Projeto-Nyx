# Mapa do projeto Nyx

Este guia ajuda a equipe a encontrar cada parte do protótipo e entender o papel dos scripts. O código segue uma organização simples em C#: uma classe por arquivo, tipos explícitos, variáveis claras e métodos curtos.

## Pastas

| Pasta | O que fica aqui |
| --- | --- |
| `Art/PersonagemECenario` | Sprites principais do personagem e do cenário. |
| `Art/Personagens` | Cientistas e personagens de fundo. |
| `Art/Guardas` | Variações de guarda e quadros de animação. |
| `Art/Armadilhas` | Sprites de laser, espinhos, ácido, vapor, esmagador e dispositivos. |
| `Art/Inventario` | Ícones do inventário, contador de munição, recarga e caixas verdes. |
| `Art/Generated/Fire` | Quadros de animação do fogo usados na fase. |
| `Scenes` | Cenas das fases do jogo. |
| `Scripts/Personagem` | Movimento, animações, inventário e mapa de controles (`MapaNyx.inputactions`). |
| `Scripts/Inimigos` | Patrulha, visão, ataque e projéteis dos guardas. |
| `Scripts/Portais` | Superfícies válidas, aberturas de portal e disparo da arma. |
| `Scripts/Fase` | `GameManager`, `Fase`, regras da fase (`MaintenanceLevel`), tutorial, checkpoints e cientistas. |
| `Scripts/Interacao` | Caixas empurráveis e caixas de munição. |
| `Scripts/Perigos` | Fogo, espinhos, ácido, armadilhas temporizadas e esmagador. |
| `Scripts/Animacao` | Animação simples que alterna sprites em sequência. |

## Scripts principais

- `GameManager.cs`: gerenciador global (Singleton com `DontDestroyOnLoad`) que controla a lista de fases, troca de cenas, reinício e ações de menu.
- `Fase.cs`: classe serializável que guarda o nome da cena, título e ponto de spawn de cada fase.
- `Prisoner.cs`: lê os controles do jogador (compatível com `PlayerInput` / `MapaNyx.inputactions` e teclado), move o corpo, faz o pulo e verifica se está no chão.
- `PrisonerSpriteAnimator.cs`: escolhe o sprite certo para parado, andando, pulando e atirando.
- `InventarioJogador.cs`: controla carregador, reserva, recarga e o HUD do inventário na tela.
- `CaixaMunicao.cs`: anima a caixa verde e entrega munição ao encostar no jogador.
- `MaintenanceLevel.cs`: reúne as regras da fase atual, como a célula de energia, a saída, a câmera e a travessia pelos portais.
- `PortalSurface.cs`: define onde um portal pode ser colocado na parede ou no chão.
- `PortalPad.cs`: representa cada abertura de portal e detecta quando o jogador ou uma caixa atravessa.
- `PortalBolt.cs`: move o disparo da arma de portais até a placa branca.
- `NyxCrate.cs`: ajusta a física das caixas empurráveis.
- `GuardaSeguranca.cs`: patrulha o setor, persegue e atira quando enxerga o jogador, com feedback visual de dano usando `Invoke`.
- `ProjetilGuarda.cs`: move o tiro do guarda e verifica se acertou o jogador ou uma parede.
- `NyxCheckpoint.cs`: salva um ponto seguro em cada setor.
- `NyxFireHazard.cs` e `NyxSpikeHazard.cs`: perigos fixos que devolvem o jogador ao último ponto seguro.
- `NyxTimedTrap.cs` e `NyxCrusherTrap.cs`: armadilhas com ciclo de aviso, ativação e pausa.
- `NyxDamageZone.cs`: região fatal sob vãos (como ácido).
- `SpriteLoop.cs`: alterna sprites em sequência em elementos do cenário.

## Conceitos de C# e Unity usados no projeto

- `Awake` e `Start`: inicializam componentes (`GetComponent<T>()`) e o `GameManager` Singleton.
- `Update`: controla leitura de comandos, animações e regras da fase.
- `FixedUpdate`: aplica velocidade (`Rigidbody2D.linearVelocity`) e física do pulo/caixas.
- `OnTriggerEnter2D` e `OnTriggerStay2D`: detectam checkpoints, perigos, munição e portais.
- `Invoke`: atrasa a restauração da cor do inimigo após levar dano.
- `[System.Serializable]` e `List<Fase>`: permitem configurar as fases no Inspector.
- `PlayerInput` + `MapaNyx.inputactions`: mapeia ações de movimento, pulo, interação e armas.

## Abrir e jogar

Abra o projeto com a versão da Unity indicada em `ProjectSettings/ProjectVersion.txt`. A fase principal é `Scenes/Manutencao_Interativa.unity`.

Ao concluir a manutenção, a porta leva para `Scenes/Fuga_02.unity` e depois para `Scenes/Nucleo_03.unity`.

- **A/D** ou **setas**: andar e empurrar caixas.
- **Espaço**: pular. Segurar deixa o salto mais alto.
- **Mouse**: mirar. Com o lançador, esquerdo abre o portal roxo e direito abre o verde; com a pistola, esquerdo atira.
- **E**: pegar a pistola, pegar/soltar/instalar a célula e interagir com a porta e terminais.
- **Q**: trocar entre a pistola e o lançador de portais.
- **R**: recarregar a pistola.
- **F5**: reiniciar a fase.
