# Auditoria BAGFLOW — 15 de dezembro de 2026

> Registo da auditoria anterior à implementação. Para o estado atual, correções e ensaios posteriores, consultar [IMPLEMENTACAO_2026-12-15.md](IMPLEMENTACAO_2026-12-15.md).

## Parecer

O núcleo matemático e operacional está consistente com a especificação técnica atual, e os ensaios executados nesta auditoria não revelaram falhas no motor ou no exportador de domínio. O projeto tem, contudo, lacunas de apresentação e documentação que devem ser resolvidas antes de o considerar fechado: o peso é gerado e validado, mas não é mostrado na simulação; faltam os perfis de demonstração previstos; a documentação de arranque descreve uma versão antiga; e alguns gráficos prejudicam a leitura dos resultados.

A revisão do colega é útil, mas não deve ser aplicada literalmente. Identifica vários problemas reais e reproduz corretamente os resultados existentes. Falha ao afirmar que não existe AGENTS.md na raiz, não demonstra a origem dos parâmetros alternativos que apresenta, e propõe aumentar a amostra da Binomial por uma razão estatisticamente inadequada. A interpretação dos cenários também precisa de ser afinada: os bloqueios têm efeito mensurável, embora pequeno nos parâmetros de base.

Não alterei a implementação, os parâmetros, os dados originais, os packages, as cenas ou os prefabs. Os únicos ficheiros acrescentados são este relatório e as evidências na pasta `docs/auditoria-2026-12-15/`. Não fiz commit nem push.

## 1. Versão e alcance efetivamente auditados

| Elemento | Evidência |
|---|---|
| Repositório local | BAGFLOW, remote configurado para `https://github.com/eduardosousa13/BAGFLOW.git` |
| Branch local | `feature/final-scene-integration` |
| Commit de referência | `323e90612fd6f8efc34026ea7f2454aec5315a7b` — consolidação dos Markdown em docs, 14/12/2026 |
| Estado inicial | Sem alterações indicadas por `git status --short` |
| Unity configurado | 6000.6.7f1, revisão b22767f04f04 |
| Inventário Git | 271 ficheiros rastreados, incluindo 39 ficheiros C# e 21 Markdown em docs |
| Documento confrontado | Anexo «BAGFLOW — Correções e checklist final.docx», quatro páginas, datado de 14/12/2026 |

O documento anexado declara ser um extrato de outra revisão. Esta auditoria confronta integralmente os dez pontos e a checklist desse extrato; não presume ter recebido o documento original completo.

Foram inspecionados o código próprio das camadas Contracts, Probability, Simulation, Integration, Presentation e Export; os testes e a respetiva cobertura; os documentos do repositório; os scripts Python e o notebook com os resultados guardados; os conjuntos CSV/JSON; as configurações de packages e build; e as referências serializadas de cenas/prefabs e os seus metadados. O plano provisório PDF e os materiais académicos relevantes foram usados para distinguir decisões atuais de exemplos e versões anteriores. PickEm é uma referência externa ao simulador BAGFLOW, não uma parte do seu motor.

Os cinco ZIP históricos na pasta PI foram inventariados e comparados com a árvore atual, considerando também os Markdown movidos para docs. Não foram confundidos com implementações concorrentes a integrar. Em particular, o ZIP MAIN antigo difere da versão atual na cena principal, no tratamento de teclado da sandbox e em documentos de integração.

Caches Unity, bibliotecas de terceiros e ficheiros gerados pelo IDE foram tratados como dependências/artefactos, não como código autoral a rever linha a linha. Não foram encontrados GUIDs de assets próprios duplicados, nem ausência de .meta nos scripts, cenas, prefabs, asmdefs e PNG inspecionados. As referências de scripts das cenas e prefabs resolvem para assets do projeto ou packages instalados. Esta verificação estática não substitui a importação no Editor.

Não foi possível confirmar o estado atual do GitHub: `git ls-remote` falhou por resolução de rede e a consulta web do repositório não ficou acessível. As conclusões aplicam-se ao commit local identificado, não certificam uma eventual versão remota posterior.

## 2. Verificações executadas agora

