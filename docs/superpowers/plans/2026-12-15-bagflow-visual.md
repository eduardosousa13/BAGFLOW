# BAGFLOW — plano de melhoria visual

**Data:** 15/12/2026. **Estado:** implementação em `feature/visual-polish`; implementação e validação local concluídas; 150 testes EditMode + 11 PlayMode e capturas nas duas resoluções. Ver `docs/IMPLEMENTACAO_2026-12-15.md`.

**Objetivo:** transformar o aspeto esquemático atual numa linha de bagagens 2D reconhecível, legível e apelativa numa apresentação, aproveitando a aplicação existente.

**Arquitetura:** manter a vista superior e o Canvas/uGUI atuais. A camada Presentation continua a representar os snapshots do motor; sprites, disposição e feedback visual podem mudar sem modificar distribuições, tempos ou decisões operacionais. A factory e os prefabs guardados devem produzir a mesma interface.

**Tecnologia:** Unity 6000.6.7f1, C#, uGUI e sprites PNG; ferramentas e packages já presentes no projeto.

**Módulo desta preparação:** documentação de desenho visual, na branch local `feature/final-scene-integration`. Durante esta fase escreve-se apenas este plano. A auditoria e as suas evidências permanecem separadas e preservadas. A execução posterior deverá usar uma branch própria, por exemplo `feature/visual-polish`, criada sobre a base de integração escolhida nessa altura.

## 1. Diagnóstico e direção recomendada

A avaliação parte da estrutura e do desenho definidos no código e nos prefabs. O acesso gráfico ao Unity falhou na auditoria; por isso, proporções, tamanhos e cores abaixo são uma proposta a confirmar numa captura real, não um resultado visual já observado e aprovado.

O problema principal é a composição: a área do mundo é alta, mas o percurso ocupa uma faixa horizontal estreita. As estações são sobretudo painéis retangulares, as malas têm poucos traços identificáveis e as 14 métricas recebem um destaque semelhante. A interface explica o processo, mas transmite mais a ideia de diagrama do que de equipamento em funcionamento.

| Alternativa | Benefício | Custo e limitação | Decisão |
|---|---|---|---|
| Linha industrial 2D vista de cima | Equipamentos reconhecíveis, boa leitura e reaproveitamento da estrutura | Exige rever composição e criar um conjunto pequeno de sprites coerentes | Recomendada |
| Refinar apenas o dashboard e as cores | Mudança menor, útil para uma intervenção curta | Mantém a cena com aspeto de esquema; ganho visual limitado | Plano de redução de âmbito |
| Perspetiva isométrica em 2D | Pode acrescentar profundidade aparente | Complica desenho, alinhamento, sobreposição e leitura da fila | Fora da primeira versão |

Direção: **uma pequena instalação aeroportuária vista de cima, com um painel de controlo discreto**. Profundidade sugerida por desenho de bordas e sombras simples. Sem converter a cena para 3D ou acrescentar física.

## 2. Composição do ecrã

Referência de desenho: 1920×1080, com verificação adicional a 1366×768.

| Região | Conteúdo e comportamento |
|---|---|
| Cabeçalho compacto | BAGFLOW, nome do cenário, estado textual e relógio simulado |
| Cena principal, cerca de 72% da largura útil | Entrada → transporte → fila → scanner → separação para duas saídas; desenho ocupa a área disponível, sem grandes zonas decorativas vazias |
| Painel lateral, cerca de 28% | Quatro métricas em destaque e estatísticas secundárias mais compactas |
| Barra inferior | Iniciar, pausar/retomar, reiniciar, velocidades, exportar e acesso à configuração |
| Configuração em painel sobreposto | Quantidade, seed, chegadas e parâmetros avançados; campos continuam editáveis e validados |

As percentagens orientam o protótipo; o critério final é a legibilidade, não conservar um número à custa de texto cortado. A barra inferior deve evitar reduzir demasiado a altura útil nas resoluções menores.

