# TEST.md - Validação Funcional

> Build de referência: `dotnet build Projeto-Hotel-Aviao.sln`.

## Execução

- **Data:** 2026-12-30
- **Código testado:** branches locais `fix/TASK-01-ticket-voo-autorizacao`, `fix/TASK-02-protecao-escrita-csrf`, `fix/TASK-03-redirecionamento-cartao` e `fix/TASK-05-aviso-nulidade-perfil`, integradas em uma branch temporária de teste (as branches ainda não foram enviadas ao GitHub; PRs ainda não abertos).
- **Ambiente:** app ASP.NET Core executado de verdade em `http://127.0.0.1:5088` (`dotnet run --no-build --urls ...`), contra um banco MySQL 8 dedicado de testes (`travel_tester`), criado com o schema atual e descartado ao final. Nenhum dado do banco `travel` foi tocado.
- **Massa de teste:** 2 usuários comuns cadastrados via `/Account/Signup`, admin semeado (`admin@gmail.com`), 1 voo inserido no banco de teste, cartões e reservas criados pelos próprios fluxos HTTP.
- **Build:** `0 erro(s), 0 aviso(s)` na integração das 4 branches; cada branch individual compila com 0 erros.
- **Limitação:** não houve inspeção visual em navegador (responsividade/layout); os diffs não alteram Razor, CSS ou JavaScript, apenas controllers. O ramo de `user == null` após `FindByIdAsync` (TASK-05) não é alcançável pelo fluxo normal e foi validado por build + revisão de código.

## Resultado geral

| Task | Branch | Veredito |
|---|---|---|
| TASK-01 | `fix/TASK-01-ticket-voo-autorizacao` | **Aprovado** |
| TASK-02 | `fix/TASK-02-protecao-escrita-csrf` | **Aprovado** |
| TASK-03 | `fix/TASK-03-redirecionamento-cartao` | **Aprovado** |
| TASK-04 | — (backlog, sem código) | Não aplicável |
| TASK-05 | `fix/TASK-05-aviso-nulidade-perfil` | **Aprovado** |

---

## TASK-01 - Restringir acesso ao ticket de voo ao próprio usuário
- **PR / Task:** `fix/TASK-01-ticket-voo-autorizacao`
- **Status:** `Aprovado`
- **Ambiente:** app real em `http://127.0.0.1:5088` + MySQL `travel_tester`

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Dono acessa `/Flights/Ticket?id={reserva}` | 200 exibindo o ticket | 200, conteúdo do voo `TestAir` presente | - | Passou |
| Outro usuário acessa o mesmo id | 302 para `/Account?tab=bookings`, sem dados | 302 para `/Account?tab=bookings`; corpo sem `TestAir`/`TKT` | - | Passou |
| Id inexistente (`999999`) | 302 para `/Account?tab=bookings` | 302 para `/Account?tab=bookings` | - | Passou |
| Id não numérico (`abc`) | 302 para `/Account?tab=bookings` | 302 para `/Account?tab=bookings` | - | Passou |
| Sem id | 302 para `/Account?tab=bookings` | 302 para `/Account?tab=bookings` | - | Passou |
| Regressão: `/Flights/Ticket` logo após reservar (TempData) | 200 com a reserva recém-criada | 200, conteúdo `TestAir` presente | - | Passou |

