# Resumo do projeto PickEm

## O que é feito

O PickEm é um pequeno jogo 3D desenvolvido em **Unity 2022.3.7f1**, com scripts em **C#**. O jogador percorre um cenário com chão, paredes e árvores para recolher caixas antes de terminar o tempo. O projeto aplica geração de variáveis aleatórias à duração da partida, à quantidade de caixas e às posições onde aparecem.

## Funcionamento

1. No início, é sorteada a duração da partida e a quantidade de caixas a recolher.
2. Uma caixa aparece numa posição aleatória e cai por ação da física.
3. O jogador avança/recuа com **W/S ou setas cima/baixo** e roda com **A/D ou setas esquerda/direita**.
4. Ao colidir com a caixa identificada pela tag `Box`, esta é reposicionada para a recolha seguinte.
5. Quando termina o tempo ou se atinge o limite de recolhas, o jogador é desativado. A interface apresenta o tempo restante em segundos.

## Componente probabilística

- **Duração:** distribuição exponencial, gerada por transformação inversa: `X = -ln(1-U)/λ`, com `λ = 1/30`. A média teórica é 30 segundos; o resultado é arredondado para inteiro.
- **Quantidade de caixas:** distribuição binomial `B(8, 0,7)`. O código calcula as probabilidades com combinações e fatoriais e acumula-as até alcançar um valor uniforme sorteado. A média teórica é 5,6 caixas.
- **Posições:** coordenadas X e Z uniformes num intervalo configurável. Na cena `LatestVersion`, os limites são aproximadamente -20 a 20. São usados raycasts para tentar evitar locais com a tag `Obstacle`.

## Organização

| Elemento | Responsabilidade |
|---|---|
| `Assets/Scripts/GameManager.cs` | Sorteios, temporizador, referências globais e fim da partida. |
| `Assets/Scripts/PlayerController.cs` | Movimento, rotação e deteção de recolhas por colisão. |
| `Assets/Scripts/BoxSpawner.cs` | Posicionamento aleatório, validação do local, reutilização da caixa e contagem de recolhas. |
| `Assets/LatestVersion.unity` | Cena que reúne os gestores, cenário, jogador, caixa e interface. |
| `Assets/Scenes/SampleScene.unity` | Segunda cena existente no projeto. |
| `Assets/Prefabs` e `Assets/Materials` | Objetos reutilizáveis (jogador, caixa, árvores e spawner) e materiais visuais. |
| `Packages` e `ProjectSettings` | Dependências e configurações do Unity, incluindo física, controlos e tags. |
| `Library`, `Logs` e `UserSettings` | Cache, registos e preferências do editor. |

Os gestores usam o padrão Singleton; o `GameManager` também centraliza referências aos componentes. A interface utiliza TextMesh Pro.

## Limitações observadas no código

- **Contagem com uma caixa extra:** a primeira caixa é criada sem incrementar o contador. Para um sorteio de N caixas, o fluxo permite N+1 recolhas; mesmo N=0 cria uma caixa.
- **Validação dos locais frágil:** o cálculo dos vértices sobrescreve os mesmos elementos durante o ciclo, não aplica escala/rotação e inclui inicialmente um vetor zero no cálculo do centro. Pode verificar pontos incorretos.
- **Fim de jogo simples:** `GameOver()` desativa o jogador; não implementa um ecrã de vitória/derrota, pontuação ou reinício. O temporizador continua a atualizar após terminar por recolhas.
- **Referências temporais diferentes:** as colisões verificam `Time.time`, enquanto o temporizador usa `Time.timeSinceLevelLoad`; isto pode causar diferenças ao carregar outra cena.
- **Build por configurar:** a lista de cenas em `EditorBuildSettings` está vazia.

## Conclusão e âmbito

É um protótipo de recolha de objetos que demonstra distribuições exponencial, binomial e uniforme dentro de um jogo Unity. Foram analisados os três scripts próprios, as cenas, prefabs, materiais e configurações relevantes. Não existem relatório, README ou notebook próprios dentro desta pasta. A análise foi estática: não foi executado o jogo nem validada uma build. Os ficheiros de cache e bibliotecas externas não constituem implementação própria do grupo.
