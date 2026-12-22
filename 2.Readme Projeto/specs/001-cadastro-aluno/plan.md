# Plano de Implementação: Cadastro de Aluno

**Branch**: Não criada | **Data**: 2026-11-26 | **Spec**: [spec.md](spec.md)

**Entrada**: Especificação `specs/001-cadastro-aluno/spec.md` e pré-análise registrada na conversa.

## Resumo

Evoluir o backend .NET 10 já existente para cumprir o CRUD de alunos definido na spec, reutilizando as camadas Domain, Service, Infra e API, a tabela `dbo.Students` e a conexão SQL Server já configurada. O plano preserva ADO.NET/`Microsoft.Data.SqlClient`, adiciona validação de domínio, paginação, atualização completa, resultados HTTP explícitos e testes. A migração será versionada em SQL, sem introduzir Entity Framework ou alterar a infraestrutura hospedada.

## Contexto técnico

- **Linguagem/versão**: C# / .NET 10 (`net10.0` nos projetos existentes).
- **Dependências de produção**: ASP.NET Core e `Microsoft.Data.SqlClient` já usados pelo projeto; nenhuma biblioteca de persistência nova proposta.
- **Armazenamento**: SQL Server existente, tabela `dbo.Students`.
- **Testes**: Não há projeto de testes encontrado. Criar um projeto .NET 10 de testes; usar dependências somente de desenvolvimento e SQL Server descartável para testes de integração.
- **Plataforma**: Serviço web ASP.NET Core.
- **Tipo de projeto**: API HTTP em camadas Domain/Service/Infra/API.
- **Metas de desempenho**: Não definidas na spec; não estabelecer SLO novo neste plano.
- **Restrições**: Preservar SQL Server e padrões existentes; nome até 250 pontos de código Unicode; e-mail ASCII `addr-spec` RFC 5322 até 2.000 caracteres, único sem distinção entre maiúsculas/minúsculas.
- **Escala/escopo**: CRUD de aluno, incluindo listagem paginada; sem novos consumidores ou integrações no escopo.

### Abordagem técnica

1. Reutilizar os projetos existentes, sem criar um segundo backend nem renomear projetos.
2. Tornar as operações do fluxo Student assíncronas de ponta a ponta para não bloquear threads da API durante I/O SQL.
3. Validar o nome contando pontos de código Unicode, não unidades UTF-16; validar e-mail conforme o formato fixado na spec, sem dependência de runtime adicional.
4. Introduzir DTOs HTTP para que a API não faça binding direto na entidade Domain; mapear erros de validação, duplicidade, ausência e indisponibilidade para os status definidos.
5. Manter as rotas atuais `api/student` e `api/student/{id}`; adicionar `PUT api/student/{id}` e paginação por `page`/`pageSize`.
6. Usar transação e `sp_getapplock` com recurso derivado do e-mail ASCII convertido para maiúsculas para serializar gravações concorrentes do mesmo e-mail. Dentro da transação, comparar o valor completo sem distinção de maiúsculas/minúsculas antes de inserir/atualizar. Não usar hash truncado como chave única: colisões não podem produzir falsos conflitos.
7. Criar script versionado para ampliar os campos sem remover registros. Não criar índice único comum sobre `nvarchar(2000)`; sua largura excede o limite de chave de índice do SQL Server. A estratégia de unicidade pressupõe que as gravações de alunos passem por este serviço.
8. Adicionar testes unitários, de API e de integração SQL, executados contra um banco de teste explicitamente configurado.

## Constitution Check

**Resultado: NÃO AVALIÁVEL — bloqueio de governança antes da implementação.**

- O workspace atual não contém `.specify/memory/constitution.md`.
- O único arquivo localizado está em `aulah1/.specify/memory/constitution.md`, fora do workspace atual, e mantém as seções de princípios e governança como marcadores do template; não há princípios ratificados a verificar.
- Este plano respeita as restrições explícitas da spec (DDD, Repository, .NET 10, SQL Server existente e sem nova dependência de produção), mas isso não substitui uma constitution válida. Confirmar o documento aplicável antes de iniciar implementação.

## Estrutura do projeto

### Artefatos desta funcionalidade

```text
2.Readme Projeto/specs/001-cadastro-aluno/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
    └── students.openapi.yaml
```

### Código existente a evoluir