| Verificação | Resultado em 15/12/2026 | Limite |
|---|---|---|
| Testes existentes C# de Probability e Simulation | 58/58 passaram | NUnit sobre Mono fornecido com o Unity, fora do Editor |
| Testes anteriores mais testes de exportação que não dependem de UnityEngine | 76/76 passaram; 3 525 875 asserções no XML | Incluem os 58 anteriores: não somar as duas contagens |
| Testes Python de referência | 7/7 passaram | Não substituem a execução de C#/Unity |
| Suite Python completa | Bloqueada na importação de scipy | Não atribuir este erro ao algoritmo; não declarar 23/23 agora |
| Execuções reais do motor | N=1, 60 e 500, chegadas Constant e Exponential | Motor C# real, execução sem representação gráfica |
| Replay da sessão real | CSV lógico idêntico em 1×/20× e após Reset/Resume, nos dois modos de chegada, N=60 | Exercita SimulationSession; não exercita cliques ou ciclo de vida Unity |
| Experiências adicionais | 2 700 execuções completas, nove cenários × 300 seeds | Não substituem os dados versionados |
| Integridade dos quatro batches guardados | 2 625 execuções, 168 500 registos de malas; sem incoerências nas verificações descritas abaixo | Verificação dos dados existentes, não regeneração pelo Editor |
| Novo Test Runner Unity | Bloqueado antes de obter resultados | UPM falhou ao abrir socket local: `listen EPERM` |
| Acesso gráfico ao Unity | Duas tentativas falharam por timeout do serviço de controlo | Sem inspeção visual ao vivo nesta auditoria |

Nos 76 testes, os corpos dos testes de exportação de domínio foram copiados para uma unidade temporária, retirando apenas os imports e o ensaio de adaptador que exigem Unity. O código de produção foi compilado diretamente dos ficheiros do repositório, sem substituições por motores ou amostradores fictícios. Este resultado não é uma execução de 76 testes no Test Runner do Editor, nem a repetição da suite Unity completa.

Nos batches existentes foram verificadas contagens por seed, soma das decisões Bernoulli contra sinalizadas, limites de peso/transporte nominal, ordem de timestamps e igualdade dos tempos derivados com as diferenças de timestamps. A execução exemplo e o notebook foram também confrontados com os parâmetros e resultados guardados.

Os **155/155 testes Unity e 23/23 Python de 23/10/2026** são resultados históricos relatados em `FINAL_SCENE_INTEGRATION.md`. Não foram confirmados como uma nova execução nesta auditoria. As configurações do projeto original foram preservadas; a tentativa Unity usou uma cópia em `/tmp`.

## 3. Confronto dos dez pontos da revisão

| Ponto do colega | Veredicto | Decisão recomendada |
|---|---|---|
| 1. Cenários pouco distintos, ρ=1,6 | Diagnóstico de congestionamento correto; interpretação incompleta | Acrescentar baixa procura e bloqueios frequentes; comparar configurações com as mesmas seeds |
| 2. Binomial com p=0,038 | Valor correto; aumentar a amostra para melhorar o resultado é uma má justificação | Preservar e explicar o resultado; investigação adicional com protocolo explícito, sem procurar um p favorável |
| 3. Documentação desatualizada | Confirmado | Atualizar documentos de estado atual; preservar relatórios históricos com identificação clara |
| 4. Parâmetros diferentes das “instruções do Projeto” | A coluna do código está correta; a origem da outra coluna não está demonstrada nos ficheiros consultados | Usar a especificação atual e identificar qualquer fonte externa contraditória antes de mudar valores |
| 5. Truncagem com pouco efeito | Confirmado | Preparar explicação; não mudar a distribuição por razões visuais |
| 6. Arredondamento da inspeção ao tick | Confirmado no essencial | Manter a distinção entre duração bruta e duração operacional |
| 7. Peso ausente na simulação | Confirmado; lacuna funcional relativamente ao limiar visual especificado | Mostrar peso/identificação de mala pesada, mantendo a triagem independente |
| 8. Notebook sem demonstração dos geradores a partir de U | Confirmado; relevância académica real | Acrescentar uma secção didática, preservando a validação das exportações reais |
| 9. Arrumação, README e AGENTS | Parcialmente correto | Falta README; **existe AGENTS.md na raiz como symlink para docs/AGENTS.md** |
| 10. Detalhes visuais | Confirmado nos gráficos inspecionados e na formatação do código; acessibilidade é melhoria válida | Corrigir limites, títulos e eixos; rever legibilidade e identificação redundante por texto/símbolos |