Métricas principais: **concluídas N/N**, **malas na fila**, **espera média** e **utilização do scanner**. Aprovadas/sinalizadas ficam também nas respetivas saídas. As restantes métricas continuam disponíveis em formato compacto, com rótulos e unidades claros. Não eliminar informação para obter um painel mais limpo.

O estado geral deve distinguir PRONTO, EM EXECUÇÃO, EM PAUSA e CONCLUÍDA. O bloqueio do tapete aparece como um aviso operacional próprio, porque o scanner pode continuar a trabalhar durante o bloqueio.

## 3. Identidade e elementos gráficos

### Ambiente

- Fundo azul-acinzentado, menos próximo de preto do que o atual, com bom contraste em projetor.
- Piso industrial com textura discreta e marcas de circulação apenas junto ao equipamento.
- Painéis com poucos níveis de superfície, margens consistentes e bordas suaves; evitar uma moldura em torno de cada elemento.
- Azul para interação/seleção; âmbar para atenção; identificação de aprovado/sinalizado por texto e símbolo, além da cor.
- Tipografia atual na primeira passagem; só considerar outra fonte se a inspeção mostrar um problema concreto de leitura. Nenhuma migração de sistema de texto como pré-requisito estético.

### Tapete e scanner

- Tapete com estrutura lateral, superfície e textura repetida que indique o movimento; reutilizar o comportamento de BeltView.
- Scanner com corpo, abertura de entrada/saída e faixa luminosa, claramente reconhecível como máquina e distinto dos painéis de métricas.
- Fila fisicamente legível antes do scanner, mantendo a ordem FIFO do motor. Indicar o excesso com `+N em espera` sem sobrepor centenas de malas.
- Saídas com zonas marcadas e rótulos APROVADAS / SINALIZADAS; símbolos diferentes reforçam a distinção.
- A decoração deve ajudar a ler o percurso. Não acrescentar passageiros, voos ou salas sem função no modelo.

### Malas

- Silhueta de mala vista de cima: pega, rodas e uma ou duas nervuras discretas.
- Duas ou três variantes de aparência com dimensões visuais equivalentes. A variante pode depender do ID; não acrescentar sorteios ao motor nem usar o peso para inferir tamanho físico.
- Corpo em tons moderados; estado por contorno/etiqueta. A seleção tem uma marca própria para não se confundir com estado ou peso.
- ID legível; o peso completo aparece num pequeno painel de detalhe ao selecionar a mala.
- Marcador de peso elevado com símbolo e texto curto. Usar o limiar aceite para a execução, incluindo quando difere de 23 kg.
- Não colocar ID, peso completo, estado e progresso em letra minúscula dentro de todas as malas: isso pioraria a apresentação.

Conjunto de arte inicial limitado: duas ou três malas, um scanner, uma textura de tapete e alguns símbolos. Podem ser sprites próprios simples; não é necessário adquirir um pacote de assets.

## 4. Movimento e feedback

O movimento deve comunicar o estado real, sem inventar etapas ou retardar a lógica para acomodar animações.

| Situação | Feedback previsto | Condição |
|---|---|---|
| Transporte | Deslocação suave e textura do tapete em movimento | Posição continua a derivar de TransportProgress01 |
| Entrada no scanner | Realce discreto e progresso visível | Apenas quando o estado lógico é Scanning |
| Inspeção concluída | Símbolo de resultado e deslocação breve para a saída | Contagens atualizam com o motor, sem esperar por um efeito gráfico |
| Tapete bloqueado | Textura parada, aviso âmbar e símbolo de pausa no equipamento | Scanner não é mostrado como parado se continuar ocupado |
| Pausa do utilizador | Estado EM PAUSA e suspensão do movimento operacional | Após renderizar o snapshot de pausa, malas e tapete deixam de avançar visualmente |
| Reset | Limpar seleção, progresso visual e avisos da execução anterior | Reutilizar o fluxo de reset existente |
| Conclusão | Resumo compacto e exportação destacada | Surge só quando o motor indica IsComplete |

