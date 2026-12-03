# Projeto final — API de Gestão de Usuários

**Disciplina:** Programação Web II  
**Tecnologia principal:** ASP.NET Core Minimal APIs (.NET 10)  
**Divulgação do desafio:** entre as aulas 3 e 4  
**Entrega final:** ao término da aula 9, na data informada pelo professor no LMS  
**Formato de entrega:** repositório GitHub acessível ao professor ou arquivo `.zip` no LMS

## 1. Contexto do desafio

Uma empresa precisa de uma API para administrar os usuários de sua plataforma. Você será responsável por desenvolver essa API, aplicando os conhecimentos trabalhados ao longo da disciplina.

Nas aulas, nosso domínio de estudo será a **Gestão de Documentos**. Neste desafio, você deverá **transferir os conceitos para o domínio de Gestão de Usuários**. Não é necessário criar uma interface web: a entrega é uma API HTTP testável por arquivos `.http`, Postman ou ferramenta equivalente.

O objetivo é demonstrar domínio de **Minimal APIs, roteamento, JSON e DTOs, middlewares, Endpoint Filters, CORS, logging e proteção de senhas**, com código organizado e respostas HTTP coerentes. A aplicação deve seguir boas práticas básicas, mas **não precisa ser uma solução pronta para produção**.

## 2. Funcionalidades obrigatórias

### 2.1. Cadastro e gerenciamento de usuários

Implemente os endpoints abaixo. Utilize o prefixo `/api/v1/usuarios` para demonstrar organização e versionamento das rotas.

| Método | Rota | Comportamento | Resposta esperada |
|---|---|---|---|
| `POST` | `/api/v1/usuarios` | Cadastrar usuário | `201 Created` |
| `GET` | `/api/v1/usuarios` | Listar usuários | `200 OK` |
| `GET` | `/api/v1/usuarios/{id:guid}` | Consultar usuário por ID | `200 OK` ou `404 Not Found` |
| `PUT` | `/api/v1/usuarios/{id:guid}` | Atualizar nome, e-mail e, opcionalmente, cargo | `200 OK`, `400`, `404` ou `409` |
| `PATCH` | `/api/v1/usuarios/{id:guid}/desativacao` | Desativar usuário sem removê-lo | `200 OK` ou `404 Not Found` |

**Regras de negócio:**

- O `Id` deve ser gerado automaticamente como `Guid`.
- `Nome`, `Email` e `Senha` são obrigatórios no cadastro. A senha deve ter **pelo menos 8 caracteres**.
- O e-mail deve ter formato válido e ser **único**, desconsiderando diferenças entre letras maiúsculas e minúsculas. A validação deve ocorrer também na atualização.
- O usuário começa com `Ativo = true`.
- A desativação altera `Ativo` para `false`, **sem excluir o registro**. Desativar novamente um usuário já inativo não deve causar erro.
- A listagem e a consulta individual devem incluir usuários inativos, permitindo observar a desativação.
- A atualização não deve permitir alterar `Id`, `SenhaHash` ou `CriadoEm` por meio do DTO de atualização.
- Não é necessário implementar login, autenticação JWT, perfis de acesso ou autorização de usuários nesta atividade.

**Status HTTP mínimos:**

- `400 Bad Request`: entrada inválida (por exemplo, nome vazio ou e-mail malformado).
- `404 Not Found`: usuário não encontrado.
- `409 Conflict`: e-mail já utilizado por outro usuário.
- `201 Created`: cadastro concluído, incluindo o cabeçalho `Location` apontando para a rota de consulta.
- `500 Internal Server Error`: erro inesperado, sem expor detalhes internos ou dados sensíveis ao cliente.

### 2.2. Modelo de dados

A entidade `Usuario` deve conter:

| Propriedade | Tipo | Regra |
|---|---|---|
| `Id` | `Guid` | Gerado no cadastro |
| `Nome` | `string` | Obrigatório |
| `Email` | `string` | Obrigatório e único |
| `SenhaHash` | `string` | Hash seguro; nunca retornar na API |
| `Ativo` | `bool` | `true` no cadastro |
| `CriadoEm` | `DateTime` | Preenchido automaticamente em UTC |
| `AtualizadoEm` | `DateTime?` | Recomendado; atualizado quando houver alteração |
| `Cargo` | `string?` | Opcional |