### 3.1 Cenários: o problema é a experiência incompleta, não um motor errado

Com intervalo médio de chegada de 5 s e inspeção média bruta de 8 s, a razão nominal serviço/intervalo é 1,6. Isso indica sobrecarga no modelo com chegadas indefinidas. Nesta aplicação há N malas e posterior escoamento; o cenário termina normalmente e serve para mostrar congestionamento. Não é correto prometer que a fila cresce monotonamente em todas as execuções: uma inspeção aleatória pode esvaziá-la parcialmente e, após a última chegada, o sistema escoa.

A discretização faz a duração efetiva de inspeção ser ligeiramente superior à bruta. Portanto, ρ=1,6 é a razão nominal usada para interpretar o cenário, não uma medição exata da utilização do scanner. Não confundir ρ com ScannerUtilization, que é uma fração entre 0 e 1.

Os resultados apresentados pelo colega correspondem aos CSV existentes: aproximadamente 93,28 s de espera no cenário base, 96,99 s com chegadas exponenciais e 94,55 s sem bloqueios. Mas os conjuntos usam seeds diferentes: base 100000–101999, exponenciais 200000–200299, sem bloqueios 300000–300299. Uma diferença pequena pode ser encoberta pela variabilidade da inspeção.

Para medir um efeito, interessa a distribuição da diferença entre condições. Com amostras independentes, o erro-padrão da diferença é `sqrt(EP_A² + EP_B²)`, não simplesmente “dois EP” de uma linha. Com seeds emparelhadas, calcula-se diretamente o erro-padrão das diferenças por seed.

Executei 300 pares com seeds 400000–400299 em cada comparação. Todas usam o motor e os geradores C# existentes, N=60 e os restantes valores de base, salvo as mudanças explícitas da tabela.

| Comparação com/sem bloqueios | Espera média com / sem (s) | Efeito no tempo total médio por mala (s) | IC aproximado de 95% do efeito (s) |
|---|---:|---:|---:|
| Base: chegada constante 5 s, inspeção 8 s | 91,228 / 90,625 | +1,506 | [1,177; 1,835] |
| Baixa procura: chegada constante 10 s, inspeção 8 s | 11,501 / 10,950 | +1,446 | [1,281; 1,611] |
| Baixa procura, bloqueios frequentes: taxa 1/20 s⁻¹ | 14,434 / 10,950 | +9,827 | [9,385; 10,268] |
| Inspeção 4 s, chegada constante 5 s | 6,595 / 5,811 | +1,687 | [1,503; 1,871] |
| Inspeção 4 s, chegada exponencial média 5 s | 11,945 / 11,240 | +1,626 | [1,416; 1,837] |

IC calculado como média das diferenças ±1,96×EP das diferenças entre 300 seeds. São intervalos individuais exploratórios, sem ajuste de multiplicidade, para o modelo didático e este conjunto de seeds. Não são estimativas de um aeroporto real.

Na base, o efeito dos bloqueios na espera foi +0,603 s, com IC aproximado [0,291; 0,915]. O transporte observado aumentou cerca de 0,633 s. Há, portanto, uma resposta fundamentada à pergunta “os bloqueios não têm efeito?”: têm efeito, mas grande parte da demora é causada pelo scanner, e os bloqueios modelados afetam o tapete, sem interromper a inspeção em curso.

**Recomendação:** manter o perfil original e acrescentar perfis de baixa procura, procura elevada e bloqueios frequentes. Um intervalo de chegada de 10 s já permite razão nominal 0,8 mantendo a inspeção de 8 s e todos os parâmetros das cinco distribuições principais. A proposta de inspeção média de 4 s também é válida como cenário de sensibilidade; não é a única solução nem garante, por si, diferenças grandes entre com/sem bloqueios.

Os perfis de produção pedidos em PROJECT_SPEC §2/§13 não estão implementados como predefinições na interface. `SandboxScenarios` contém snapshots fictícios para testar visuais: esses snapshots não substituem experiências operacionais de baixa/alta procura. Usar campos manuais permite uma demonstração, mas não cumpre literalmente a seleção de perfis prevista no §2.

