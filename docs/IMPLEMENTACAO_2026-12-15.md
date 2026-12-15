# BAGFLOW — implementação da auditoria e do plano visual

Data: 15/12/2026. Branch: `feature/visual-polish`. Base: `323e90612fd6f8efc34026ea7f2454aec5315a7b`.

## Alterações implementadas

| Área | Resultado |
|---|---|
| Composição | Zona de operações, painel com quatro métricas principais, relógio no cabeçalho, conclusão N/N e barra de controlos inferior |
| Aparência | Piso discreto, equipamento com abertura/cortinas do scanner, malas com pega/rodas/nervuras, saídas com OK/! e paleta sem dependência exclusiva de verde/vermelho |
| Peso | Marcador H estritamente acima do limiar aceite; detalhe por seleção e média das malas já criadas, excluindo Scheduled |
| Seleção | Peso, estado, transporte nominal e duração bruta de inspeção; “Ainda não iniciada” enquanto não existir início do scanner; seleção limpa ao retirar/reutilizar uma vista |
| Execução | Configuração visual atualizada apenas após arranque aceite e reset; pausa congela movimento e mostra EM PAUSA; redimensionamento continua a atualizar posições durante pausa/conclusão |
| Perfis | Didático, Baixa procura, Alta procura e Bloqueios frequentes; preservam quantidade/seed e aplicam-se ao iniciar |
| Formatação | Interface pt-PT; CSV e JSON mantêm ponto decimal e o contrato original |
| Persistência | Mesma aplicação idempotente na factory e no prefab antigo em Awake; migração automática dos prefabs no próximo arranque interativo e menu Visual explícito |
| Notebook | Geradores de referência a partir de uniformes, confronto teórico por pontos, escalas separadas para os três tempos, eixos discretos inteiros e títulos reduzidos |
| Inferência | Resultado histórico p=0,038 preservado e explicado; comparação adicional emparelhada por seed com IC Student no código de análise |
| Dados adicionais | Nove cenários × 300 execuções, 162 000 malas, pasta nova e origem C#/Mono documentada |
| Documentação | README, guias de estado atual e checklist revistos; relatórios antigos identificados como históricos |

A arte utiliza a estrutura procedural de uGUI e os sprites simples já existentes. Não foram acrescentados packages, um sistema de física, 3D ou efeitos pesados. Os recursos de template não usados permanecem no projeto: a auditoria classificou a remoção como arrumação opcional, sem benefício funcional para esta alteração.

## Integridade do modelo

Nenhuma alteração em `Assets/Scripts/Contracts`, `Probability`, `Simulation` ou `SimulationSession.cs`. Os parâmetros por defeito continuam a ser os da especificação. As novas notificações do controlador entregam cópias da configuração aceite e o estado de reprodução à apresentação; não introduzem sorteios ou decisões operacionais.

O perfil de baixa procura usa intervalo de chegada de 10 s e inspeção média de 8 s. Alta procura usa 2,5 s e 8 s. Bloqueios frequentes usa chegada de 10 s e taxa 1/20 s⁻¹. Os restantes parâmetros regressam aos valores de base quando se escolhe um perfil.

## Estado atual de aceitação

**Validação local concluída em Unity 6000.6.7f1, macOS, 15/12/2026.** A passagem final tem **150/150 testes EditMode + 11/11 PlayMode**, sem falhas nem testes ignorados. Não se somam estes resultados aos anteriores: são 161 casos distintos. O ensaio PlayMode foi repetido depois de acrescentar capturas com fila e execução da UI com N=1/60/500 nos dois modos de chegada.

| Verificação | Evidência atual |
|---|---|
| EditMode | [150 testes aprovados](implementacao-2026-12-15/testes_unity_editor.xml) |
| PlayMode | [11 testes aprovados](implementacao-2026-12-15/testes_unity_play.xml), incluindo UI real, seleção, campos avançados e seis combinações N/modo de chegada |
| Python | [27 testes aprovados](implementacao-2026-12-15/testes_python.txt), incluindo comparação emparelhada |
| Notebook | 21 células de código executadas, zero outputs de erro; figuras regeneradas |
| Imagem | Cena com mala pesada e bloqueio, parâmetros avançados e fila formada, em 1920×1080 e 1366×768: seis PNG |
| Compilação | Zero erros; 13 avisos de APIs obsoletas/campos existentes: [registo](implementacao-2026-12-15/compilacao.txt) |
| Modelo/dados | Sem diferenças em Contracts, Probability, Simulation ou SimulationSession; CSV históricos preservados |

[Resumo em JSON](implementacao-2026-12-15/estado_verificacao.json). Os dois prefabs guardados foram migrados no Editor, preservando as referências da cena. Cores antigas e relógio inicial pt-PT foram uniformizados.

