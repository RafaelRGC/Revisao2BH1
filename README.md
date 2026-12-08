# API de Catálogo de Jogos — Uniara

Projeto adaptado do projeto-base fornecido, conforme a atividade de revisão.

## Tecnologias
- .NET 8 / C#
- SQLite
- Dapper
- Swagger
- DDD e Repository Pattern

## Como executar
1. Abra `Uniaraxa.slnx` no Visual Studio 2022 atualizado ou abra a pasta no terminal.
2. Defina `Uniaraxa.API` como projeto de inicialização.
3. Restaure os pacotes NuGet e execute (F5).
4. A tabela `Jogo` e o índice de título único são criados automaticamente na inicialização.
5. Em ambiente Development, acesse `/swagger` no endereço exibido pelo Visual Studio.

Também é possível executar pelo terminal:
```bash
dotnet restore
dotnet run --project Uniaraxa.API
```

## Endpoints
| Verbo | Rota | Função |
|---|---|---|
| GET | `/api/jogos` | Listar todos |
| GET | `/api/jogos/{id}` | Buscar por ID |
| POST | `/api/jogos` | Cadastrar |
| PUT | `/api/jogos/{id}` | Atualizar |
| DELETE | `/api/jogos/{id}` | Excluir |
| GET | `/api/jogos/genero/{genero}` | Filtrar por gênero |
| GET | `/api/jogos/ativos` | Listar ativos |
| GET | `/api/jogos/preco?minimo=0&maximo=100` | Filtrar por faixa de preço |

## Exemplo de JSON para POST/PUT
```json
{
  "titulo": "Minecraft",
  "genero": "Aventura",
  "anoLancamento": 2011,
  "desenvolvedora": "Mojang",
  "preco": 99.90,
  "ativo": true
}
```

## Regra de negócio
A camada Service valida os campos e impede títulos duplicados. Na atualização, a consulta de duplicidade ignora o próprio ID do jogo. O banco também possui índice único sem diferenciar maiúsculas/minúsculas.
