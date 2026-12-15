# START HERE — BAGFLOW

O repositório contém o simulador integrado: geradores, motor, UI, exportador e notebook. A descrição antiga de bootstrap já não representa o estado atual. Abrir com Unity **6000.6.7f1**, cena `Assets/Scenes/MainSimulation.unity`; seguir o [README](../README.md) e o [roteiro de demonstração](FINAL_SCENE_INTEGRATION.md).

## Fontes de verdade

1. `AGENTS.md` da raiz (symlink para `docs/AGENTS.md`): instruções únicas.
2. [PROJECT_SPEC](PROJECT_SPEC.md), [CONTRACTS](CONTRACTS.md) e `Assets/Scripts/Contracts/SimulationContracts.cs`: âmbito, modelos de dados e contratos.
3. [MATH_MODELS](MATH_MODELS.md), [DATA_SOURCES](DATA_SOURCES.md), [VALIDATION_PLAN](VALIDATION_PLAN.md): matemática, parâmetros didáticos e critérios.
4. [VISUAL_POLISH](VISUAL_POLISH.md), [FINAL_SCENE_INTEGRATION](FINAL_SCENE_INTEGRATION.md), [M5_VALIDATION_EXPORT](M5_VALIDATION_EXPORT.md): apresentação, utilização e dados.
5. [DEFINITION_OF_DONE](DEFINITION_OF_DONE.md), [INTEGRATION_CHECKLIST](INTEGRATION_CHECKLIST.md): critérios e verificações.

Os relatórios de entrega M1–M5 e os resultados de outubro são históricos. A [auditoria de dezembro](AUDITORIA_2026-12-15.md) identifica a versão efetivamente ensaiada. Nenhum resultado antigo substitui a reexecução após alterações. A passagem final aprovou 150 testes EditMode e 11 PlayMode; 27 testes Python e 21 células do notebook passaram. A inspeção gráfica nas duas resoluções e os limites de aceitação constam do relatório de implementação. Windows não foi verificado.

O coordenador mantém os contratos e a cena principal. Não alterar parâmetros aprovados, apagar dados ou substituir a arquitetura para melhorar gráficos. Os perfis adicionais são experiências explicitamente separadas. A aplicação usa Canvas/uGUI, sem novas dependências gráficas.