**Separe entidade e contratos HTTP.** Utilize pelo menos um DTO de cadastro, um de atualização e um de resposta. O DTO de cadastro recebe `senha`, mas **nenhum DTO de resposta pode conter `senha` ou `senha_hash`**.

### 2.3. Proteção da senha

- Não armazene senha em texto puro nem use criptografia reversível para armazená-la.
- Utilize `PasswordHasher<TUser>` do ecossistema .NET ou biblioteca apropriada para hashing de senhas.
- Não registre senha ou hash em logs, exceções, mensagens de erro ou respostas HTTP.
- Explique no `README.md` por que hash de senha é diferente de criptografia.

### 2.4. Minimal APIs, organização e roteamento

- A implementação principal deve usar **Minimal APIs**. Não utilize Controllers para implementar os endpoints obrigatórios.
- Agrupe as rotas de usuários com `MapGroup` ou estrutura equivalente.
- Separe as responsabilidades dos endpoints e das regras de negócio; não concentre toda a lógica no `Program.cs`.
- Utilize injeção de dependência para os serviços criados.
- Demonstre pelo menos uma restrição de rota, como `{id:guid}`.

Uma organização possível (não obrigatória) é:

```text
ApiUsuarios/
├── Program.cs
├── Endpoints/UsuariosEndpoints.cs
├── Models/Usuario.cs
├── DTOs/
├── Services/
├── Filters/
├── Middlewares/
├── appsettings.json
├── ApiUsuarios.http
└── README.md
```

### 2.5. Middleware customizado

Implemente **pelo menos um middleware customizado**. Exemplos: medir tempo de execução, registrar informações não sensíveis da requisição ou tratar exceções inesperadas.

O middleware deve ter uma responsabilidade identificável, participar corretamente do pipeline e não registrar credenciais. Se medir a duração, utilize `Stopwatch` ou mecanismo equivalente.

### 2.6. Endpoint Filter

Implemente **pelo menos um Endpoint Filter**, usando `IEndpointFilter` ou `AddEndpointFilter`, aplicado a um endpoint ou grupo de endpoints. Sugestões: validação de entrada ou auditoria de operações.

O filtro deve preservar o resultado da execução normal do endpoint quando a requisição for válida. **Não utilize Action Filters de Controllers** como substitutos.

### 2.7. JSON, serialização e respostas

As respostas que possuem corpo JSON devem seguir um envelope padronizado:

```json
{
  "dados_resposta": {
    "id": "c1f21a32-98ef-4e0b-8bcb-2b2bcd3517a1",
    "nome": "Maria Silva",
    "email": "maria@email.com",
    "ativo": true,
    "criado_em": "13/10/2026 20:30:15"
  },
  "timestamp_resposta": "13/10/2026 20:30:15",
  "tempo_da_resposta": "12 ms"
}
```

**Regras do contrato:**

- `dados_resposta` representa os **dados retornados**, nunca o corpo original da requisição. Para listagens, será um array.
- Para erros com corpo JSON, `dados_resposta` deve conter um objeto com `codigo` e `mensagem` (e, opcionalmente, detalhes de validação que não exponham dados sensíveis).
- Todos os nomes de propriedades JSON devem usar `snake_case`, em letras minúsculas.
- Propriedades nulas devem ser omitidas das respostas JSON.
- As datas **exibidas nas respostas** devem usar `dd/MM/yyyy HH:mm:ss` e representar o horário **UTC**. Documente que os horários são UTC. Internamente, utilize valores de data/hora em UTC; não é necessário alterar a representação interna para texto.
- `tempo_da_resposta` representa a duração aproximada do processamento no servidor, em milissegundos. Descreva no README como ela é medida. Não é necessário incluir o tempo de transmissão pela rede.
- O envelope deve ser aplicado a respostas com corpo, incluindo erros. **Respostas `204 No Content`, se utilizadas, não devem possuir corpo.**
- O corpo de cadastro deve usar DTO próprio e a desserialização automática do ASP.NET Core; não é necessário fazer `JsonSerializer.Deserialize` manualmente em todos os endpoints.

Exemplo de erro:

