# BAGFLOW — revisão final de 16/12/2026

Branch local revista: `feature/visual-polish`, base `c54227e`. Esta revisão responde ao documento «BAGFLOW — alterações finais» e distingue correções, evidência anterior e pendências externas.

## Correções aplicadas

- `validation/test_notebook_updates.py`: os dois carregamentos do notebook usam `encoding='utf-8'`, independentemente da codificação predefinida do sistema.
- `DEFINITION_OF_DONE.md`: critérios funcionais de UI e integração já demonstrados foram assinalados com referência explícita ao ensaio de 15/12. Publicação na `main`, condições dos colegas e critérios de processo não demonstrados continuam abertos.
- `M1_M2_IMPLEMENTATION.md`: a secção histórica sobre exportação agora remete explicitamente ao adaptador e às notificações já implementados, preservando o relato original de outubro.
- README e checklist remetem a esta revisão, sem reclassificar resultados antigos como uma execução nova.

## Verificação desta revisão

| Verificação | Resultado |
|---|---|
| Suite Python completa | 27 testes aprovados, zero falhas, erros ou ignorados; repetida com `LC_ALL=C`, `PYTHONUTF8=0` e codificação predefinida **US-ASCII** |
| Notebook | Estrutura validada por `nbformat`; 21 células de código executadas sequencialmente em Python, sem exceções; nenhum output de erro no notebook guardado |
| Dados e figuras | Dados e outputs históricos preservados; figuras desta repetição em pasta temporária |
| Unity | Nova tentativa bloqueada no arranque do Package Manager: `listen EPERM` ao criar o socket local; a abertura gráfica também não respondeu |
| Referência Unity anterior | XML de 15/12: 150 EditMode + 11 PlayMode aprovados; não são uma nova execução em 16/12 |

Evidências desta passagem: [testes Python](revisao-2026-12-16/testes_python.txt) e [execução das células](revisao-2026-12-16/notebook.txt). As células foram executadas sem servidor/kernel Jupyter; isto verifica os cálculos, não o arranque de um kernel neste ambiente. Código, cena, prefabs, parâmetros, packages e configurações Unity não foram alterados nesta revisão.

## Publicação GitHub

Consulta direta ao GitHub em 16/12 confirmou:

- [PR #8](https://github.com/eduardosousa13/BAGFLOW/pull/8) integrado em `feature/final-scene-integration`, commit `90e4725ce8b7d044775d3b07a9f376db66be26fa`.
- `main` ainda em `0f859388fa9257a3acf3541ce0f14b4638b86af9` (PR #7), anterior às alterações visuais/estatísticas de 15/12.

**Pendente:** publicar esta revisão e integrar a versão final em `main`. O acesso de rede do terminal falhou na resolução de `github.com`; o navegador está sem sessão GitHub iniciada e não permite publicar/efetuar merge. As referências remotas locais estão desatualizadas e não devem ser tomadas como o estado atual do servidor. Não substituir nem forçar a `main`: atualizar as referências, integrar por PR e confirmar que os commits finais estão presentes.

## Itens Unity da análise

| Item | Disposição |
|---|---|
| Peso médio | Já visível no painel de detalhes, calculado só para malas criadas. Repeti-lo no dashboard é opcional. |
| SampleScene e Welcome | Recursos de template não usados pela cena principal. Remoção opcional adiada: sem uma nova importação/validação Unity disponível, não alterar packages nem assets por arrumação. |
| `DefaultCompany` | Sem efeito no modelo. Mantido para preservar o destino atual das exportações. |
| Windows/projetor | Não verificados. A passagem macOS não certifica estes ambientes. |

O exportador usa `Path.Combine(Application.persistentDataPath, "BAGFLOW", "exports")`. Em Windows, com os nomes atuais, a pasta base é `%USERPROFILE%\AppData\LocalLow\DefaultCompany\BAGFLOW\BAGFLOW\exports`; em macOS é `~/Library/Application Support/DefaultCompany/BAGFLOW/BAGFLOW/exports`. A UI indica a subpasta efetivamente criada: usar esse caminho durante a demonstração.

## Apresentação — alterações a aplicar no ficheiro original

Não foi encontrado um PowerPoint na pasta do projeto nem entre os resultados da pesquisa por BAGFLOW nos ficheiros guardados. Os pontos seguintes provêm da análise recebida; os slides não foram editados nem inspecionados diretamente.

| Slide | Correção |
|---|---|
| 1 | Trocar «PROFESSORA» por «PROFESSOR» no cabeçalho de Pedro Sebastião; preencher o número de aluno de Guilherme Henrique a partir de informação confirmada. |
| 3 | Alinhar a referência com `DATA_SOURCES.md`: HSE citando o IATA Airport Handling Manual e Smiths Detection. Não atribuir ao Airport Development Reference Manual uma informação que não foi consultada nessa fonte. |
| 16 | Identificar o excerto como «simplificado» se não reproduzir `AddInterval(...)` e `DrawExponential(...)` do código real. |
| 18 | Dizer «Na execução com seed 42, aos 300 s, a fila tinha 22 malas». A aproximação didática `4,5 × 5 ≈ 22,5` não é uma previsão determinística do estado da fila. |
| 22–28 | Eliminar slides de template sem conteúdo do projeto, confirmando a numeração no ficheiro original. |

O valor da fila deve ser obtido dos eventos `ScanQueued`/`ScanStarted`, que registam instantes quantizados ao passo lógico. Não alterar dados ou seed para fazer coincidir a aproximação com um número inteiro.

### Resposta preparada para o teste Binomial

O p-valor histórico é **0,038**, mantido sem escolher seeds ou tamanhos de amostra para o tornar favorável. Num teste individual com α=0,05, rejeita-se a hipótese nula. A multiplicidade dos testes contextualiza essa rejeição, mas não prova que seja um falso positivo. A concordância de média e variância é evidência complementar; não demonstra toda a distribuição. Uma correção para comparações múltiplas deve fazer parte do protocolo, sem ser escolhida depois de observar o resultado inconveniente. Ver a discussão completa em [AUDITORIA_2026-12-15](AUDITORIA_2026-12-15.md).
