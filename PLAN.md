# PLAN.md - Backlog e Escopo

> Status possíveis: `A Fazer` | `Em Desenvolvimento` | `Em Teste` | `Em Revisão` | `Aguardando Aprovação` | `Concluído` | `Cancelado`
>
> Padrão de branch (Git Flow): nova funcionalidade `feature/TASK-XX-nome` (de `developer` → `developer`); correção `fix/TASK-XX-nome` (de `developer` → `developer`); versão `release/vX.Y.Z` (de `developer` → `master` e `developer`); urgência `hotfix/vX.Y.Z-nome` (de `master` → `master` e `developer`).

## TASK-01 - Restringir acesso ao ticket de voo ao próprio usuário
- **Status:** `Aguardando Aprovação`
- **Branch:** `fix/TASK-01-ticket-voo-autorizacao` (não integrada)
- **Escopo permitido:** `Controllers/FlightsController.cs`, somente a ação `Ticket`.
- **Fora de escopo:** demais ações e controllers, views, models, migrations e banco de dados.
- **Critérios de aceite:**
  - [x] `Flights/Ticket` só exibe a reserva quando `UserId` ou `UserEmail` pertencem ao usuário autenticado.
  - [x] Reserva de terceiro, id inexistente ou não numérico redireciona para `Account/Index` (aba `bookings`) com mensagem de erro, sem revelar dados da reserva.
  - [x] Removido o fallback que renderizava a view `flight-ticket` a partir de um id de voo.
  - [x] Projeto compila sem erros.
- **Validação:** build ok (0 erros, 0 avisos); comportamento conferido por revisão de diff. Teste em execução não realizado (ambiente sem `appsettings.json`/MySQL).

## TASK-02 - Reforçar autorização e proteção CSRF em ações de escrita
- **Status:** `Aguardando Aprovação`
- **Branch:** `fix/TASK-02-protecao-escrita-csrf` (não integrada)
- **Escopo permitido:** `Controllers/AccountController.cs` (atributos em `UpdateProfile`, `DeleteFlightBooking` e `DeleteStayBooking`), `Controllers/FlightsController.cs` (atributos em `CompletePayment` e `Create`) e `Controllers/HotelsController.cs` (atributo em `Create`).
- **Fora de escopo:** regras de negócio, views, JavaScript, models e rotas.
- **Critérios de aceite:**
  - [x] `Flights/CompletePayment` exige usuário autenticado (`[Authorize]`).
  - [x] `Flights/Create` e `Hotels/Create` exigem papel `Admin` (`[Authorize(Roles = "Admin")]`).
  - [x] `UpdateProfile`, `DeleteFlightBooking` e `DeleteStayBooking` validam o token antiforgery (o `wwwroot/js/Account/account.js` já envia o header `RequestVerificationToken`).
  - [x] Projeto compila sem erros.
- **Validação:** build ok (0 erros, 0 avisos); JS conferido por revisão. Teste em execução não realizado (ambiente sem `appsettings.json`/MySQL).

## TASK-03 - Impedir redirecionamento aberto no controller de cartões
- **Status:** `Aguardando Aprovação`
- **Branch:** `fix/TASK-03-redirecionamento-cartao` (não integrada)
- **Escopo permitido:** `Controllers/CardsController.cs`.
- **Fora de escopo:** views, JavaScript, models, outros controllers e banco de dados.
- **Critérios de aceite:**
  - [x] `AddCard` e `DeleteCard` só redirecionam para `returnUrl` local; qualquer outro valor (externo, vazio ou inválido) redireciona para `Account/Index` (aba `payments`).
  - [x] Falha ao salvar cartão exibe mensagem genérica, sem expor `ex.Message`.
  - [x] Projeto compila sem erros.
- **Validação:** build ok (0 erros, 0 avisos); comportamento conferido por revisão de diff. Teste em execução não realizado (ambiente sem `appsettings.json`/MySQL).

## TASK-04 - Fluxo de redefinição de senha inseguro
- **Status:** `A Fazer` (backlog — não executar sem aprovação)
- **Branch:** `fix/TASK-04-redefinicao-senha` (a criar)
- **Escopo permitido:** `Controllers/AccountController.cs` (`ForgotPassword` e `SetPassword`), views correspondentes e configuração de envio de e-mail.
- **Fora de escopo:** login, cadastro, perfil e demais controllers.
- **Critérios de aceite:**
  - [ ] Redefinição de senha só é concluída com token válido enviado ao e-mail do usuário.
  - [ ] Resposta de `ForgotPassword` não revela se o e-mail está cadastrado (sem enumeração de contas).
  - [ ] É impossível definir nova senha informando apenas o e-mail, sem posse do token.
  - [ ] Projeto compila sem erros.

## TASK-05 - Corrigir aviso de possível referência nula em UpdateProfile
- **Status:** `Aguardando Aprovação`
- **Branch:** `fix/TASK-05-aviso-nulidade-perfil` (não integrada)
- **Escopo permitido:** `Controllers/AccountController.cs`, somente a ação `UpdateProfile`.
- **Fora de escopo:** demais ações e controllers, views, JavaScript, models e banco de dados.
- **Critérios de aceite:**
  - [x] Após recarregar o usuário com `FindByIdAsync`, o retorno nulo é tratado antes de acessar `user.Email`.
  - [x] Em caso de usuário não encontrado, a ação retorna JSON `{ success = false }` sem lançar exceção.
  - [x] `dotnet build Projeto-Hotel-Aviao.sln` termina com 0 erros e 0 avisos.
- **Validação:** build ok (0 erros, 0 avisos); código conferido por revisão.

## TASK-06 - Atualizar dependências transitivas com vulnerabilidades conhecidas
- **Status:** `A Fazer` (backlog)
- **Branch:** `fix/TASK-06-dependencias-vulneraveis` (a criar)
- **Escopo permitido:** `Projeto-Hotel-Aviao.csproj` (remover/atualizar pacotes) e ajustes mínimos de compatibilidade estritamente necessários.
- **Fora de escopo:** controllers, views, models, migrations e banco de dados.
- **Critérios de aceite:**
  - [ ] `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive` não aponta pacotes vulneráveis.
  - [ ] `dotnet build Projeto-Hotel-Aviao.sln` termina com 0 erros e 0 avisos.
  - [ ] Fluxos principais (login, listagem de voos, reserva) continuam funcionando em teste de fumaça.
- **Origem:** achado da auditoria de segurança registrada em `SECURITY.md` (MySqlConnector 2.4.0, SQLitePCLRaw.lib.e_sqlite3 2.1.6, System.Net.Http 4.3.0, System.Security.Cryptography.Xml 4.5.0, System.Text.RegularExpressions 4.3.0).

<!--
Modelo de task - copie e preencha:

## TASK-XX - [Título da tarefa]
- **Status:** `A Fazer`
- **Branch:** `feature/TASK-XX-nome-curto`
- **Escopo permitido:** [liste exatamente o que pode ser criado/alterado]
- **Fora de escopo:** [o que NÃO deve ser mexido]
- **Critérios de aceite:**
  - [ ] Critério 1
  - [ ] Critério 2
-->