Não é necessário apagar os dados antigos para acrescentar cenários. `GenerateBatch` aceita `-bagflowOut` para uma pasta nova. Melhor ainda, pode-se preparar geração adicional por pasta/cenário. Apagar `validation/data/unity` é uma forma destrutiva e desnecessária de contornar a recusa de sobrescrita; devem preservar-se os dados originais.

### 3.2 Binomial: interpretar o p-valor sem escolher os resultados

Recalculei o teste a partir de runs.csv, usando a FMP Binomial(60;0,08), o mesmo agrupamento de caudas e uma avaliação independente da sobrevivência χ² com 12 graus de liberdade:

- χ² = 21,9519548264;
- graus de liberdade = 12;
- p = 0,0380618267;
- menor frequência esperada após agrupamento ≈5,088;
- média observada = 4,7455, teórica = 4,8;
- variância amostral = 4,6230413, teórica = 4,416.

Num teste isolado com α=0,05, o resultado rejeita a hipótese nula ao nível escolhido. Isso não prova que o gerador esteja errado; também não deve ser escondido dizendo apenas que a média e a variância estão próximas. Um teste de ajustamento examina informação que não se resume aos dois primeiros momentos.

Com cinco testes independentes e hipóteses nulas verdadeiras, a probabilidade de pelo menos uma rejeição a 5% seria `1−0,95^5 ≈22,6%`. Esta é uma ilustração condicional, não uma probabilidade de o nosso resultado ser um falso positivo. Se a família de cinco testes tivesse sido definida previamente e se adotasse Bonferroni, o limiar individual seria 0,01; o p=0,038 não o ultrapassaria. Não convém escolher a correção só depois de ver qual resultado incomoda.

É legítimo recolher mais dados para um estudo mais preciso, com tamanho amostral e critérios definidos. Não é legítimo repetir ou aumentar a amostra até o slide mostrar p>0,05, descartando o resultado anterior. Aumentar a amostra também pode tornar um desvio real mais evidente; não garante um p-valor maior.

Ação suficiente para esta fase: preservar o resultado, explicar a multiplicidade e as limitações, e relacioná-lo com a revisão do algoritmo, os momentos e os testes C# independentes. Referências: [declaração da ASA sobre p-valores](https://www.amstat.org/asa/files/pdfs/P-ValueStatement.pdf) e [NIST sobre comparações múltiplas](https://www.itl.nist.gov/div898/handbook/prc/section4/prc47.htm).

### 3.3 Documentação: estado atual e histórico devem ser distinguíveis

Confirmadas as contradições em START_HERE, DEFINITION_OF_DONE, BAGFLOW_GUIDE e INTEGRATION_CHECKLIST. Descrevem um pacote a instalar e trabalho por realizar, embora a árvore já contenha motor, UI, exportador e integração final.

Não se devem marcar todas as checklists indiscriminadamente. Algumas incluem permissões de colegas, validações noutras máquinas e condições de processo que a presença de código não demonstra. Cada item deve ficar como verificado, pendente ou não aplicável, com evidência adequada.

M4_UI_INTEGRATION, M5_VALIDATION_EXPORT e REAL_INTEGRATION têm uma nota inicial que remete para a integração final. As partes históricas continuam a conter frases sobre componentes então pendentes; é aceitável preservá-las como relato de uma entrega anterior, desde que o leitor perceba que não descrevem o estado atual. M1_M2_IMPLEMENTATION e M1_M2_TEST_RESULTS precisam de tratamento semelhante. Não se devem reescrever resultados antigos como se tivessem sido executados agora.

SampleScene e Welcome existem, mas a única cena ativa na configuração de build é MainSimulation. Não são um erro funcional nem fazem correr o exemplo por engano. A remoção é arrumação de prioridade baixa, após verificar referências e respeitar a regra de não alterar Packages/ProjectSettings sem decisão explícita. Não é necessário remover packages para resolver a ausência de peso ou melhorar a análise matemática.

### 3.4 Parâmetros: a especificação atual coincide com o código