```json
{
  "dados_resposta": {
    "codigo": "email_duplicado",
    "mensagem": "O e-mail informado já está cadastrado."
  },
  "timestamp_resposta": "13/10/2026 20:31:02",
  "tempo_da_resposta": "4 ms"
}
```

### 2.8. CORS e configuração externa

- Configure uma política de CORS com a origem **`https://brunotrbr.github.io`**.
- Leia a lista de origens permitidas do `appsettings.json` (ou configuração externa equivalente), em vez de deixá-la fixa no código.
- Não utilize `AllowAnyOrigin()` como política final do projeto.
- Explique brevemente no README o motivo da política e como testá-la **em um navegador**, já que clientes `.http` e Postman não impõem as restrições de CORS do navegador.
- Não armazene segredos ou senhas reais em arquivos versionados.

### 2.9. Logging e tratamento de erros

- Utilize `ILogger` para registrar, pelo menos, inicialização ou operação relevante e um cenário de falha.
- Faça logs estruturados quando houver dados de contexto, sem expor senhas, hashes ou informações sensíveis.
- Trate entradas inválidas e erros inesperados, retornando códigos HTTP coerentes.
- **Serilog é opcional**: a integração com `ILogger` é suficiente para cumprir o requisito de logging.

### 2.10. Armazenamento e assincronismo

- O requisito mínimo é armazenar usuários **em memória**, usando `Dictionary<Guid, Usuario>` com sincronização apropriada ou `ConcurrentDictionary<Guid, Usuario>` (ou alternativa equivalente). A implementação deve considerar requisições concorrentes, inclusive a regra de e-mail único.
- Informe no README que os dados em memória serão perdidos quando a aplicação reiniciar.
- **Não crie métodos `async` artificiais** apenas para satisfazer uma exigência. Utilize `async/await` quando realizar operações verdadeiramente assíncronas de I/O, como banco de dados ou arquivos.
- A persistência com EF Core ou Dapper é **opcional** e pode substituir o armazenamento em memória.

## 3. Funcionalidades opcionais (aprofundamento)

As opções abaixo não substituem requisitos obrigatórios e não são necessárias para obter nota máxima na rubrica principal:

- Persistência com EF Core ou Dapper, incluindo instruções para criar o banco e executar o projeto.
- Upload e download de um arquivo associado ao usuário, com validação de tamanho e tipo, sem confiar diretamente no nome enviado pelo cliente.
- Criptografia autenticada de um dado sensível fictício, por exemplo com AES-GCM, explicando a diferença entre criptografia e hashing de senhas.
- Documentação OpenAPI/Swagger e testes automatizados.

O professor poderá atribuir **até 10 pontos de bônus**, respeitando a nota máxima da disciplina, mediante critérios informados previamente. O bônus não deve ser necessário para alcançar 100 pontos nos requisitos principais.

## 4. Testes e evidências mínimas

Entregue um arquivo `ApiUsuarios.http`, coleção Postman ou equivalente contendo requisições que permitam verificar:

1. Cadastro de usuário válido (`201`) e consulta pelo ID criado (`200`).
2. Listagem de usuários (`200`).
3. Atualização dos dados de um usuário (`200`).
4. Desativação e consulta posterior com `ativo: false`.
5. Consulta de ID inexistente (`404`).
6. Tentativa de cadastrar e-mail duplicado (`409`).
7. Envio de dados inválidos (`400`).
8. Ausência de `senha` e `senha_hash` em todas as respostas.
9. Formato `snake_case`, omissão de nulos e envelope de resposta.
10. Evidência do middleware, do Endpoint Filter e de um registro de log, com orientação de como reproduzir.

Inclua no README instruções de execução e a sequência de testes. Se o arquivo `.http` depender de IDs gerados durante a execução, explique como substituí-los ou utilize variáveis compatíveis com a ferramenta escolhida.

## 5. Checkpoints sugeridos

O desafio será divulgado **entre as aulas 3 e 4**. Os checkpoints abaixo são **formativos e opcionais**, não entregas avaliativas adicionais. Servem para ajudar a distribuir o trabalho até o fim da disciplina.

