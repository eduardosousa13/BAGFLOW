# BAGFLOW — guia do repositório integrado

O projeto contém motor M3, geradores M2, UI M4 e exportação/validação M5 integrados. O antigo guia de extração do pacote-base foi substituído por este ponto de entrada.

Abrir a raiz no Unity Hub, Editor **6000.6.7f1**, e a cena `Assets/Scenes/MainSimulation.unity`. Não criar um segundo projeto nem copiar ZIP históricos sobre os ficheiros atuais. [README](../README.md) descreve execução e testes; [START_HERE](START_HERE.md) identifica fontes de verdade; [VISUAL_POLISH](VISUAL_POLISH.md) explica a apresentação atual.

Os parâmetros são didáticos. O peso não determina a triagem; as sinalizações resultam de Bernoulli com p fixo. A fonte de verdade de estados e tempos é o motor. A UI apresenta snapshots e a validação distingue amostras brutas de métricas operacionais derivadas.

Resultados de testes de outubro permanecem nos relatórios históricos, com datas. A auditoria de dezembro e os resultados das verificações atuais têm alcance próprio; não se presume aprovação no Editor, Windows ou projetor sem execução. Os CSV históricos permanecem preservados.
