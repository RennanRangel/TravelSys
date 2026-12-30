# PLAN.md - Backlog e Escopo

> Status possíveis: `A Fazer` | `Em Desenvolvimento` | `Em Teste` | `Em Revisão` | `Aguardando Aprovação` | `Concluído` | `Cancelado`
>
> Padrão de branch (Git Flow): nova funcionalidade `feature/TASK-XX-nome` (de `developer` → `developer`); correção `fix/TASK-XX-nome` (de `developer` → `developer`); versão `release/vX.Y.Z` (de `developer` → `master` e `developer`); urgência `hotfix/vX.Y.Z-nome` (de `master` → `master` e `developer`).

## TASK-01 - Restringir acesso ao ticket de voo ao próprio usuário
- **Status:** `A Fazer`
- **Branch:** `fix/TASK-01-ticket-voo-autorizacao`
- **Escopo permitido:** `Controllers/FlightsController.cs`, somente a ação `Ticket`.
- **Fora de escopo:** demais ações e controllers, views, models, migrations e banco de dados.
- **Critérios de aceite:**
  - [ ] `Flights/Ticket` só exibe a reserva quando `UserId` ou `UserEmail` pertencem ao usuário autenticado.
  - [ ] Reserva de terceiro, id inexistente ou não numérico redireciona para `Account/Index` (aba `bookings`) com mensagem de erro, sem revelar dados da reserva.
  - [ ] Removido o fallback que renderizava a view `flight-ticket` a partir de um id de voo.
  - [ ] Projeto compila sem erros.

## TASK-02 - Reforçar autorização e proteção CSRF em ações de escrita
- **Status:** `A Fazer`
- **Branch:** `fix/TASK-02-protecao-escrita-csrf`
- **Escopo permitido:** `Controllers/AccountController.cs` (atributos em `UpdateProfile`, `DeleteFlightBooking` e `DeleteStayBooking`), `Controllers/FlightsController.cs` (atributos em `CompletePayment` e `Create`) e `Controllers/HotelsController.cs` (atributo em `Create`).
- **Fora de escopo:** regras de negócio, views, JavaScript, models e rotas.
- **Critérios de aceite:**
  - [ ] `Flights/CompletePayment` exige usuário autenticado (`[Authorize]`).
  - [ ] `Flights/Create` e `Hotels/Create` exigem papel `Admin` (`[Authorize(Roles = "Admin")]`).
  - [ ] `UpdateProfile`, `DeleteFlightBooking` e `DeleteStayBooking` validam o token antiforgery (o `wwwroot/js/Account/account.js` já envia o header `RequestVerificationToken`).
  - [ ] Projeto compila sem erros.

## TASK-03 - Impedir redirecionamento aberto no controller de cartões
- **Status:** `A Fazer`
- **Branch:** `fix/TASK-03-redirecionamento-cartao`
- **Escopo permitido:** `Controllers/CardsController.cs`.
- **Fora de escopo:** views, JavaScript, models, outros controllers e banco de dados.
- **Critérios de aceite:**
  - [ ] `AddCard` e `DeleteCard` só redirecionam para `returnUrl` local; qualquer outro valor (externo, vazio ou inválido) redireciona para `Account/Index` (aba `payments`).
  - [ ] Falha ao salvar cartão exibe mensagem genérica, sem expor `ex.Message`.
  - [ ] Projeto compila sem erros.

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
