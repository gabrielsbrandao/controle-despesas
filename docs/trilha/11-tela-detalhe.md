# 11. Tela de detalhe

## Conceito

A lista mostra o agora. O detalhe mostra como a despesa chegou ali. Histórico é dado, não reconstituição frágil a partir de um único status.

## Onde olhar

- `Despesa` — hoje só guarda o status atual, o motivo e quem decidiu
- `GET /api/despesas/{id}` em `DespesasController`
- `Despesas.razor` — a lista que deve abrir o detalhe

## Tarefa

Grave cada transição (rascunho criado, enviada, aprovada, recusada, paga) com autor, instante e comentário. Exponha isso no `GET` da despesa. Na tela `/despesas/{id}`, mostre os dados, o comprovante para baixar e a linha do tempo. Colaborador só abre a própria. Gestor e financeiro abrem qualquer uma, como `ObterDespesaConsulta` já faz com `VeTodas`.

## Critério de pronto

Enviar e aprovar geram duas linhas, nessa ordem. Recarregar a página não perde o histórico.

## Na entrevista

“Status atual responde o operacional. Histórico responde auditoria. Eu não calculo o passado só com o enum de agora.”
