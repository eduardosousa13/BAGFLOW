# DEFINITION_OF_DONE — critérios de aceitação e integração

## Estado atual
O repositório contém o simulador integrado. Os critérios abaixo continuam como portas de aceitação; caixas abertas não significam ausência de implementação. Evidência histórica deve manter data e versão. A passagem final aprovou 150 testes EditMode e 11 PlayMode, 27 testes Python e 21 células do notebook. A apresentação foi revista nas duas resoluções; Windows/projetor continuam não verificados. Os critérios de processo/equipa abaixo mantêm estado próprio. A versão validada foi integrada e publicada em `main` em 16/12. Ver [checklist atual](INTEGRATION_CHECKLIST.md).

## Portas para desenvolvimento em paralelo
- [x] `main` limpa e commit de referência publicado (integração final de 16/12).
- [ ] Unity Editor 6000.6.7f1 em todos os utilizadores que abram o projeto; Universal 2D, cena `MainSimulation.unity` existente.
- [x] `SimulationContracts.cs` efetivamente compilado no Editor após importação; passagem de 16/12 com 161 testes aprovados, zero falhas.
- [ ] M1 comunica os nomes de branch e dono de cada pasta; M4 leu `UNITY_HANDOFF.md`.
- [ ] Colaboradores têm permissões; documentação disponibilizada a todos, incluindo o docente e bibliografia relevantes nas suas ferramentas.

## Para qualquer PR
- [ ] Não alterou contratos partilhados, `main`, `MainSimulation.unity` nem ProjectSettings sem aprovação.
- [ ] Compila no Unity (ou reporta que não o pôde executar; não fingir que testou).
- [ ] Inclui entradas/saídas e limitações, nomes de ficheiros, testes executados e exemplos.
- [ ] Não produz cálculos de aleatoriedade fora do gerador/motor.
- [ ] Não tem caches `.pyc`, `Library/`, ficheiros pessoais ou segredos.

## M2 Probabilidade
- [x] Implementar `IDistributionSampler` e `IRandomStreamProvider` e regra de seed estável; testes de limites, falhas, reprodução e momentos.
- [x] Integrar transformações corretas; tratar `U=0`, taxas inválidas e caudas da normal truncada sem clamp.
- [x] Poisson é processo de ocorrências por incrementos exponenciais, não uma segunda contagem aleatória redundante.

## M3 Motor
- [x] `ISimulationEngine` com dois modos de chegada, N finito, tapete com bloqueios, scanner único, FIFO, triagem e término.
- [x] Expor `TransportProgress01`, `ScanProgress01` e `QueuePosition` em cópias do snapshot; valores válidos e monotónicos no estado correspondente.
- [x] Não processar duas malas no scanner; não sinalizar mais do que N; contador de eventos é único.
- [x] Seeds de teste reproduzem eventos; adicionar limites de segurança para configuração inválida/estagnação.

## M4 UI
- [x] Implementar as interfaces de `UNITY_HANDOFF.md`; produzir prefabs que M1 possa arrastar para `MainSimulation.unity`.
- [ ] Não editar cena principal; demonstrar estados com snapshots fictícios na cena `VisualSandbox.unity`.
- [x] Visível: entrada, tapete, FIFO, scanner, aprovado/sinalizado; painel de métricas; pausa, reset, velocidade e exportar.

## M5 Validação
- [x] Exportar `bags.csv`, `events.csv`, `config.json` com cabeçalhos e tipos especificados.
- [x] O notebook lê CSV do Unity (não dados fictícios), compara amostras brutas com FDP/FMP e FDPC; Binomial por lotes; Poisson por janelas fixas.
- [x] Registar fontes reais apenas quando sustentam exatamente a métrica; classificar os restantes parâmetros como didáticos.

## M1 Integração e fecho
- [x] `main` compila; cena corre N malas e mostra 2 saídas; 1/5/10/20x e seed constante não alteram a lógica. Código integrado idêntico ao validado no Editor em 16/12.
- [x] Exports coerentes com contagens do dashboard e sem eventos duplicados.
- [x] Há evidência dos cinco modelos, histogramas, limitações e mini-relatório/roteiro.
- [x] Testar reinício, pausa, bloqueios em série, chegada constante e exponencial, erro de configuração e conclusão.

As marcações funcionais M4/M1 acima remetem à [passagem de 15/12](IMPLEMENTACAO_2026-12-15.md), na branch ensaiada. A passagem de 16/12 confirmou novamente os 161 testes; a integração em `main` preservou o mesmo código de produção. Isto não certifica o ambiente dos colegas. As caixas de processo sem evidência permanecem abertas; a separação de responsabilidades M4/M1 é uma regra de trabalho, não um teste funcional por concluir. Estado da revisão posterior: [correções finais](CORRECOES_FINAIS_2026-12-16.md).

## Fecho das correções atuais

- [x] Validar apresentação industrial, seleção/peso/marcador H, média de pesos criados, perfis, pausa e configuração aceite no Editor.
- [x] Executar notebook com dependências opcionais e gerar novas figuras; distinguir referências Python de CSV Unity.
- [x] Preservar p=0,038 e explicar multiplicidade sem escolher N/seeds pelo resultado.
- [x] Gerar nove cenários adicionais em pasta nova, com 300 seeds comuns e origem C#/Mono registada.
- [x] Executar IC95% Student no notebook; resumo CSV atual usa aproximação normal identificada.
- [x] Registar o ensaio gráfico atual e as limitações restantes de Windows/projetor sem reutilizar aprovações históricas.
