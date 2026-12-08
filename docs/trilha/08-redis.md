# 8. Redis nas categorias

## Conceito

Categoria muda pouco e é lida em todo formulário. Cache encurta essa leitura. A escrita da despesa não passa pelo cache.

## Onde olhar

- `CategoriaRepositorio.ListarAsync`
- `ListarCategoriasHandler`
- `NovaDespesa.razor` — chama `GET /api/categorias` ao abrir

## Tarefa

Suba Redis no `docker-compose.yml`. Guarde a lista de categorias por 10 minutos. Ao semear ou alterar categoria, apague a chave. Se o Redis estiver fora, a API lê do SQL Server e segue no ar.

## Critério de pronto

A segunda chamada de `GET /api/categorias`, no mesmo intervalo, não consulta a tabela `Categorias`. Isso aparece no log do EF ou num contador que você expuser no teste.

## Na entrevista

“Cache na leitura quente. Invalidação na escrita. Redis indisponível degrada para o banco, não derruba o lançamento.”
