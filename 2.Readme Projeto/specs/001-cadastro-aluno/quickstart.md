# Quickstart de validação: Cadastro de Aluno

Este guia será usado após a implementação. Execute a partir da raiz do repositório `Uniaraxa`, não da pasta de documentação.

## Pré-requisitos

- .NET 10 SDK.
- SQL Server de desenvolvimento ou teste isolado; nunca use a connection string de produção para testes.
- Connection string fornecida por variável de ambiente ou secret store. Não grave credenciais em `appsettings*.json`.

## Preparar banco de teste

1. Revisar `database/migrations/001_student_field_limits.sql`.
2. Executar primeiro o diagnóstico de e-mails duplicados case-insensitive.
3. Resolver manualmente duplicidades existentes; não descartar registros automaticamente.
4. Aplicar a migration apenas no banco descartável/de desenvolvimento.
5. Configurar `ConnectionStrings__DefaultConnection` para a API e `STUDENT_TEST_SQL_CONNECTION` para os testes de integração.

## Compilar e testar

```powershell
dotnet build .\Uniaraxa.slnx
dotnet test .\Uniaraxa.Tests\Uniaraxa.Tests.csproj --filter "Category!=SqlServer"
dotnet test .\Uniaraxa.Tests\Uniaraxa.Tests.csproj --filter "Category=SqlServer"
```

O conjunto SQL deve falhar claramente se `STUDENT_TEST_SQL_CONNECTION` estiver ausente ou não apontar para o banco de teste configurado.

## Executar e validar a API

```powershell
dotnet run --project .\Uniaraxa.API\Uniaraxa.API.csproj
```

Em outro terminal PowerShell, enviar um aluno válido:

```powershell
$body = @{ name = "Ana Silva"; email = "ana.silva@example.com" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri "https://localhost:7043/api/student" -ContentType "application/json" -Body $body
```

Validar os resultados observáveis:

- Criação válida: HTTP 201 e identificador retornado.
- Consulta/listagem: HTTP 200; listagem aceita `?page=1&pageSize=50` e informa `totalCount`.
- Reenvio de e-mail mudando somente maiúsculas/minúsculas: HTTP 409.
- Nome acima do limite ou e-mail malformado: HTTP 400, sem alteração dos dados.
- Atualização integral por `PUT /api/student/{id}`: HTTP 200; e-mail usado por outro aluno: HTTP 409.
- Consulta/atualização/exclusão de ID ausente: HTTP 404.
- Exclusão existente: HTTP 204 sem corpo.
- Banco indisponível: HTTP 503; nenhuma gravação parcial.

