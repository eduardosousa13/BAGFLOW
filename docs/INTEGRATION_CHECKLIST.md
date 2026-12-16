# BAGFLOW — checklist de integração atual

Passagem local de 15/12/2026 em Unity 6000.6.7f1/macOS. Evidências: [relatório](IMPLEMENTACAO_2026-12-15.md).

Revisão posterior em 16/12: leitura UTF-8 corrigida; 27 testes Python aprovados também com codificação predefinida US-ASCII; 21 células do notebook executadas sem erros. A repetição no Unity aberto aprovou **150 EditMode + 11 PlayMode**, sem falhas ou ignorados, com novas capturas nas duas resoluções. Evidências atuais: [correções finais](CORRECOES_FINAIS_2026-12-16.md) e `revisao-2026-12-16/`. A listagem abaixo conserva a evidência de 15/12, agora complementada por esta nova passagem.

## Estrutura e contratos

- [x] Cena principal e contratos presentes; AGENTS.md raiz aponta para docs/AGENTS.md.
- [x] Geradores, motor, composição, vistas e exportação implementados; contratos e núcleo matemático preservados.
- [x] Projeto importado e fontes compilados sem erros; dois prefabs migrados com referências da cena preservadas.
- [x] 150 testes EditMode + 11 PlayMode aprovados, zero falhas/ignorados; dois XML guardados.

## Ensaio no Editor

- [x] UI com N=1/60/500 em chegada constante e exponencial: FIFO, scanner único, contagens finais e duas saídas.
- [x] Iniciar, pausar, retomar, reiniciar e repetir seed; velocidades 1×/5×/10×/20×; histórico lógico reproduzível.
- [x] Perfis implementados; parâmetros de baixa procura/bloqueios verificados e ambos capturados; configuração inválida não substitui a aceite.
- [x] Peso, média de pesos criados, H, seleção e limiar aceite sincronizado após iniciar/reset.
- [x] Cena principal, fila formada, bloqueio/peso e campos avançados revistos em 1920×1080 e 1366×768; campos dentro do ecrã e atingíveis pelo raycaster.
- [x] Exportações comparadas com contagens/registos; mensagens de erro/sucesso exercitadas pelos testes de exportação.
- [ ] Ensaio em Windows, incluindo clone e tratamento do symlink AGENTS.
- [ ] Leitura num projetor físico.

## Validação científica

- [x] Notebook separa referências Python de exportações C# reais e preserva p=0,038.
- [x] 27 testes Python e 21 células do notebook passaram; zero outputs de erro.
- [x] Nove cenários adicionais, 300 seeds comuns por cenário; origem C#/Mono documentada e histórico preservado.
- [x] IC95% Student emparelhado executado; resumo CSV separado conserva aproximação normal explicitamente identificada.
- [x] Figuras regeneradas; escalas completas, títulos legíveis e eixos discretos inteiros.

Os resultados locais não certificam Windows, projetor físico ou calibração aeroportuária. A versão validada, as correções finais e as novas evidências foram integradas e publicadas em `main` em 16/12; o histórico inclui o PR #8, anteriormente integrado em `feature/final-scene-integration`.