| Variável | Código e documentação técnica atuais | Resultado da comparação |
|---|---|---|
| Peso | Base μ=18 kg, σ=4 kg; condicionada a [5;32] kg; Box–Muller e rejeição | Coincidem SimulationConfig, PROJECT_SPEC, MATH_MODELS, DATA_SOURCES e exportações |
| Inspeção | Exponencial com média 8 s, taxa 1/8 s⁻¹ | Coincidem |
| Transporte | Triangular mínimo 6, moda 9, máximo 13, em segundos | Coincidem |
| Sinalizadas | Soma de 60 Bernoulli com p=0,08 no perfil base | Coincidem |
| Bloqueios | Processo por intervalos Exp(1/120 s⁻¹); validação em janelas fixas | Coincidem |

O plano PDF de 08/10 é explicitamente preliminar e deixa os parâmetros por definir. Não sustenta os números 19/3,5 kg, inspeção de 5 s, triangular em minutos, N=30 e 1,8 avarias/turno apresentados pelo colega como “instruções do Projeto”. Esses valores podem existir num contexto externo do Claude; não são demonstrados por esse anexo nem pela documentação local examinada.

Consequência: alinhar slides e guião com o código atual é correto; alterar o motor para voltar àqueles valores não tem fundamento na evidência disponível. A documentação local relata aprovação do tema/modelos pelo docente, mas não prova que cada valor didático tenha sido aprovado como calibração operacional.

Na defesa, explicitar a parametrização: `N(18;16)` se o segundo argumento indicar variância, ou “μ=18 e σ=4” para evitar ambiguidade. Não apresentar σ=4 como variância 4.

### 3.5 Truncagem e passo temporal

Para o peso atual, α=−3,25, β=3,5 e a massa removida é aproximadamente 0,080965%. A média condicionada é 18,004629 kg e a variância 15,845473 kg². O valor arredondado de 18,005 kg referido pelo colega está correto. A explicação deve dizer que os limites são hipóteses do cenário, evitando afirmar que todas as bagagens reais pesam entre 5 e 32 kg.

A inspeção é sorteada uma única vez e preservada em `InspectionSeconds`/`inspection_s`. O scanner termina em fronteiras de tick; a duração operacional corresponde ao arredondamento para o passo seguinte, com pequeno erro de representação de double. A diferença para a amostra bruta é da ordem de até um tick. O notebook valida corretamente a amostra bruta.

O tick é uma aproximação operacional documentada, não uma alteração indevida da lei da amostra exportada. Não substituir amostras por valores arredondados para fazer coincidir tempos visuais.

### 3.6 Peso: lacuna real, com uma condição importante na correção

`BaggageSpriteView` mostra ID, cor do estado e progresso. `BaggageWorldView` não utiliza WeightKg para desenhar as malas reais. `DashboardView` não apresenta peso. O formulário lê HeavyWeightThresholdKg, e o domínio valida-o, mas esse campo não produz o efeito visual prometido.

A VA de peso existe: é amostrada, conservada em BagRecord, exportada e validada. A lacuna é a demonstração visual e o campo de limiar sem efeito. Deve poder observar-se o peso de uma mala e distinguir aquelas acima do limiar.

Correção recomendada: peso visível em etiqueta ou detalhe selecionável, marcador adicional para mala pesada e, opcionalmente, peso médio. O limiar deve usar a configuração **aceite da execução**, não ficar fixo em 23 se o formulário permitir alterá-lo. Se houver média, indicar se cobre malas já criadas ou todos os N registos pré-gerados: o motor já sorteia atributos das Scheduled na inicialização.

Peso elevado não deve tornar a mala automaticamente sinalizada nem alterar p ou o tempo de inspeção. Isso mudaria o modelo e invalidaria a justificação da Binomial homogénea atual. Uma cor nova para peso também não deve apagar a informação de estado; preferir texto, contorno ou símbolo adicional.

### 3.7 Notebook: acrescentar explicação sem perder a evidência principal

O notebook atual é forte na validação de dados do motor real, mas não contém uma secção didática que apresente e execute os geradores Python a partir de U. As implementações de referência estão em reference_samplers.py e não são importadas pelo notebook. O PickEm fornecido pelo professor mostra explicitamente FMP/FDP, CDF e funções geradoras; isso torna a sugestão de acrescentar essa ponte pedagógica relevante.

