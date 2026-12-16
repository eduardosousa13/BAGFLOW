# BAGFLOW — checklist de integração atual

Passagem local de 15/12/2026 em Unity 6000.6.7f1/macOS. Evidências: [relatório](IMPLEMENTACAO_2026-12-15.md).

Revisão posterior em 16/12: leitura UTF-8 dos testes do notebook corrigida e 27 testes Python novamente aprovados. A tentativa de repetir o Unity foi bloqueada no arranque do Package Manager (`listen EPERM`); os resultados Unity abaixo mantêm a data de 15/12. O PR #8 foi integrado em `feature/final-scene-integration`, mas a `main` consultada no GitHub ainda termina em `0f85938`. Ver [correções finais e pendências](CORRECOES_FINAIS_2026-12-16.md).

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

Os resultados locais não certificam Windows, projetor físico ou calibração aeroportuária. A publicação para revisão usa a branch `feature/visual-polish`; consultar os commits e o pedido de revisão no GitHub.
