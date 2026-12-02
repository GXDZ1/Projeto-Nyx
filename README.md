# Além do Portal: Fuga de Nýx

Nýx é um jogo 2D de plataforma e quebra-cabeças feito na Unity. Um prisioneiro usa uma arma de portais para escapar de uma prisão lunar, passando por fases com armadilhas, guardas e quebra-cabeças simples.

## Como jogar na Unity

1. Abra o projeto no Unity Hub.
2. Abra a cena `Assets/Nyx/Scenes/Manutencao_Interativa.unity` e aperte **Play**.
3. As 3 fases (`Manutencao_Interativa`, `Fuga_02` e `Nucleo_03`) já estão configuradas em **File > Build Settings**.

## Scripts do projeto (`Assets/Nyx/Scripts/`)

O projeto tem apenas **6 scripts simples em português**:
- `GameManager.cs` — regras da fase, câmera, checkpoints, célula/porta e troca de cena.
- `Jogador.cs` — movimento, pulo, mira de portais, pistola e interações.
- `Portal.cs` — teleporte entre o portal roxo e o portal verde.
- `Guarda.cs` — patrulha simples entre dois pontos.
- `Perigo.cs` — fogo, ácido e armadilhas.
- `Tiro.cs` — projétil da pistola.

Mais detalhes em [Assets/Nyx/README.md](Assets/Nyx/README.md).

## Controles

| Controle | Ação |
| --- | --- |
| **A / D** ou **Setas** | Andar |
| **Espaço** | Pular |
| **Mouse esquerdo** | Abrir portal roxo (ou atirar com a pistola) |
| **Mouse direito** | Abrir portal verde |
| **E** | Pegar célula/pistola, ligar terminal e entrar na porta |
| **Q** | Trocar entre lançador de portais e pistola |
| **F5** | Reiniciar a fase |