## Correções ao ensaio de integração

As passagens intermédias expuseram dependência do foco e medições de `Screen` a partir do contexto EditMode. Os testes de interface que necessitam do ciclo real do jogador passaram para `Assets/Tests/PlayMode`, com as mesmas asserções; as medições e capturas correm agora no contexto PlayMode. As verificações aguardam a composição efetiva e a resolução pedida com prazos limitados. Não se antecipou `Start` no código de produção nem se substituiu o motor por um fake.

`EditorVerificationRunner` executa separadamente as seis assemblies EditMode e a assembly PlayMode, guarda dois XML e recusa iniciar com erros de compilação. O menu **BAGFLOW → Validation → Run complete EditMode and PlayMode verification** repete ambas as fases; **Run PlayMode verification only** permite rever alterações apenas na apresentação.

`EditorSettings` usa recarregamento completo ao entrar em Play. `PlayerSettings.runInBackground` fica ativo: mudar de aplicação não suspende o simulador; a pausa continua a ser controlada pelo botão. Esta opção também evita dependência do foco durante os testes e não altera as distribuições, sementes ou CSV lógicos.

A passagem anterior de 160/160 e o XML com seis falhas intermédias foram conservados como histórico, não como resultados atuais. Houve um crash nativo no código UIElements do Editor; as cópias de recuperação ficaram em `.local-recovery/2026-12-15/`, fora de Assets e do Git.

## Imagens revistas

- [Fila e métricas, 1366×768](implementacao-2026-12-15/queue-1366x768.png) e [1920×1080](implementacao-2026-12-15/queue-1920x1080.png).
- [Peso elevado e tapete bloqueado, 1366×768](implementacao-2026-12-15/main-1366x768.png) e [1920×1080](implementacao-2026-12-15/main-1920x1080.png).
- [Parâmetros avançados, 1366×768](implementacao-2026-12-15/advanced-1366x768.png) e [1920×1080](implementacao-2026-12-15/advanced-1920x1080.png).

As imagens confirmam leitura dos indicadores principais, seleção, peso, contadores de fila, representação do bloqueio com scanner independente e acesso aos 15 campos avançados. Não equivalem a um teste num projetor físico nem a certificação formal de acessibilidade.

## Validação científica concluída

O p-valor Binomial continua **0,038**, sem trocar seeds/dados para obter um resultado favorável. A comparação emparelhada foi executada com IC t de Student: para base − sem bloqueios, o tempo total médio aumenta 1,5060 s por mala, IC95% [1,1753; 1,8366]. Os intervalos são individuais, sem correção de multiplicidade.

As escalas dos três tempos cobrem os dados completos; os títulos do processo Poisson foram revistos e os eixos discretos usam inteiros. A secção didática apresenta os cinco geradores Python, separada dos dados C# reais. [Execução do notebook](implementacao-2026-12-15/execucao_notebook.txt) e [versões Python](implementacao-2026-12-15/ambiente_python.json). O kernel emitiu um aviso de permissões ao procurar processos filhos durante o encerramento; todas as células terminaram e o notebook foi guardado.

## Limitações restantes

Windows e projetor físico não verificados. A validação aplica-se à branch `feature/visual-polish`, preparada para revisão no GitHub. Nenhuma afirmação de calibração aeroportuária real ou de ausência absoluta de bugs decorre destes ensaios.

## Dados e reprodução

`validation/data/unity/additional_paired/provenance.json` identifica a origem C#/Mono, a base de código e os hashes dos fontes. O executável usou o mesmo motor/exportador, fora do Editor; o campo app_version distingue-o das exportações históricas. Não se alteraram CSV originais.

`summary_differences.csv` inclui estimativas emparelhadas e intervalos por aproximação normal, com essa aproximação explícita nos nomes das colunas. O notebook executado usa `paired_difference` para calcular intervalos Student. O objetivo é medir o efeito das alterações, não obter um p-valor mais conveniente.

Para repetir a aceitação, abrir MainSimulation e usar o menu completo de verificação acima. As capturas e XML da passagem final encontram-se na pasta de evidências.

Para executar as novas células e regenerar as figuras, a partir da raiz do repositório, num ambiente com as dependências instaladas:

```sh
python -m pip install -r validation/requirements-optional.txt
python -m jupyter nbconvert --to notebook --execute --inplace validation/BAGFLOW_validation.ipynb
python -m unittest discover -s validation -p 'test_*.py' -v
```

O notebook atual contém a execução completa de dezembro. Os CSV históricos de outubro foram preservados. Para gerar outros batches, usar uma pasta nova com `-bagflowOut`.

A publicação para revisão usa `feature/visual-polish`; consultar o histórico Git para os commits. A integração na branch de base é uma etapa separada.
