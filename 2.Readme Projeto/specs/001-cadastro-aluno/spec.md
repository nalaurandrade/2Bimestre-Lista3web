# Especificação: Cadastro de Aluno

**Diretório da funcionalidade**: `specs/001-cadastro-aluno`

**Branch**: Não criada; nenhuma automação de branch está configurada neste workspace.

**Data**: 2026-11-26

**Status**: Draft

**Entrada**: Criar um backend para CRUD de cadastro de aluno com nome e e-mail, usando a análise de requisitos aprovada na conversa.

## Cenários e resultados de aceitação

### História 1 — Cadastrar aluno (Prioridade: P1)

Um consumidor do serviço cadastra um aluno e recebe um identificador para consultar e manter o cadastro.

**Por que esta prioridade**: Sem cadastro, as demais operações não têm dados sobre os quais atuar.

**Teste independente**: Enviar um cadastro válido e verificar a resposta e a persistência do aluno.

**Resultados EARS**:

- **EARS-001** — Quando um consumidor enviar nome e e-mail válidos e o e-mail ainda não estiver cadastrado, o sistema deverá criar um aluno, persistir os valores enviados e responder com HTTP 201 contendo o identificador atribuído e os dados cadastrados.
- **EARS-002** — Quando um consumidor enviar um nome ausente, nulo, vazio ou composto somente por caracteres Unicode White_Space, o sistema deverá rejeitar o cadastro com HTTP 400 e não persistir aluno.
- **EARS-003** — Quando um consumidor enviar um nome com mais de 250 pontos de código Unicode, o sistema deverá rejeitar o cadastro com HTTP 400 e não persistir aluno.
- **EARS-004** — Quando um consumidor enviar um e-mail ausente, nulo, vazio ou composto somente por caracteres Unicode White_Space, o sistema deverá rejeitar o cadastro com HTTP 400 e não persistir aluno.
- **EARS-005** — Quando um consumidor enviar um e-mail com mais de 2.000 caracteres ASCII ou que não corresponda ao formato definido nesta especificação, o sistema deverá rejeitar o cadastro com HTTP 400 e não persistir aluno.
- **EARS-006** — Quando um consumidor enviar um e-mail equivalente, sem distinção entre maiúsculas e minúsculas, ao e-mail de outro aluno cadastrado, o sistema deverá rejeitar o cadastro com HTTP 409 e manter inalterados os alunos existentes.

### História 2 — Consultar alunos (Prioridade: P1)

Um consumidor consulta um aluno específico ou percorre a lista de alunos cadastrados.

**Por que esta prioridade**: A consulta permite verificar os dados cadastrados e é necessária para os fluxos de manutenção.

**Teste independente**: Consultar um ID existente e inexistente e listar uma coleção conhecida, inclusive uma página sem resultados.

**Resultados EARS**:

- **EARS-007** — Quando um consumidor consultar o identificador de um aluno existente, o sistema deverá responder com HTTP 200 e retornar o identificador, o nome e o e-mail persistidos.
- **EARS-008** — Quando um consumidor consultar um identificador inexistente, o sistema deverá responder com HTTP 404 e não deverá retornar um aluno.
- **EARS-009** — Quando um consumidor solicitar a lista sem os parâmetros `page` e `pageSize`, o sistema deverá responder com HTTP 200 e retornar a primeira página com até 50 alunos, ordenados pelo identificador em ordem crescente, e informar o total de registros.
- **EARS-010** — Quando um consumidor solicitar uma página válida por `page` e `pageSize`, o sistema deverá responder com HTTP 200 e retornar somente os alunos daquela página, em ordem crescente de identificador, e informar o total de registros.
- **EARS-011** — Quando uma página válida não contiver alunos, inclusive quando seu número exceder a última página disponível, o sistema deverá responder com HTTP 200 e retornar uma coleção vazia.
- **EARS-012** — Quando um consumidor solicitar `page` menor que 1, `pageSize` menor que 1 ou `pageSize` maior que 100, o sistema deverá rejeitar a solicitação com HTTP 400.

### História 3 — Atualizar aluno (Prioridade: P1)

Um consumidor substitui os dados de um aluno existente, sem alterar seu identificador.

**Por que esta prioridade**: A atualização mantém o cadastro correto ao longo do tempo.

**Teste independente**: Atualizar ambos os campos de um aluno existente e verificar os dados retornados e persistidos.

**Resultados EARS**:

