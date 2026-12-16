# BAGFLOW

Simulador académico Unity 2D de triagem de bagagens: chegadas, transporte, FIFO, scanner único e duas saídas. As cinco variáveis aleatórias usam parâmetros didáticos, sem calibração aeroportuária.

## Abrir e executar

1. Abrir esta pasta no Unity Hub com **Unity 6000.6.7f1**, Universal 2D/URP.
2. Abrir `Assets/Scenes/MainSimulation.unity`, aguardar importação e verificar a Console.
3. Entrar em Play, escolher perfil e seed e carregar **Iniciar**. Ensaiar N=1, 60 e 500, pausa/retoma, reset e velocidades 1×/5×/10×/20×.
4. Ao concluir, exportar. A UI mostra a pasta efetiva com `bags.csv`, `events.csv` e `config.json`.

A UI usa Canvas/uGUI. O visual industrial é aplicado por código também ao prefab existente; não é necessário substituir a cena para experimentar a nova apresentação. Pesos, limiar visual e perfis: [VISUAL_POLISH.md](docs/VISUAL_POLISH.md).

## Matemática e validação

Triangular: transporte nominal; Exponencial: inspeção; Normal truncada: peso; Binomial: soma das decisões Bernoulli; Poisson: ocorrências em janelas fixas. [Modelos](docs/MATH_MODELS.md), [exportação e notebook](docs/M5_VALIDATION_EXPORT.md), [roteiro](docs/FINAL_SCENE_INTEGRATION.md).

Executar **BAGFLOW → Validation → Run complete EditMode and PlayMode verification**; ou Run All em cada um dos separadores EditMode e PlayMode do Test Runner. Referências Python sem dependências externas:

```sh
PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s validation -p 'test_reference.py' -v
```

Para repetir a suite Python/notebook, instalar `validation/requirements-optional.txt` num ambiente isolado. A passagem atual aprovou **150 testes EditMode + 11 PlayMode**, **27 testes Python** e **21 células do notebook** sem erros. Foram revistas capturas da UI e parâmetros avançados em 1920×1080 e 1366×768. Ver o [relatório de implementação](docs/IMPLEMENTACAO_2026-12-15.md). Windows/projetor físico não foram verificados; os dados históricos permanecem preservados.

O simulador pode continuar em segundo plano; usar o botão **Pausar** para o suspender.

Estado da revisão de 16/12, correções de portabilidade, publicação e apresentação: [correções finais](docs/CORRECOES_FINAIS_2026-12-16.md). A repetição de 16/12 no Editor voltou a aprovar os 150 testes EditMode e 11 PlayMode, sem falhas ou ignorados; os XML atuais estão em `docs/revisao-2026-12-16/`.
