# 3. Editar rascunho

## Conceito

Só o estado `Rascunho` aceita correção. Isso é método no agregado, não `if` no controller.

## Onde olhar

- `Despesa.Enviar` e `GarantirRascunho` em `Despesa.cs`
- `DespesasController` — o padrão de command já usado em aprovar e pagar
- `NovaDespesa.razor` — a tela que você vai espelhar numa rota de edição

## Tarefa

Crie `EditarDespesaCommand` e o método `Despesa.Editar`. Dá para mudar descrição, valor, data e categoria enquanto for rascunho. Despesa enviada responde 400. A API expõe `PUT /api/despesas/{id}` e a tela abre o rascunho para corrigir.

## Critério de pronto

Teste de domínio: editar rascunho funciona; editar despesa enviada lança `RegraDespesaException`. O dono edita a sua. Despesa de outra pessoa responde 404.

## Na entrevista

“O status é uma máquina de estados. O controller não decide se pode editar. Ele só traduz HTTP em command.”
