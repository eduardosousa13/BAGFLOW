# Apresentação industrial e demonstração

A apresentação mantém Canvas/uGUI e a arquitetura existente. `IndustrialLayout.Apply`, chamado na ligação/inicialização de `BagflowUi`, aplica a nova apresentação à instância do prefab durante a execução; a construção pelo menu de prefabs aplica a mesma disposição. O motor continua a fornecer estados, progresso FIFO e resultados.

## Leitura da interface

Quatro métricas em destaque, zona central de fluxo e barra inferior de controlos organizam a demonstração. Malas com pega, rodas e nervuras distinguem-se de simples marcadores. Clicar numa mala mostra identificação, peso e tempos brutos disponíveis. A média de peso considera malas criadas e exclui as ainda `Scheduled`.

O marcador **H** identifica peso acima do limiar visual aceite (por defeito 23 kg). É redundante com a distinção visual; não altera Bernoulli, scanner nem destino. A configuração só entra em vigor quando aceite por **Iniciar**. O reset recupera a configuração aceite, e a pausa tem representação visual sincronizada. O controlador comunica aceitação e estado de reprodução às vistas.

## Perfis didáticos

| Perfil | Intervalo médio chegada | Serviço médio | Taxa bloqueio | Finalidade |
|---|---:|---:|---:|---|
| Didático | 5 s | 8 s | 1/120 s⁻¹ | parâmetros aprovados, ρ=1,6 |
| Baixa procura | 10 s | 8 s | 1/120 s⁻¹ | ρ=0,8, menor pressão na fila |
| Alta procura | 2,5 s | 8 s | 1/120 s⁻¹ | ρ=3,2, congestionamento |
| Bloqueios frequentes | 10 s | 8 s | 1/20 s⁻¹ | tornar paragens observáveis com menor pressão |

ρ compara serviço e intervalo de chegada; não promete ausência de filas nem caracteriza sozinho o impacto das paragens. Usar seed comum ao demonstrar; uma execução é ilustração. Para inferência usar o gerador de cenários emparelhados descrito em [M5](M5_VALIDATION_EXPORT.md), sem alterar os dados originais.

## Evidência e aceitação

Os dois prefabs guardados foram migrados no Editor, preservando as referências da cena. A factory e o carregamento de prefabs aplicam a mesma composição; a migração de paleta também corrige cores antigas e o relógio inicial.

A passagem final aprovou **150 testes EditMode + 11 PlayMode**, incluindo a UI com N=1/60/500 nos dois modos de chegada. Foram revistas seis capturas: peso/bloqueio, fila formada e parâmetros avançados a 1920×1080 e 1366×768. XML e imagens constam do [relatório de implementação](IMPLEMENTACAO_2026-12-15.md). Windows e projetor físico não estão certificados.

A implementação usa decoração procedural uGUI e os sprites simples já existentes, em vez de uma pasta adicional de PNG. Foram preservados os recursos do template. Não foram introduzidos UI Toolkit, novos packages gráficos ou um segundo motor.
