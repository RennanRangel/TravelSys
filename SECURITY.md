# SECURITY.md - Auditoria de Segurança

## Escopo da auditoria
- Diffs das branches `fix/TASK-01-ticket-voo-autorizacao`, `fix/TASK-02-protecao-escrita-csrf`, `fix/TASK-03-redirecionamento-cartao` e `fix/TASK-05-aviso-nulidade-perfil` contra `developer`.
- Dependências do projeto (`Projeto-Hotel-Aviao.csproj`; o projeto não possui `package.json`/npm). Verificação com `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive`.
- Segredos expostos nos diffs.

## Parecer por task

### TASK-01 - Ticket de voo
- **PR / Task:** `fix/TASK-01-ticket-voo-autorizacao`
- **Status:** `Liberado`
- **Achados:** nenhum. O IDOR foi corrigido: a consulta passa a filtrar por `UserId`/`UserEmail` do usuário autenticado (com checagem de nulo), a reserva de terceiros não é carregada nem renderizada e o fallback que expunha dados por id de voo foi removido. Nenhum segredo ou dado sensível adicionado.

### TASK-02 - Autorização e CSRF
- **PR / Task:** `fix/TASK-02-protecao-escrita-csrf`
- **Status:** `Liberado`
- **Achados:** nenhum. Atributos `[Authorize]`, `[Authorize(Roles = "Admin")]` e `[ValidateAntiForgeryToken]` reduzem superfície de ataque; o JS existente já envia o token via header. Nenhuma entrada de usuário nova, nenhum segredo, nenhuma alteração de dependência.

### TASK-03 - Redirecionamento no controller de cartões
- **PR / Task:** `fix/TASK-03-redirecionamento-cartao`
- **Status:** `Liberado`
- **Achados:** nenhum. Open redirect fechado com `Url.IsLocalUrl`; mensagem de erro genérica evita vazamento de detalhes internos do banco. Nenhum segredo ou dado de cartão novo persistido (continua salvando apenas os 4 últimos dígitos).

### TASK-05 - Nulidade em UpdateProfile
- **PR / Task:** `fix/TASK-05-aviso-nulidade-perfil`
- **Status:** `Liberado`
- **Achados:** nenhum. Checagem de nulo evita `NullReferenceException` (e possível exposição de stack trace em ambiente de desenvolvimento) após recarga do usuário.

## Achados gerais (pré-existentes, fora dos diffs)

| Severidade | Arquivo/Trecho | Risco | Correção recomendada |
|---|---|---|---|
| Crítica | `Controllers/AccountController.cs` (`ForgotPassword`/`SetPassword`) | Qualquer pessoa define nova senha de uma conta informando apenas o e-mail; também revela se o e-mail existe | Já registrado como **TASK-04** no `PLAN.md` (backlog). Implementar token válido enviado por e-mail e resposta neutra no `ForgotPassword`; não executar sem aprovação |
| Alta | Dependência transitiva `SQLitePCLRaw.lib.e_sqlite3` 2.1.6 | Advisory GHSA-2m69-gcr7-jv3q (High) | Remover o pacote `Microsoft.EntityFrameworkCore.Sqlite` se não usado ou atualizar dependências; abrir task dedicada (**TASK-06**) |
| Alta | Dependências transitivas `System.Net.Http` 4.3.0 e `System.Text.RegularExpressions` 4.3.0 | Advisory GHSA-7jgj-8wvc-jh57 e GHSA-cmhx-cq75-c4mj (High) | Atualizar `Microsoft.AspNetCore.Authentication.Cookies` 2.2.0 (ou removê-lo se não usado) e revisar transitivas; **TASK-06** |
| Moderada | Dependência transitiva `MySqlConnector` 2.4.0 | Advisory GHSA-473q-m89c-ghf8 (Moderate) | Atualizar Pomelo/MySqlConnector para versão corrigida; **TASK-06** |
| Moderada | Dependência transitiva `System.Security.Cryptography.Xml` 4.5.0 | Advisory GHSA-vh55-786g-wjwj (Moderate) | Atualizar o pacote raiz que a traz; **TASK-06** |
| Baixa | `Controllers/CardsController.cs` (pré-existente) | Número completo do cartão trafega no POST do formulário, sem validação de Luhn/expiração; apenas os 4 últimos dígitos são persistidos | Tokenização via gateway de pagamento em produção; validar formato/expiração |
| Baixa | `Controllers/FlightsController.cs` / `HotelsController.cs` (GET `Create`) | Formulários de criação acessíveis a anônimos; POST já protegido por papel Admin | Exigir `[Authorize(Roles = "Admin")]` também nos GETs, se desejado |

## Dependências
- Nenhum pacote foi adicionado ou alterado pelos diffs; as vulnerabilidades acima já existem na `developer`.
- Não há `package.json` (projeto .NET), portanto não há auditoria npm aplicável.

## Segredos
- Nenhum segredo, credencial, token ou string de conexão encontrado nos diffs.
- Os testes usaram banco MySQL temporário `travel_tester`, descartado ao final, sem tocar no banco de produção/desenvolvimento do projeto.

## Parecer geral
- **Status:** `Liberado` para TASK-01, TASK-02, TASK-03 e TASK-05 — nenhum bloqueio introduzido ou não resolvido nos diffs.
- **Ressalvas registradas:** TASK-04 (crítica, backlog) e TASK-06 (atualização de dependências vulneráveis, backlog) devem ser priorizadas após a decisão do usuário.
