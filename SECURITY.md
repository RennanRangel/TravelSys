# SECURITY.md - Auditoria de Segurança

## Escopo da auditoria
- Diffs das branches `fix/TASK-01-ticket-voo-autorizacao`, `fix/TASK-02-protecao-escrita-csrf`, `fix/TASK-03-redirecionamento-cartao`, `fix/TASK-05-aviso-nulidade-perfil` e `fix/TASK-07-seed-sem-credenciais-padrao` contra `developer`.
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

### TASK-07 - Remoção de credenciais padrão do seed
- **PR / Task:** `fix/TASK-07-seed-sem-credenciais-padrao` (PR #6)
- **Status:** `Liberado`
- **Achados:** nenhum bloqueio introduzido pelo diff. Os fallbacks `admin@gmail.com`/`12345678` e `admin2@gmail.com`/`12345678` foram removidos de `Data/DbInitializer.cs`; sem configuração não há criação de administrador; o segundo admin exige e-mail e senha juntos; as credenciais vêm de provedores de configuração (user-secrets em Development ou variáveis de ambiente), não versionados. Os logs exibem apenas o e-mail do admin criado, nunca a senha. O `README.md` contém apenas placeholders, sem segredos reais. A remoção dos `UPDATE`/`INSERT` manuais que referenciavam `admin@gmail.com` no reparo de schema também elimina a recriação automática dessa conta.
- **Riscos residuais (fora do diff):**
  - Bancos já existentes podem conter as contas `admin@gmail.com` e/ou `admin2@gmail.com` criadas por versões anteriores com a senha conhecida `12345678`; a TASK-07 não as remove nem troca a senha. Registrado como **TASK-18** (crítica, operacional, exige aprovação e backup antes de executar).
  - `AdminController` (`AtualizarAdmin`, `ExcluirUsuario`), `GestaoUsuarios.cshtml` e `auth.js` mantêm `admin@gmail.com` fixo como Admin Master. É falha funcional (não é escalada de privilégio: não concede acesso a quem não é admin), registrada como **TASK-17**.

## Achados gerais (pré-existentes, fora dos diffs)

| Severidade | Arquivo/Trecho | Risco | Correção recomendada |
|---|---|---|---|
| Crítica | Bancos já existentes (`AspNetUsers`) | Contas `admin@gmail.com` e/ou `admin2@gmail.com` criadas por versões anteriores com senha conhecida `12345678` continuam válidas após a TASK-07 | **TASK-18**: verificar e trocar senha ou remover as contas, conforme aprovação do usuário |
| Média | `Controllers/AdminController.cs`, `Views/Admin/GestaoUsuarios.cshtml`, `wwwroot/js/Account/auth.js` | Admin Master fixo em `admin@gmail.com`; admin configurado não gerencia outros administradores | **TASK-17**: usar `Authentication:AdminEmail` ou claim/permissão equivalente |
| Crítica | `Controllers/AccountController.cs` (`ForgotPassword`/`SetPassword`) | Qualquer pessoa define nova senha de uma conta informando apenas o e-mail; também revela se o e-mail existe | Já registrado como **TASK-04** no `PLAN.md` (backlog). Implementar token válido enviado por e-mail e resposta neutra no `ForgotPassword`; não executar sem aprovação |
| Alta | Dependência transitiva `SQLitePCLRaw.lib.e_sqlite3` 2.1.6 | Advisory GHSA-2m69-gcr7-jv3q (High) | Remover o pacote `Microsoft.EntityFrameworkCore.Sqlite` se não usado ou atualizar dependências; abrir task dedicada (**TASK-06**) |
| Alta | Dependências transitivas `System.Net.Http` 4.3.0 e `System.Text.RegularExpressions` 4.3.0 | Advisory GHSA-7jgj-8wvc-jh57 e GHSA-cmhx-cq75-c4mj (High) | Atualizar `Microsoft.AspNetCore.Authentication.Cookies` 2.2.0 (ou removê-lo se não usado) e revisar transitivas; **TASK-06** |
| Moderada | Dependência transitiva `MySqlConnector` 2.4.0 | Advisory GHSA-473q-m89c-ghf8 (Moderate) | Atualizar Pomelo/MySqlConnector para versão corrigida; **TASK-06** |
| Moderada | Dependência transitiva `System.Security.Cryptography.Xml` 4.5.0 | Advisory GHSA-vh55-786g-wjwj (Moderate) | Atualizar o pacote raiz que a traz; **TASK-06** |
| Baixa | `Controllers/CardsController.cs` (pré-existente) | Número completo do cartão trafega no POST do formulário, sem validação de Luhn/expiração; apenas os 4 últimos dígitos são persistidos | Tokenização via gateway de pagamento em produção; validar formato/expiração |
| Baixa | `Controllers/FlightsController.cs` / `HotelsController.cs` (GET `Create`) | Formulários de criação acessíveis a anônimos; POST já protegido por papel Admin | Exigir `[Authorize(Roles = "Admin")]` também nos GETs, se desejado |

## Dependências
- Nenhum pacote foi adicionado ou alterado pelos diffs (TASK-01, 02, 03, 05 e 07); as vulnerabilidades acima já existem na `developer`.
- Não há `package.json` (projeto .NET), portanto não há auditoria npm aplicável.

## Segredos
- Nenhum segredo, credencial, token ou string de conexão encontrado nos diffs.
- Os testes usaram banco MySQL temporário `travel_tester`, descartado ao final, sem tocar no banco de produção/desenvolvimento do projeto.

## Parecer geral
- **Status:** `Liberado` para TASK-01, TASK-02, TASK-03, TASK-05 e TASK-07 — nenhum bloqueio introduzido ou não resolvido nos diffs.
- **Ressalvas registradas:** TASK-04 (crítica, backlog), TASK-06 (atualização de dependências vulneráveis, backlog), TASK-17 (Admin Master fixo, alta, funcional) e TASK-18 (contas padrão já existentes em bancos reais, crítica, operacional) devem ser priorizadas após a decisão do usuário.
- A TASK-07 está com PR #6 aberto e aguarda aprovação do usuário para integração.

## TASK-12 - Handlers de exceção e HTTPS por ambiente
- **PR / Task:** `fix/TASK-12-erros-e-https-por-ambiente` (PR #7).
- **Arquivos revisados:** `Program.cs`.
- **Achados:**
  - Nenhum novo. A remoção da página detalhada em Production elimina vazamento de stack trace/SQL em respostas 500.
  - `UseHsts` sem `AddHsts` explícito usa os padrões do framework (max-age 30 dias, sem subdomínios, sem preload) - adequado para o escopo.
- **Veredito:** `Liberado`.

## TASK-13 - Validar datas de viagem e hospedagem
- **PR / Task:** `fix/TASK-13-validacao-datas-reservas` (PR #8).
- **Arquivos revisados:** `Controllers/FlightsController.cs`, `Controllers/HotelsController.cs`.
- **Achados:**
  - Validação de datas agora ocorre no servidor (antes só no HTML `min`/JS ou ausente), bloqueando reservas com datas passadas/invertidas via requisição direta.
  - A validação usa `DateTime.Today` (horário local do servidor), consistente com o restante do app.
  - Nenhum novo achado de segurança.
- **Veredito:** `Liberado`.

## TASK-15 - Validar dados do cartão antes de salvar
- **PR / Task:** `fix/TASK-15-validacao-cartao`.
- **Arquivos revisados:** `Controllers/CardsController.cs`.
- **Achados:**
  - Validação server-side de formato/Luhn/validade/bandeira antes de gravar; número completo nunca persistido (só últimos 4).
  - Nenhum dado sensível novo trafegado; CVC continua não recebido.
- **Veredito:** `Liberado`.

## TASK-11 - Endurecer autenticação: lockout e política de senha
- **PR / Task:** `fix/TASK-11-lockout-politica-senha`.
- **Arquivos revisados:** `Program.cs`, `Controllers/AccountController.cs` (`Login`).
- **Achados:**
  - Força bruta online mitigada: 5 falhas -> lockout de 5 minutos, também no caminho BCrypt legado; contador zerado em sucesso.
  - Mensagem única para falhas, lockout e e-mail inexistente (sem enumeração de contas).
  - Senhas fracas antigas continuam válidas para login (política vale para criação/troca), conforme comportamento padrão do Identity.
- **Veredito:** `Liberado`.

## TASK-10 - Remover alteração de schema em ações GET
- **PR / Task:** `fix/TASK-10-migrations-sem-ddl-em-get`.
- **Arquivos revisados:** `Controllers/AdminController.cs`, `Data/DbInitializer.cs`.
- **Achados:**
  - GETs não alteram mais schema (elimina mutação de estado via GET e superfície de DDL executável por admin via simples navegação).
  - DDL restante fica restrito ao startup (`DbInitializer`) com `IF NOT EXISTS`/checagem de colunas — comportamento pré-existente mantido.
- **Veredito:** `Liberado`.

## TASK-17 - Remover hardcode de `admin@gmail.com` como Admin Master
- **PR / Task:** `fix/TASK-17-admin-master-configuravel`.
- **Arquivos revisados:** `Controllers/AdminController.cs`, `Views/Admin/GestaoUsuarios.cshtml`, `wwwroot/js/Account/auth.js` (removido).
- **Achados:**
  - Elimina a conta fixa conhecida como única com poder de editar/excluir admins; sem configuração, o papel Master fica vazio (fail-closed).
  - Comparação case-insensitive de e-mail; proteção contra autoexclusão mantida no servidor (não só na view).
- **Veredito:** `Liberado`.

## TASK-08 - Antiforgery no AdminController e JS admin
- **PR / Task:** `fix/TASK-08-antiforgery-admin`.
- **Arquivos revisados:** `Controllers/AdminController.cs`, `wwwroot/js/Admin/*.js`, views de gestão citadas.
- **Achados:**
  - CSRF nos POSTs administrativos eliminado: endpoints JSON e de formulário agora exigem token (400 sem token, confirmado em execução).
  - Nenhum outro `fetch`/AJAX POST no JS admin ficou sem token (grep completo em `wwwroot/js/Admin`).
- **Veredito:** `Liberado`.