| Momento | Objetivo do checkpoint | Evidência sugerida |
|---|---|---|
| **Após a aula 4** | Projeto criado, endpoints iniciais, DTOs e primeiro Endpoint Filter | `GET`, `POST` e validação simples funcionando |
| **Após a aula 6** | CRUD e desativação completos; middleware, CORS, JSON e logging | Arquivo `.http` com fluxos principais e erros |
| **Após a aula 8** | Revisão de concorrência, documentação e, se desejado, persistência/arquivos | README e testes revisados |
| **Após a aula 9** | Hashing seguro, testes finais e empacotamento | Projeto completo pronto para entrega |

**Sugestão de uso:** ao final de cada checkpoint, reserve alguns minutos para conferir o próprio progresso com a tabela. Não é necessário apresentar o código ao professor nessas etapas, salvo orientação posterior.

## 6. Critérios de avaliação — 100 pontos

| Critério | Pontos | O que será observado |
|---|---:|---|
| Endpoints e regras de negócio | **20** | Cadastro, consulta, atualização, desativação, e-mail único e status HTTP |
| Minimal APIs, rotas e organização | **15** | `MapGroup`, `{id:guid}`, DTOs, serviços e responsabilidades separadas |
| Hashing e proteção de dados | **15** | Hash apropriado, ausência de senhas/hashes nas respostas e logs |
| Middleware e Endpoint Filter | **15** | Implementações funcionais, uso correto do pipeline e do resultado do endpoint |
| JSON, DTOs e respostas HTTP | **10** | Envelope, `snake_case`, datas, omissão de nulos e erros coerentes |
| CORS e configuração externa | **10** | Política explícita, origem correta, configuração e justificativa |
| Logging e tratamento de erros | **10** | `ILogger`, registros úteis e tratamento seguro de falhas |
| Documentação e testes HTTP | **5** | README, execução reproduzível e cenários de teste |
| **Total** | **100** | |

**Condições importantes de avaliação:** uma solução que armazena senhas em texto puro ou expõe senhas/hashes em respostas e logs não atende ao requisito de segurança, mesmo que os endpoints funcionem. O professor avaliará o comportamento demonstrado, não apenas a presença de nomes de classes ou palavras-chave.

## 7. Entregáveis

**Obrigatórios:**

- Código-fonte completo, incluindo arquivo `.csproj` e configuração necessária para execução.
- `README.md` com pré-requisitos, comandos de execução, estrutura do projeto, decisões técnicas e limitações conhecidas.
- Arquivo `.http`, coleção Postman ou equivalente, com cenários de sucesso e erro.
- Exemplos de respostas, sem credenciais reais.
- Explicação breve de como as senhas são protegidas, de como o tempo de resposta é medido e da política de CORS.

**Desejáveis:** documentação OpenAPI/Swagger, testes automatizados e diagrama simples de organização do projeto.

A aplicação deve poder ser executada seguindo o README, sem alterações manuais no código-fonte. Configurações locais e instalação de dependências descritas no README são permitidas.

## 8. Orientações finais

- Utilize **.NET 10** e **Minimal APIs** como implementação principal.
- Não copie o projeto de Gestão de Documentos trocando apenas nomes: adapte as regras ao novo domínio.
- Priorize o funcionamento correto e a clareza do código antes de adicionar funcionalidades opcionais.
- Não utilize dados pessoais reais nos exemplos ou evidências.
- Entregue pelo LMS um `.zip` do projeto ou o link de um repositório GitHub acessível ao professor, conforme instruções de entrega.
- **Prazo exato:** será comunicado pelo professor no LMS.

### Checklist de autoavaliação

- [ ] Minha API inicia conforme as instruções do README.
- [ ] Os cinco endpoints obrigatórios funcionam.
- [ ] O e-mail é único e a desativação não remove o usuário.
- [ ] Nenhuma resposta ou log contém senha ou hash.
- [ ] Utilizei Minimal APIs, um middleware customizado e um Endpoint Filter.
- [ ] Os JSONs seguem o contrato de resposta solicitado.
- [ ] Configurei CORS por configuração externa.
- [ ] Incluí logs e tratamento de erros.
- [ ] Os testes HTTP demonstram os cenários de sucesso e falha.
- [ ] Meu repositório ou `.zip` contém tudo o que é necessário para executar o projeto.