Não se deve substituir a validação C# por amostras Python, nem exigir artificialmente a mesma técnica de inversão de uma única U para tudo. A implementação acordada usa inversão na triangular/exponencial, Box–Muller com rejeição na normal truncada, soma de Bernoulli na Binomial e contagens de um processo exponencial na Poisson. Todos partem de uniformes, por mecanismos diferentes.

Os dois tipos de dados devem ter títulos explícitos: “demonstração de referência em Python” e “validação das exportações do Unity”. A frase atual “exclusivamente dados exportados pelo Unity” precisará de ajuste se for introduzida a secção adicional.

Quanto a pontos versus barras: o notebook PickEm usa pontos em gráficos discretos, mas não foi encontrada nos ficheiros consultados uma regra universal do docente que proíba histogramas com barras. Barras discretas e histogramas de densidade não estão matematicamente errados. Se existir feedback específico sobre pontos, deve ser identificado como tal. Para contínuas, comparar alturas com FDP exige normalização em densidade: frequência relativa por bin deve ser dividida pela largura do bin. Trocar barras por pontos não resolve uma normalização errada.

### 3.8 AGENTS, README e caminhos

Falta README.md na raiz. Um guia curto de abertura, cena principal, execução, testes e exportação ajudaria um avaliador que chega ao repositório sem contexto.

Porém, **AGENTS.md existe na raiz e está rastreado como ligação simbólica para docs/AGENTS.md**. A afirmação contrária da revisão é falsa para esta versão. Não se deve criar uma segunda cópia divergente. A portabilidade do symlink merece um ensaio num clone Windows, sem a tratar como falha já demonstrada.

CompanyName é DefaultCompany, productName é BAGFLOW. Não é um erro de exportação. No macOS, o caminho por defeito inclui `~/Library/Application Support/DefaultCompany/BAGFLOW/BAGFLOW/exports`: o primeiro BAGFLOW é o produto, o segundo é acrescentado pelo adaptador. O caminho mostrado na UI é a referência prática. Não mudar o companyName antes da demonstração sem considerar que isso altera o diretório procurado.

### 3.9 Gráficos e acessibilidade

Confirmados visualmente nos PNG guardados:

- `va2_tempos_distintos`: o eixo x termina em 600 s, mas a espera média dos dados N=500 é aproximadamente 795 s e existem tempos próximos de 2 000 s. O problema não é só as curvas ficarem baixas no mesmo eixo y: parte substancial das distribuições fica fora da área mostrada. Usar painéis separados ou escalas explicitadas que cubram os dados.
- `va5_poisson_processo`: o título do segundo painel é cortado à direita. Encurtar/quebrar o título ou rever a disposição.
- `va4_binomial`: os marcadores do eixo k incluem 2,5 e 7,5. Os dados continuam discretos, mas o eixo deve usar inteiros.

O código do dashboard usa InvariantCulture, confirmando o ponto decimal. É uma questão de localização da interface, de prioridade baixa. No CSV/JSON, manter o ponto decimal e as convenções do contrato.

As saídas já são diferenciadas por posição e títulos, além das cores verde/vermelho. Portanto, não é literalmente verdade que a interface inteira dependa só da cor; a crítica aplica-se sobretudo à identificação individual da mala. Acrescentar símbolo/etiqueta é mais robusto do que trocar apenas a paleta, especialmente se também se introduzir um marcador de peso.

## 4. O que está coerente no núcleo

| Área | Constatação |
|---|---|
| Geradores | Transformações corretas para os modelos acordados; uniformes abertas; erros explícitos para parâmetros inviáveis; amostras brutas preservadas |
| Streams e seed | Seis streams por domínio, derivação estável, reconstrução no reset; sem dependência do FPS para decidir sorteios |
| Binomial | Uma Bernoulli por inspeção concluída; total obtido por soma; sem segundo sorteio redundante |
| Poisson | Ocorrências por intervalos exponenciais; sobreposições contam e prolongam a paragem; scanner continua a trabalhar |
| Validação Poisson | Janelas fixas [0;120) e [120;240); as execuções consideradas cobrem todo o horizonte, evitando exposição variável |
| Estados/FIFO | Um scanner, fila ordenada, progresso e métricas calculados no motor; terminais sem duplicação de conclusão |
| Integração temporal | Session gere acumulação e velocidade; motor gere passos fixos; pause/reset não redefinem a distribuição |
| Exportação | UTF-8, valores brutos em round-trip, valores ausentes vazios, escape de texto, proteção de sobrescrita e recuperação de exceções de publicação |
| Cena principal | UI, composição e exportador referenciados na serialização; MainSimulation é a cena ativa de build |
| Separação de responsabilidades | Motor e probabilidade sem UnityEngine; apresentação não decide triagem; dados de sandbox explicitamente artificiais |