## TASK-02 - Reforçar autorização e proteção CSRF em ações de escrita
- **PR / Task:** `fix/TASK-02-protecao-escrita-csrf`
- **Status:** `Aprovado`
- **Ambiente:** app real em `http://127.0.0.1:5088` + MySQL `travel_tester`

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Usuário comum reserva voo (`CompletePayment` com token) | 302 `/Flights/Ticket` e reserva criada | 302 `/Flights/Ticket`; ticket acessível | - | Passou |
| Anônimo envia `CompletePayment` com token válido | 302 login, nenhuma reserva criada | 302 `/Account/Login?ReturnUrl=/Flights/CompletePayment`; reservas 1 → 1 | - | Passou |
| Usuário comum envia `Flights/Create` | 302 `AccessDenied`, nenhum voo criado | 302 `/Account/AccessDenied?ReturnUrl=/Flights/Create`; voos 1 → 1 | - | Passou |
| Usuário comum envia `Hotels/Create` | 302 `AccessDenied` | 302 `/Account/AccessDenied?ReturnUrl=/Hotels/Create` | - | Passou |
| Admin envia `Flights/Create` | 302 listagem e voo criado | 302 `/Flights/Listing`; voo `AdminAir` criado | - | Passou |
| `UpdateProfile` sem token CSRF | 400 | 400 | - | Passou |
| `UpdateProfile` com header `RequestVerificationToken` | 200 `{"success":true}` | 200 `{"success":true}`; nome atualizado no banco | - | Passou |
| `DeleteFlightBooking` sem token | 400 | 400 | - | Passou |
| `DeleteStayBooking` sem token | 400 | 400 | - | Passou |
| `DeleteFlightBooking` com token, reserva própria | 200 `success:true` e reserva removida | 200 `{"success":true}`; registro inexistente após exclusão | - | Passou |

## TASK-03 - Impedir redirecionamento aberto no controller de cartões
- **PR / Task:** `fix/TASK-03-redirecionamento-cartao`
- **Status:** `Aprovado`
- **Ambiente:** app real em `http://127.0.0.1:5088` + MySQL `travel_tester`

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| `AddCard` com `returnUrl=https://evil.example/phish` | 302 para `/Account?tab=payments` | 302 `/Account?tab=payments` | - | Passou |
| `AddCard` com `returnUrl=//evil.example/phish` | 302 para `/Account?tab=payments` | 302 `/Account?tab=payments` | - | Passou |
| `AddCard` com `returnUrl=/Account/Index?tab=payments` (local) | 302 para o próprio caminho local | 302 `/Account/Index?tab=payments` | - | Passou |
| Persistência do cartão | salvar só os 4 últimos dígitos | 3 cartões de teste salvos com `LastFourDigits=1111` | - | Passou |
| `DeleteCard` com `returnUrl=https://evil.example/x` | 302 para `/Account?tab=payments` e cartão removido | 302 `/Account?tab=payments`; cartão removido | - | Passou |
| Falha ao salvar cartão | mensagem genérica, sem `ex.Message` | conferido por revisão de código (não foi possível provocar exceção de banco no fluxo) | - | Passou (revisão) |

## TASK-05 - Corrigir aviso de possível referência nula em UpdateProfile
- **PR / Task:** `fix/TASK-05-aviso-nulidade-perfil`
- **Status:** `Aprovado`
- **Ambiente:** build + app real em `http://127.0.0.1:5088` + MySQL `travel_tester`

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| `dotnet build Projeto-Hotel-Aviao.sln` com a correção | 0 erros e 0 avisos | 0 erros, 0 avisos | - | Passou |
| `UpdateProfile` com token (fluxo normal) | 200 e nome atualizado | 200 `{"success":true}`; nome `TesterUpdated` no banco | - | Passou |
| `FindByIdAsync` retornando nulo | JSON `success:false` sem exceção | caminho não alcançável no fluxo normal; validado por revisão de código | - | Passou (revisão) |

## Regressão geral
| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Home anônima | 200 | 200 | - | Passou |
| Página de login | 200 com token antiforgery | 200 com token | - | Passou |
| Cadastro de usuário | 302 `/` | 302 `/` (2 usuários) | - | Passou |
| Listagem de voos autenticada | 200 | 200 | - | Passou |
| Login do admin semeado | 302 `/Admin` | 302 `/Admin` | - | Passou |
| TASK-04 (redefinição de senha) | — | sem código para testar; segue no backlog | - | Não aplicável |
