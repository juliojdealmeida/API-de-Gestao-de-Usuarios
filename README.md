# API de Gestão de Usuários

API HTTP desenvolvida com ASP.NET Core Minimal APIs e .NET 10 para o desafio final de Programação Web II.
Para a realização da atividade foi utilizada Inteligência Artificial, a fim de reforçar a aprendizagem dos conceitos desenvolvidos nas aulas e aqui aplicados através da escrita do código. 

## Pré-requisitos

- .NET 10 SDK
- Visual Studio 2026 ou outro editor compatível

## Execução

Na pasta do projeto, execute:

```powershell
dotnet restore
dotnet run
```

A aplicação informa no terminal o endereço HTTP utilizado. O arquivo `API de Gestão de Usuários.http` utiliza `http://localhost:5166` por padrão; ajuste a variável `@baseUrl` caso a porta seja diferente.

## Endpoints

| Método | Rota | Resultado |
|---|---|---|
| POST | `/api/v1/usuarios` | Cria um usuário |
| GET | `/api/v1/usuarios` | Lista usuários, incluindo inativos |
| GET | `/api/v1/usuarios/{id}` | Consulta um usuário |
| PUT | `/api/v1/usuarios/{id}` | Atualiza nome, e-mail e cargo |
| PATCH | `/api/v1/usuarios/{id}/desativacao` | Desativa sem excluir |

O identificador possui restrição de rota GUID. O cadastro retorna `201 Created` e o cabeçalho `Location` aponta para a consulta do usuário criado.

## Contrato JSON

Respostas com corpo usam o envelope:

```json
{
  "dados_resposta": {},
  "timestamp_resposta": "13/10/2026 20:30:15",
  "tempo_da_resposta": "12 ms"
}
```

As propriedades usam `snake_case`, os valores nulos são omitidos e as datas são exibidas em UTC no formato `dd/MM/yyyy HH:mm:ss`. `tempo_da_resposta` é medido no servidor com `Stopwatch`, desde o início do middleware até o processamento da requisição; ele não inclui o tempo de transmissão pela rede.

Erros também usam o envelope. Por exemplo, e-mail duplicado retorna `409` com `codigo: "email_duplicado"`. Os status utilizados são `400` para entrada inválida, `404` para usuário inexistente, `409` para e-mail duplicado e `500` para falhas inesperadas.

Nenhuma resposta contém `senha` ou `senha_hash`.

## Segurança da senha

A senha recebida no cadastro não é armazenada. O serviço utiliza `PasswordHasher<Usuario>` para gerar um hash com salt e fatores de trabalho apropriados. Hashing é uma transformação de mão única para verificação de equivalência; criptografia é reversível mediante uma chave e serve para recuperar o conteúdo original. Por isso, senhas devem ser protegidas com hashing, e não com criptografia reversível.

Senhas, hashes e credenciais não são registrados nos logs.

## Organização

- `Models/Usuario.cs`: entidade de domínio.
- `DTOs/`: contratos de entrada e saída HTTP.
- `Services/`: regras de negócio, validações e armazenamento concorrente.
- `Endpoints/`: definição das Minimal APIs e mapeamento para DTOs.
- `Filters/`: Endpoint Filter para validação de entrada.
- `Middlewares/`: medição de duração, logs e tratamento seguro de exceções.
- `Responses/`: envelope e contrato de erros.
- `Serialization/`: conversores para datas UTC.

## Armazenamento

Os usuários são armazenados em memória usando `ConcurrentDictionary`, com sincronização nas operações compostas que verificam a unicidade do e-mail. Os dados são perdidos quando a aplicação é reiniciada. Não há autenticação, autorização ou persistência em banco de dados neste desafio.

## CORS

A política de CORS é lida de `appsettings.json` e permite a origem:

```text
https://brunotrbr.github.io
```

Essa política permite que a aplicação publicada nesse endereço faça requisições ao backend sem abrir a API para qualquer origem. Clientes como Postman e arquivos `.http` não aplicam as restrições de CORS do navegador. Para testar o CORS, abra a aplicação em uma página hospedada nessa origem e faça uma requisição com `fetch` para a API; o navegador avaliará os cabeçalhos CORS retornados.

Não há segredos ou senhas reais no arquivo de configuração.

## Testes HTTP

1. Inicie a aplicação.
2. Abra `API de Gestão de Usuários.http` no Visual Studio.
3. Execute o cadastro válido.
4. Copie o GUID retornado para `@idUsuario`.
5. Execute as requisições restantes na ordem indicada.
6. Confirme o envelope, o uso de `snake_case`, a ausência de senha e a propriedade `ativo: false` após a desativação.
7. Execute os cenários de ID inexistente, e-mail duplicado e dados inválidos.

O middleware pode ser evidenciado pelo campo `tempo_da_resposta` nas respostas e pelos registros no Output/console. O Endpoint Filter pode ser evidenciado executando o cadastro com campos obrigatórios vazios ou senha menor que oito caracteres.

## OpenAPI

Em ambiente de desenvolvimento, a aplicação disponibiliza o documento OpenAPI pelo recurso configurado em `MapOpenApi`.