Reutilizar a interpolação existente antes de introduzir qualquer novo sistema de animação. Evitar flashes constantes, partículas, sons e animações demoradas. Em 20× é aceitável não se observar cada transição intermédia; não se deve abrandar o motor para as mostrar.

## 5. Relação com a auditoria

| Correção auditada | Integração no trabalho visual |
|---|---|
| Peso invisível / limiar sem efeito | Resolver na fase de malas e detalhe, com o limiar da configuração aceite |
| Perfis de demonstração ausentes | Reservar no cabeçalho/configuração espaço para os perfis; os valores e a análise experimental são definidos no trabalho funcional correspondente |
| Acessibilidade das cores | Acrescentar símbolos e rótulos; não resolver apenas trocando vermelho por outra cor |
| Dashboard em português com ponto decimal | Usar formatação portuguesa na interface, preservando o contrato de CSV/JSON |
| Documentação desatualizada | Atualizar o guia visual após a integração; as restantes correções documentais seguem a auditoria |
| Problemas no notebook | Trabalho separado; não bloqueia a escolha do aspeto da simulação |

Não desenvolver duas soluções concorrentes para o peso ou para os perfis. O plano visual define a apresentação; a auditoria mantém os critérios de coerência matemática e funcional.

## 6. Mapa de ficheiros para a implementação posterior

Todos os caminhos seguintes são relativos à raiz BAGFLOW.

| Ficheiro / área | Responsabilidade prevista |
|---|---|
| `Assets/Scripts/Presentation/UiTheme.cs` | Paleta, estilos e referências de sprites |
| `Assets/Scripts/Presentation/UiBuilder.cs` | Reutilizar controlos; ajustar margens e estados visuais onde necessário |
| `Assets/Scripts/Presentation/BagflowUiFactory.cs` | Composição, hierarquia visual, construção de equipamento e painel lateral |
| `Assets/Scripts/Presentation/BaggageWorldView.cs` | Âncoras do percurso, representação dos estados e seleção por ID |
| `Assets/Scripts/Presentation/BaggageSpriteView.cs` | Aspeto da mala, ID, seleção e marcador de peso |
| `Assets/Scripts/Presentation/BeltView.cs` | Textura de movimento e bloqueio, mantendo a relação com o tempo simulado |
| `Assets/Scripts/Presentation/ScannerView.cs` | Aspeto do scanner, estado e progresso |
| `Assets/Scripts/Presentation/DashboardView.cs` | Hierarquia de métricas, mensagens e formatação |
| `Assets/Scripts/Presentation/SimulationControlPanel.cs` | Disposição e indicação dos controlos; conservar eventos existentes |
| `Assets/Scripts/Presentation/BagflowUi.cs` | Coordenar seleção, estado de execução e dados visuais entre vistas |
| `Assets/Scripts/Presentation/BaggageDetailsView.cs` — novo | Mostrar os campos reais da mala selecionada; não guardar uma cópia autoritativa do domínio |
| `Assets/Scripts/Presentation/Editor/BagflowUiBuilder.cs` | Construção reproduzível dos assets e referências aos sprites |
| `Assets/Sprites/Visual/` — nova pasta | Pequeno conjunto de PNG com os respetivos .meta |
| `Assets/Prefabs/BAGFLOW_UI.prefab` e `BaggageSpriteView.prefab` | Persistir o resultado da factory e as referências verificadas |
| `Assets/Tests/Editor/Presentation/` | Regressões de seleção, pool, limiar, pausa, layout e controlos |
| `Assets/Tests/Editor/FinalIntegration/` | Verificar a integração na cena guardada |

Não criar um componente novo para cada detalhe decorativo. Separar apenas o painel de detalhe, que tem uma responsabilidade própria. Não fazer uma reorganização geral da camada Presentation durante este trabalho.

Se a UI não dispuser da configuração aceite, acrescentar uma notificação local no controlador, após um arranque bem-sucedido, para entregar uma cópia à apresentação. O reset deve reapresentar a configuração original. Não usar os campos ainda não aplicados do formulário como fonte do limiar. Essa integração pontual será especificada antes de editar o controlador; não exige alterar os contratos centrais nem o motor.

