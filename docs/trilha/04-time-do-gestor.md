# 4. Gestor do próprio time

## Conceito

Papel (`Gestor`) não basta. Autorização de verdade olha o recurso: este gestor aprova despesa deste time.

## Onde olhar

- `AprovarDespesaHandler` — hoje qualquer gestor aprova qualquer despesa, desde que não seja a própria
- `src/ControleDespesas.Api/Program.cs` — policies `Gestor` e `Financeiro`
- `Usuario` em Infrastructure — o lugar natural para um `TimeId`

## Tarefa

Coloque colaborador e gestor num time. Na aprovação, o gestor só decide despesa de alguém do mesmo time. Despesa de outro time responde 403, não 404: a pessoa está autenticada e o recurso existe, mas a policy nega. Cubra com um teste de integração usando os usuários do seed. Crie um segundo gestor de outro time no seed.

## Critério de pronto

Bruno aprova a despesa da Ana se os dois estão no mesmo time. Um gestor de outro time recebe 403. O colaborador continua sem aprovar a própria despesa.

## Na entrevista

“Role diz o que a pessoa é. Policy diz o que ela pode fazer com este registro. Eu não escondo 403 dentro de 404 quando o usuário já tem acesso ao módulo.”
