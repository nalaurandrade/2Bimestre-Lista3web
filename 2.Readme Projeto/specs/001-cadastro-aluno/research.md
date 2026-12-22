# Pesquisa e decisões técnicas: Cadastro de Aluno

**Data**: 2026-11-26
**Escopo**: Decisões necessárias para planejar a implementação, sem alterar o código.

## Decisões

### Reutilizar a solução e as camadas atuais

**Decisão**: Implementar no Domain/Service/Infra/API existentes em vez de criar outro backend.

**Evidência**: A solução `Uniaraxa.slnx` já referencia projetos para essas quatro camadas; a API já registra `IStudentRepository` e `IStudentService`.

**Alternativas consideradas**: Criar solução nova na pasta de documentação; rejeitada por duplicar o backend encontrado e por não reutilizar as convenções presentes.

### Manter ADO.NET e migrations SQL versionadas

**Decisão**: Preservar `Microsoft.Data.SqlClient` e scripts SQL revisáveis. Não adicionar EF Core apenas para migrations.

**Evidência**: O repositório executa SQL parametrizado diretamente; o projeto Infra não tem EF Core e o escopo pede preservar a infraestrutura.

**Alternativas consideradas**: Introduzir EF Core e seu provedor SQL Server; rejeitada neste plano por adicionar uma dependência de produção e migrar a persistência sem necessidade funcional.

### Unicidade case-insensitive com coluna de 2.000 caracteres

**Decisão proposta**: Para gravações feitas pela API, abrir transação, adquirir `sp_getapplock` exclusivo em recurso derivado do e-mail ASCII em maiúsculas e então procurar a string completa sem distinção de caixa antes de inserir/atualizar. O recurso de lock pode ser SHA-256 em hexadecimal; o hash só serializa candidatos e nunca é tratado como identidade única. Manter o lock até commit/rollback.

**Racional**: A consulta após o lock evita a corrida entre verificar e gravar; comparar o e-mail completo evita falsos conflitos por colisão de hash. Uma chave de índice única sobre o valor máximo `nvarchar(2000)` pode exceder o limite de chave de índice do SQL Server, conforme a versão/configuração alvo.

**Alternativas consideradas**:
- Checagem de duplicidade fora de transação: rejeitada, pois duas gravações concorrentes podem passar a checagem.
- Índice único simples no e-mail de 2.000 caracteres: rejeitado por limite de chave do SQL Server.
- Reduzir o tamanho máximo do e-mail: não escolhido porque mudaria a spec.
- Stored procedure/trigger obrigatório para todo escritor: alternativa necessária se houver gravações fora desta API; não adotada sem evidência de outros escritores.

**Condição**: Confirmar que esta API é a única via de escrita da tabela. Se existirem escritores externos, levar o controle de unicidade ao banco e revisar este desenho.

### Tamanho do nome e Unicode

**Decisão**: Contar pontos de código Unicode na validação Domain. Usar capacidade SQL de até 500 unidades UTF-16 para guardar 250 pontos de código suplementares, mantendo o limite semântico na aplicação.

**Racional**: `string.Length` em .NET e `NVARCHAR(n)` contam unidades UTF-16, não pontos de código; limitar ambos diretamente a 250 rejeitaria alguns valores que a spec permite.

### Contrato HTTP

**Decisão**: Manter rotas existentes em minúsculas/singular, adicionar PUT; representar a listagem por objeto paginado `{ items, page, pageSize, totalCount }`. Usar `ProblemDetails` para erros quando não houver envelope interno a preservar.

**Racional**: O código atual usa `api/student`, `CreatedAtAction`, `Ok`, `NotFound` e `NoContent`; não foi encontrado padrão compartilhado de DTO/erro.

**Alternativas consideradas**: Renomear rotas ou criar versão `/v1`; rejeitada sem evidência de necessidade e sem inventar novo padrão. Ainda é necessário verificar consumidores existentes devido à troca do array simples pela resposta paginada.

### Testes

**Decisão**: Criar projeto de testes separado, com testes unitários para domínio/serviço, teste de API e integração SQL explícita em banco descartável.

**Racional**: Não foi encontrado projeto de testes; concorrência e migração exigem validar SQL real, sem apontar para banco de produção.

**Alternativas consideradas**: Testes SQL apenas mockados; insuficientes para provar locks, tipos e script de migration.

## Questões para confirmar antes da implementação

1. A solution `Uniaraxa.slnx` na raiz é realmente o destino desta funcionalidade?
2. A API será a única escritora de `dbo.Students`?
3. Qual versão/collation do SQL Server alvo e como migrations são aprovadas/aplicadas no ambiente pronto?
4. Há clientes que dependem do array da listagem ou de DELETE idempotente?
5. A constitution válida existe fora da árvore atualmente aberta?