## 7. Fases e critérios de aceitação

### Fase 1 — Fixar o desenho antes de reconstruir a interface

- [ ] Obter uma captura da MainSimulation atual em 16:9 quando o Editor estiver acessível.
- [ ] Preparar uma maquete estática com o cenário de 60 malas a meio, usando os conteúdos e a disposição deste plano.
- [ ] Mostrar também o estado de bloqueio e o detalhe de uma mala pesada na mesma linguagem visual.
- [ ] Rever se se reconhecem entrada, transporte, FIFO, scanner e duas saídas sem explicação oral.
- [ ] Escolher a composição final antes de produzir todos os sprites ou alterar prefabs.

**Saída:** uma referência visual concreta para guiar a execução. Uma maquete não é prova de que a cena já funciona.

### Fase 2 — Hierarquia e composição

- [x] Aplicar a paleta e reorganizar cabeçalho, mundo, métricas e barra de controlo na factory.
- [x] Manter todas as métricas acessíveis, destacando apenas as quatro principais.
- [x] Ajustar a geometria visual para o percurso ocupar o espaço útil.
- [ ] Confirmar campos avançados e botões acessíveis nas duas resoluções de referência.
- [ ] Rever o resultado na sandbox antes de integrar a cena principal.

**Saída:** interface mais legível, ainda com arte simples. Se esta fase não melhorar a leitura, rever a composição antes de decorar.

### Fase 3 — Equipamentos e malas

- [ ] Criar/importar o conjunto pequeno de sprites definido no desenho.
- [x] Atualizar a construção das estações e do visual da mala.
- [x] Definir referências de sprites tanto para a factory usada em testes como para o prefab guardado.
- [ ] Confirmar a ordem de desenho: piso, equipamento, malas, indicadores e detalhe.
- [ ] Manter visível a ordem da fila e os contadores de elementos ocultos.

**Saída:** a cena passa a parecer uma instalação de bagagens, mantendo o mesmo percurso lógico.

### Fase 4 — Peso, seleção e feedback operacional

- [x] Selecionar uma mala por ID e mostrar peso, estado, transporte nominal e duração sorteada da inspeção quando disponível.
- [x] Para inspeção ainda não iniciada, mostrar “Ainda não iniciada”, em vez de interpretar o valor inicial zero como amostra.
- [x] Atualizar o detalhe a partir dos snapshots; ao sair da representação visível, limpar a seleção de forma explícita.
- [x] Mostrar o marcador de peso com o limiar aceite da execução; testar um valor diferente de 23 kg.
- [x] Ao reutilizar uma mala do pool, limpar marcador, ID anterior e seleção.
- [x] Distinguir pausa do utilizador, bloqueio do tapete e scanner ocupado, usando os estados reais.
- [x] Conservar movimentos suaves, reduzindo efeitos que prejudiquem a leitura nas velocidades elevadas.

**Saída:** a melhoria visual também resolve a visibilidade do peso identificada na auditoria.

### Fase 5 — Integração e verificação final

- [ ] Guardar os prefabs e verificar que continuam ligados ao controlador/composição/exportador existentes.
- [ ] Integrar na MainSimulation pelo responsável da cena, preservando referências serializadas e evitando controladores duplicados.
- [ ] Rever diferenças entre factory, sandbox e prefab: alterar apenas a factory não atualiza automaticamente um prefab já guardado.
- [ ] Verificar que regenerar os assets não desfaz ajustes manuais necessários.
- [ ] Executar as regressões de apresentação relevantes e a suite EditMode completa no Editor.
- [ ] Ensaiar N=1/60/500, ambos os modos de chegada, pausa/retoma, reset, velocidades e exportação.
- [ ] Comparar os CSV lógicos com a base anterior para seeds/configurações idênticas. Ignorar apenas metadados de exportação como data e caminho.
- [ ] Rever o aspeto nas resoluções de referência, com atenção ao tamanho de texto e aos campos avançados.
- [x] Atualizar o guia de demonstração com o novo aspeto e o modo de consultar o peso.

