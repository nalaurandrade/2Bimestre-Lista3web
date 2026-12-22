# Modelo de dados: Cadastro de Aluno

## Entidade Student

| Campo | Tipo lógico | Persistência proposta | Regras |
|---|---|---|---|
| `Id` | Identificador inteiro | `INT IDENTITY(1,1)`, chave primária | Atribuído pelo sistema, único e imutável |
| `Name` | Texto Unicode | `NVARCHAR(500) NOT NULL` | Deve conter ao menos um caractere diferente de Unicode White_Space; no máximo 250 pontos de código Unicode; valor válido preservado exatamente |
| `Email` | Endereço ASCII | `NVARCHAR(2000) NOT NULL` | `addr-spec` conforme RFC 5322; comprimento máximo 2.000 caracteres ASCII; representação enviada preservada; comparação de unicidade ordinal sem distinção entre maiúsculas/minúsculas |

`NVARCHAR(500)` é a capacidade física proposta porque SQL Server conta unidades UTF-16; até 250 pontos de código podem ocupar 500 unidades quando todos forem suplementares. A aplicação continua responsável por impor o limite semântico de 250 pontos de código.

## Invariantes

- Nome e e-mail não podem ser nulos, vazios ou compostos somente por Unicode White_Space.
- Um e-mail é duplicado quando outro registro ativo tem o mesmo conteúdo ASCII sob comparação ordinal sem distinção entre caixa; espaços e outras transformações não são removidos.
- Uma atualização substitui nome e e-mail e não modifica `Id`.
- A exclusão remove a linha de `dbo.Students`.
- Falha de validação, conflito de e-mail ou falha SQL não deixa atualização parcial.
- A unicidade concorrente é serializada pelo repositório através de transação e `sp_getapplock`; o hash do recurso de lock não é usado para decidir igualdade.

## Paginação

Listagem usa `page` iniciando em 1; `pageSize` padrão 50 e máximo 100. A ordenação é por `Id` crescente. Resposta vazia é `items: []`, com `totalCount: 0` quando a tabela não contém alunos.

## Migração

Manter `dbo.Students` e os dados atuais. Ampliar `Name` de 200 para 500 unidades UTF-16 e `Email` de 320 para 2.000 caracteres. Antes da liberação, executar diagnóstico de duplicidades de e-mail ignorando caixa. Não apagar nem escolher automaticamente entre registros duplicados; resolver manualmente antes de habilitar a regra.

O plano não cria uma constraint/índice único convencional sobre `Email`, pois o tamanho máximo excede os limites de chave do SQL Server. A garantia proposta cobre as gravações pelo serviço. Se houver outros escritores, a regra deverá ser aplicada dentro do banco e o desenho revisto.