```text
Uniaraxa.Domain/
├── Entities/Student.cs
├── Interfaces/IStudentRepository.cs
└── ValueObjects/StudentEmail.cs                 # novo
Uniaraxa.Service/
├── IStudentService.cs
├── StudentService.cs
└── Exceptions/
    ├── DuplicateStudentEmailException.cs        # novo
    └── StudentPersistenceUnavailableException.cs # novo
ClassLibrary1/
└── Repositories/StudentRepository.cs
Uniaraxa.API/
├── Controllers/StudentController.cs
├── Contracts/
│   ├── StudentWriteRequest.cs                   # novo
│   ├── StudentResponse.cs                       # novo
│   └── StudentPageResponse.cs                   # novo
└── Program.cs
database/migrations/
└── 001_student_field_limits.sql                 # novo
1. SQL - cria a tabela students.sql
Uniaraxa.Tests/                                  # novo projeto
├── Uniaraxa.Tests.csproj
├── StudentDomainTests.cs
├── StudentServiceTests.cs
├── StudentApiTests.cs
└── StudentRepositoryIntegrationTests.cs
Uniaraxa.slnx
```

## Inventário de arquivos afetados

Os caminhos do código abaixo são relativos à raiz da solução/repositório `Uniaraxa`. A lista foi inferida pelo código atual e pela spec; poderá ser refinada antes da implementação, após revisar as alterações locais já existentes.

| Caminho | Ação planejada | Motivo |
|---|---|---|
| `Uniaraxa.Domain/Entities/Student.cs` | Alterar | Manter invariantes e dados do aluno sem expor binding HTTP |
| `Uniaraxa.Domain/Interfaces/IStudentRepository.cs` | Alterar | Contratos assíncronos, paginação e resultado de update/delete |
| `Uniaraxa.Domain/ValueObjects/StudentEmail.cs` | Criar | Validar formato e igualdade case-insensitive sem dependência externa |
| `Uniaraxa.Service/IStudentService.cs` | Alterar | Expor operações CRUD e listagem paginada assíncronas |
| `Uniaraxa.Service/StudentService.cs` | Alterar | Orquestrar domínio/repositório e preservar a regra de unicidade |
| `Uniaraxa.Service/Exceptions/DuplicateStudentEmailException.cs` | Criar | Representar conflito de negócio de forma explícita |
| `Uniaraxa.Service/Exceptions/StudentPersistenceUnavailableException.cs` | Criar | Distinguir indisponibilidade SQL dos erros de negócio |
| `ClassLibrary1/Repositories/StudentRepository.cs` | Alterar | Consultas paginadas, transação de unicidade, detecção de linhas inexistentes e I/O assíncrono |
| `Uniaraxa.API/Controllers/StudentController.cs` | Alterar | Validação HTTP, PUT, paginação e status 200/201/204/400/404/409/503 |
| `Uniaraxa.API/Contracts/StudentWriteRequest.cs` | Criar | Entrada HTTP para criação/atualização integral |
| `Uniaraxa.API/Contracts/StudentResponse.cs` | Criar | Contrato de saída estável, com `Id`, `Name` e `Email` |
| `Uniaraxa.API/Contracts/StudentPageResponse.cs` | Criar | Resposta paginada com itens, página, tamanho e total |
| `Uniaraxa.API/Program.cs` | Alterar | Registro de tratamento explícito de falhas e ponto de entrada acessível a testes de API |
| `1. SQL - cria a tabela students.sql` | Atualizar | Alinhar criação de banco novo aos tamanhos persistidos da spec |
| `database/migrations/001_student_field_limits.sql` | Criar | Atualizar a tabela já existente sem substituir a infraestrutura |
| `Uniaraxa.Tests/Uniaraxa.Tests.csproj` | Criar | Adicionar testes .NET 10 sem dependências de teste em produção |
| `Uniaraxa.Tests/StudentDomainTests.cs` | Criar | Limites, formato e igualdade de e-mail |
| `Uniaraxa.Tests/StudentServiceTests.cs` | Criar | Regras de negócio, conflito e exclusão/atualização inexistentes |
| `Uniaraxa.Tests/StudentApiTests.cs` | Criar | Contrato HTTP, códigos e paginação |
| `Uniaraxa.Tests/StudentRepositoryIntegrationTests.cs` | Criar | SQL real, concorrência e migração em banco descartável |
| `Uniaraxa.slnx` | Alterar | Incluir o novo projeto de testes |
| `2.Readme Projeto/specs/001-cadastro-aluno/plan.md` | Criar | Plano |
| `2.Readme Projeto/specs/001-cadastro-aluno/research.md` | Criar | Decisões técnicas e alternativas |
| `2.Readme Projeto/specs/001-cadastro-aluno/data-model.md` | Criar | Modelo e invariantes |
| `2.Readme Projeto/specs/001-cadastro-aluno/quickstart.md` | Criar | Guia de validação local |
| `2.Readme Projeto/specs/001-cadastro-aluno/contracts/students.openapi.yaml` | Criar | Contrato externo da API |