- **EARS-013** — Quando um consumidor atualizar um aluno existente com nome e e-mail válidos e não duplicados, o sistema deverá substituir os dois valores, preservar o identificador e responder com HTTP 200 e os dados atualizados.
- **EARS-014** — Quando um consumidor atualizar um aluno com um nome ausente, nulo, vazio, composto somente por caracteres Unicode White_Space ou com mais de 250 pontos de código Unicode, o sistema deverá rejeitar a atualização com HTTP 400 e manter os dados persistidos inalterados.
- **EARS-015** — Quando um consumidor atualizar um aluno com e-mail ausente, nulo, vazio, composto somente por espaços em branco, maior que 2.000 caracteres ASCII ou fora do formato definido nesta especificação, o sistema deverá rejeitar a atualização com HTTP 400 e manter os dados persistidos inalterados.
- **EARS-016** — Quando um consumidor atualizar um aluno com e-mail equivalente, sem distinção entre maiúsculas e minúsculas, ao de outro aluno, o sistema deverá rejeitar a atualização com HTTP 409 e manter os dados persistidos inalterados.
- **EARS-017** — Quando um consumidor atualizar um aluno usando um e-mail equivalente ao que já pertence ao próprio aluno, o sistema deverá aceitar a atualização se os demais dados forem válidos e responder com HTTP 200.
- **EARS-018** — Quando um consumidor atualizar um identificador inexistente, o sistema deverá responder com HTTP 404 e não deverá criar nem alterar aluno.

### História 4 — Excluir aluno (Prioridade: P1)

Um consumidor remove definitivamente um aluno existente.

**Por que esta prioridade**: A exclusão física atende ao requisito de remover cadastros que não devem mais existir.

**Teste independente**: Excluir um aluno existente, confirmar que consultas posteriores retornam 404 e tentar excluir um ID inexistente.

**Resultados EARS**:

- **EARS-019** — Quando um consumidor excluir um aluno existente, o sistema deverá remover fisicamente o cadastro e responder com HTTP 204 sem corpo de resposta.
- **EARS-020** — Quando um consumidor consultar o identificador de um aluno excluído, o sistema deverá responder com HTTP 404.
- **EARS-021** — Quando um consumidor excluir um identificador inexistente, o sistema deverá responder com HTTP 404 e não deverá alterar outros cadastros.

## Casos de borda

- **EARS-022** — Quando um cadastro ou atualização contiver um nome com exatamente 250 pontos de código Unicode, o sistema deverá aceitar o valor se os demais dados forem válidos e preservá-lo sem remover espaços ou alterar caracteres.
- **EARS-023** — Quando um cadastro ou atualização contiver um e-mail `addr-spec` ASCII com exatamente 2.000 caracteres e que corresponda ao formato definido nesta especificação, o sistema deverá aceitar o valor se não houver duplicidade.
- **EARS-024** — Quando dois pedidos concorrentes tentarem cadastrar ou atribuir o mesmo e-mail, sem distinção entre maiúsculas e minúsculas, a apenas um aluno, o sistema deverá persistir no máximo um cadastro com esse e-mail e responder HTTP 409 ao pedido perdedor.
- **EARS-025** — Quando qualquer operação que dependa do SQL Server falhar por indisponibilidade ou erro de persistência, o sistema deverá responder com HTTP 503 e, se a operação modificar dados, não deverá deixar a alteração parcialmente aplicada.
- **EARS-026** — Quando uma listagem não encontrar alunos cadastrados, o sistema deverá responder com HTTP 200, informar total igual a zero e retornar uma coleção vazia.

## Requisitos

### Requisitos funcionais