**Saída:** apresentação nova verificada no projeto real. A ausência de acesso ao Editor deve ser reportada como limitação, nunca como validação visual concluída.

## 8. Verificações que realmente interessam

Não criar testes para cores decorativas ou para cada coordenada de layout. Usar inspeção visual para estética e testes automatizados para comportamentos que podem regredir.

| Caso | Resultado esperado |
|---|---|
| Mala com peso abaixo, igual e acima do limiar | Marcador apenas acima; detalhe mostra o peso real |
| Novo arranque inválido | Não substitui o limiar/configuração da execução anterior |
| Reset após editar o formulário | Recupera o limiar da configuração original |
| Reutilização do pool | Sem peso, seleção ou estado visual herdado de outra mala |
| Seleção de mala futura ou oculta | Scheduled não é selecionável; seleção de mala retirada da vista é limpa |
| Bloqueio com scanner ativo | Tapete parado; scanner representa a inspeção em curso |
| Pausa e reset | Sem movimento operacional residual nem detalhes de uma execução anterior |
| N=500 | Sem sobreposição ilegível de centenas de etiquetas; contadores completos |
| Resolução 1366×768 | Controlos clicáveis e nenhuma informação principal cortada |
| Mesma seed e parâmetros | Mesmo CSV lógico antes/depois do trabalho visual |

## 9. Limite de âmbito e prioridade

**Versão necessária:** composição, arte 2D simples, malas reconhecíveis, peso consultável, marcador de peso, estados claros e controlos legíveis.

**Só após essa versão estar concluída:** ajustar pormenores de sombras, texturas e pequenas transições. Um gráfico temporal de fila pode ser avaliado numa melhoria separada, se contribuir para a defesa; não é necessário para obter um bom resultado visual.

**Fora deste plano:** 3D, isometria, física, colisões, passageiros, múltiplos scanners, câmaras móveis, pós-processamento, shaders complexos, packages novos, som e reformulação dos modelos matemáticos.

O critério para acrescentar um detalhe é simples: torna o processo mais reconhecível, torna um estado mais claro ou melhora a leitura? Se não cumprir nenhum destes objetivos, fica de fora da primeira versão.

**Situação após execução:** a composição e os componentes foram implementados com a arte procedural 2D existente, sem novos packages. A migração dos assets guardados está disponível no menu Visual e é aplicada automaticamente ao abrir interativamente o Editor. Falta a aceitação visual em 1920×1080 e 1366×768 e a nova execução de EditMode; não houve captura nem maquete aprovada no Editor neste ambiente.


## Atualização de execução — 15/12/2026

A preparação estática da fase 1 não foi concluída antes da implementação: foi substituída pela inspeção do visual executável. A arte final usa decoração procedural e os sprites existentes, evitando uma segunda coleção de recursos. Os dois prefabs foram efetivamente migrados. Foram executados 160 testes Unity numa passagem aprovada; o teste adicional de capturas e a repetição interativa têm registo próprio. O notebook foi totalmente reexecutado (21 células), com 27 testes Python aprovados. As caixas antigas mantêm o significado original, sem serem marcadas apenas porque existe código. Consultar `docs/IMPLEMENTACAO_2026-12-15.md` para a evidência final e limitações.


### Aceitação final

Passagem final: 150/150 EditMode e 11/11 PlayMode, incluindo UI com N=1/60/500 nos dois modos de chegada. As seis capturas guardadas cobrem parâmetros avançados, peso/bloqueio e fila formada em 1920×1080 e 1366×768. O notebook executou 21 células sem erros e os 27 testes Python passaram. Os critérios de execução local estão documentados na checklist atual; Windows/projetor físico continuam por verificar. A publicação para revisão usa `feature/visual-polish`; a integração na base mantém-se como etapa separada.