`Uniaraxa.API/appsettings.json`, `Uniaraxa.API/appsettings.Development.json` e os projetos de produção não precisam de novos pacotes ou alteração de infraestrutura neste plano. A connection string deve continuar fora de novas alterações e não deve receber credenciais versionadas.

## Ordem de execução proposta

1. Confirmar constitution aplicável, SQL Server alvo/versão, exclusividade dos escritores da tabela e janela de migração.
2. Implementar e testar as invariantes de domínio e o valor de e-mail.
3. Criar/revisar o script de atualização e atualizar o script para bancos novos; verificar dados existentes e duplicidades antes de aplicar.
4. Evoluir interfaces e serviço; implementar no repositório as transações de unicidade, paginação e detecção de linhas afetadas.
5. Adicionar DTOs, atualizar endpoints e mapear erros/códigos HTTP conforme o contrato OpenAPI.
6. Criar projeto de testes e validar os fluxos Domain/Service/API/SQL, incluindo concorrência.
7. Revisar compatibilidade do contrato, executar build e testes contra banco descartável; só então preparar instruções de aplicação da migration no ambiente alvo.

## Riscos novos identificados

| Risco não explicitado na spec | Impacto | Mitigação proposta |
|---|---|---|
| A tabela e o repositório atuais limitam nome/e-mail a 200/320, abaixo da spec (250/2.000) | Rejeição no banco ou truncamento se aplicação e schema divergirem | Alterar validação, parâmetros e schema em conjunto; testar os limites |
| Um índice único comum em `nvarchar(2000)` pode exceder o limite de chave do SQL Server para valores aceitos no extremo superior | O mecanismo mais simples de unicidade não consegue garantir todos os valores permitidos | Serializar gravações da API por e-mail em transação; confirmar versão do SQL Server e escritores externos antes de implementar |
| Dados existentes podem conter e-mails duplicados quando comparados sem distinção de caixa | O estado prévio já viola a regra e pode mascarar novos conflitos | Executar diagnóstico de duplicidade case-insensitive e resolver os registros antes da ativação |
| O schema usa `NVARCHAR(n)` em unidades UTF-16, enquanto a spec limita pontos de código Unicode | 250 caracteres suplementares podem precisar de até 500 unidades UTF-16 | Persistir espaço suficiente (proposta: `NVARCHAR(500)`) e aplicar limite de pontos de código na aplicação |
| Lista vazia hoje responde 404; DELETE de ID inexistente hoje responde 204 | Mudanças observáveis para consumidores atuais | Registrar como mudança intencional da spec e confirmar consumidores antes do release |
| A listagem atual retorna array simples; a spec exige paginação e total | Consumidores que esperam array terão contrato incompatível | Publicar contrato e coordenar/versionar a mudança se houver consumidores existentes |
| A spec fixa RFC 5322 completa, mas não define casos práticos aceitos e não há validador instalado | Implementação própria pode divergir da RFC ou aceitar/rejeitar endereços inesperados | Definir vetores de teste positivos/negativos e validar o parser sem adicionar dependência de runtime |
| Não existe projeto de testes nem convenção de teste observada | Requer escolher framework e obter SQL Server isolado para integração | Manter pacote de teste apenas no projeto de testes; exigir connection string explícita de banco descartável |
| As alterações atuais do repositório estão não commitadas, incluindo arquivos de domínio/API/Infra e artefatos de build | Mudanças de implementação futuras podem conflitar com trabalho local | Tratar o working tree atual como baseline; revisar diffs antes de cada edição e não descartar arquivos existentes |
| A constitution disponível é placeholder e está fora do workspace | Não é possível atestar conformidade com princípios do projeto | Obter a constitution válida antes de implementação e reavaliar o gate |
| O workspace aberto contém apenas documentação; o backend alvo está na raiz/sibling da solução | Pode haver divergência entre o diretório pretendido e o código encontrado | Este plano assume como alvo a solução `Uniaraxa.slnx`; confirmar antes de implementação |

## Acompanhamento de complexidade

| Acréscimo | Justificativa | Alternativa mais simples rejeitada |
|---|---|---|
| Projeto de testes | Não existe projeto de testes e as regras críticas incluem concorrência/SQL | Testar apenas manualmente não verifica regressões |
| Serialização de gravações de e-mail | O campo de até 2.000 caracteres não cabe com segurança como chave única convencional de índice | Comparação prévia sem transação permite duplicidade em concorrência |