- **FR-001** — Quando um consumidor solicitar o cadastro de um aluno, o sistema deverá aceitar os campos nome e e-mail, atribuir um identificador único que o consumidor não precise fornecer e persistir o registro quando todas as validações forem satisfeitas.
- **FR-002** — Quando o sistema validar nome, deverá exigir ao menos um ponto de código que não seja Unicode White_Space, aceitar no máximo 250 pontos de código Unicode e preservar exatamente o valor válido enviado.
- **FR-003** — Quando o sistema validar e-mail, deverá exigir ao menos um caractere não vazio, aceitar no máximo 2.000 caracteres ASCII e validar o formato `addr-spec` definido na seção 3.4.1 da RFC 5322, sem exigir confirmação de propriedade ou comprovação de entrega.
- **FR-004** — Quando o sistema comparar e-mails para unicidade, deverá usar comparação ordinal sem distinção entre maiúsculas e minúsculas, sem remover espaços ou aplicar outras transformações; quando o valor for válido, deverá preservar a representação enviada para consultas.
- **FR-005** — Quando um cadastro ou atualização violar validação de campo, o sistema deverá rejeitar a operação e manter os dados persistidos inalterados.
- **FR-006** — Quando um cadastro ou atualização resultar em e-mail duplicado, incluindo conflito detectado durante gravações concorrentes, o sistema deverá rejeitar a operação como conflito e preservar a unicidade.
- **FR-007** — Quando um consumidor solicitar a consulta de um aluno por identificador, o sistema deverá retornar o cadastro se ele existir e responder HTTP 404 caso contrário.
- **FR-008** — Quando um consumidor solicitar a lista de alunos usando os parâmetros `page` e `pageSize`, o sistema deverá paginar os resultados, usar `page=1` e `pageSize=50` como padrões, limitar `pageSize` a 100, ordenar pelo identificador em ordem crescente e informar o total de registros.
- **FR-009** — Quando um consumidor solicitar a atualização de um aluno, o sistema deverá tratar a operação como substituição integral de nome e e-mail, preservar o identificador e responder HTTP 404 se o identificador não existir.
- **FR-010** — Quando um consumidor solicitar a exclusão de um aluno existente, o sistema deverá excluir fisicamente o registro; quando o identificador não existir, deverá responder HTTP 404.
- **FR-011** — Quando uma operação for rejeitada por entrada inválida, duplicidade, ausência de registro ou falha de persistência, o sistema deverá responder com o resultado HTTP correspondente: 400 para entrada inválida, 409 para e-mail duplicado, 404 para identificador inexistente e 503 para indisponibilidade ou falha de persistência; quando uma operação for concluída, deverá responder com 201 para criação, 200 para consulta, listagem ou atualização e 204 sem corpo para exclusão.
- **FR-012** — Quando o serviço for implementado e integrado, deverá respeitar os padrões de API e convenções já adotados pelo projeto, sem alterar a infraestrutura SQL Server existente nem introduzir dependências externas além do SQL Server.

### Entidades principais

- **Aluno**: cadastro identificado por um identificador único e imutável, com nome obrigatório de até 250 caracteres e e-mail obrigatório, válido, de até 2.000 caracteres e único sem distinção entre maiúsculas e minúsculas.

## Critérios de sucesso

- **SC-001** — Quando a suíte de aceitação executar os fluxos de criar, consultar, listar, atualizar e excluir com dados válidos, o sistema deverá produzir os resultados definidos para 100% dos cenários.
- **SC-002** — Quando a suíte enviar nomes e e-mails ausentes, inválidos ou acima dos limites, o sistema deverá rejeitar 100% dessas operações e não deverá alterar os dados persistidos em nenhuma delas.
- **SC-003** — Quando a suíte tentar duplicar um e-mail variando somente maiúsculas e minúsculas, inclusive em pedidos concorrentes, o sistema deverá manter no máximo um aluno com aquele e-mail e responder HTTP 409 aos pedidos recusados.
- **SC-004** — Quando a suíte consultar, atualizar ou excluir um identificador inexistente, o sistema deverá responder HTTP 404 em 100% das tentativas.

## Restrições e limites

- O serviço será um backend .NET 10, organizado segundo DDD e padrão Repository, conforme solicitado; esses são limites para a fase de planejamento e implementação, não resultados funcionais.
- A persistência será em SQL Server na infraestrutura já pronta. O projeto deverá criar a estrutura de dados necessária para aluno por meio de migration, sem alterar a infraestrutura hospedada.
- O CRUD de aluno não incluirá autenticação, autorização, confirmação de e-mail, notificações, integrações externas ou exclusão lógica nesta funcionalidade.
- O contrato deverá manter as convenções existentes do projeto; se não houver convenção aplicável, os códigos HTTP definidos em FR-011 são os resultados esperados.
- Esta funcionalidade não altera cadastros, contratos ou comportamentos de outras entidades.

## Premissas

- Cada pedido de atualização fornece nome e e-mail; atualização parcial não faz parte deste escopo.
- O formato de e-mail é um `addr-spec` ASCII conforme a seção 3.4.1 da RFC 5322, e o serviço não verifica se a caixa postal existe ou recebe mensagens.
- A comparação de unicidade ignora diferenças entre maiúsculas e minúsculas e não remove espaços; endereços com espaços inválidos serão rejeitados pela validação de formato.
- A listagem usa paginação baseada em número de página, com página inicial 1, tamanho padrão 50 e máximo 100.
- A aplicação atende consumidores que já têm acesso à API; não será criado mecanismo novo de autenticação neste escopo.