Estes resultados sustentam manter a arquitetura e as cinco distribuições. Não sustentam prometer ausência absoluta de bugs, portabilidade Windows já validada, desempenho em qualquer configuração ou calibração empírica real.

## 5. Ordem de fecho recomendada

| Prioridade | Trabalho concreto | Critério de conclusão |
|---|---|---|
| Alta | Mostrar o peso e dar efeito ao limiar visual | Peso observável; marcador muda com o limiar aceite; triagem mantém Bernoulli independente |
| Alta | Completar demonstração de cenários | Base preservada, baixa procura e bloqueios frequentes reproduzíveis; comparações por seed |
| Alta | Atualizar documentação de entrada | Nenhum guia atual diz que o motor não existe; histórico claramente identificado; checklist honesta |
| Alta | Explicar os cinco geradores no notebook/guião | Fórmulas, algoritmo e ficheiro C# identificáveis; referências Python separadas dos dados Unity |
| Média | Corrigir gráficos | Escalas mostram os dados relevantes; títulos legíveis; eixos discretos inteiros |
| Média | Preparar interpretação estatística | p=0,038 preservado e explicado; comparação de cenários usa diferenças e incerteza |
| Média | Repetir suite Unity e ensaio completo | Run All no Editor; iniciar/pausar/retomar/reset/velocidades/exportar; N=1/60/500 e ambos os modos |
| Baixa | README, arrumação do template e localização | Clone compreensível; remoções só depois de verificar referências; ponto decimal preservado em ficheiros |

Não alterar os parâmetros atuais para esconder congestionamento ou obter gráficos mais bonitos. Não apagar os dados existentes para gerar novos cenários. Não marcar itens de Windows ou apresentação visual como verificados por terem passado testes sem gráficos.

## 6. Evidências guardadas e reprodução

- `auditoria-2026-12-15/testes_csharp.xml`: resultado NUnit dos 76 testes de domínio/exportação executados nesta auditoria.
- `auditoria-2026-12-15/cenarios_emparelhados.csv`: 2 700 execuções, com seed, alterações de configuração e métricas por cenário.
- `auditoria-2026-12-15/AuditExperiments.cs`: ensaio independente que chama o motor/exportador/session reais; não faz parte da aplicação Unity.
- `auditoria-2026-12-15/RunDomainTests.cs`: runner NUnit usado fora do Editor; o caminho de resultado é o diretório temporário da auditoria.

Os scripts de evidência ficam em docs, fora de Assets. Não alteram os assemblies Unity. Os caminhos `/tmp/bagflow-audit-20261215` refletem esta execução e devem ser ajustados para uma repetição noutro computador.

Para repetir os testes Python de referência, a partir da raiz BAGFLOW:

```sh
PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s validation -p 'test_reference.py' -v
```

Para a suite Python completa, instalar primeiro as dependências de `validation/requirements-optional.txt` num ambiente isolado e executar `test_*.py`. A indisponibilidade de scipy neste ambiente não é evidência de falha matemática do projeto.

Para a validação oficial de Unity, usar o Editor 6000.6.7f1, abrir MainSimulation e executar Test Runner → EditMode → Run All, seguido da demonstração manual. O comando batch está em FINAL_SCENE_INTEGRATION; nesta auditoria foi tentado numa cópia isolada e bloqueado pelo ambiente antes de produzir um resultado de testes.

**Decisão de auditoria:** manter o núcleo e corrigir as lacunas de apresentação, experimentação e documentação. A checklist do colega serve de ponto de partida, com as correções de interpretação e de factos indicadas neste relatório. O projeto não está integralmente fechado enquanto essas lacunas e o ensaio final no Editor não estiverem resolvidos.
