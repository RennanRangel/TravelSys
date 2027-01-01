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
| TASK-07 | `fix/TASK-07-seed-sem-credenciais-padrao` | **Aprovado** (ver seção "Ciclo TASK-07" ao final) |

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

---

## Ciclo TASK-07 - Remover credenciais padrão do seed de administradores

- **Data:** 2026-12-30
- **PR / Task:** `fix/TASK-07-seed-sem-credenciais-padrao` (PR #6)
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-07-seed-sem-credenciais-padrao` (commit `7bd02dd`, base `developer` em `2bea72f`); diff restrito a `Data/DbInitializer.cs` e `README.md`.
- **Ambiente:** app ASP.NET Core executado de verdade em `http://127.0.0.1:5089` (`dotnet run --no-build --urls ...`) contra o MySQL 8 dedicado de testes `travel_tester`, recriado com `EnsureDeleted/EnsureCreated` nos cenários A e D e descartado ao final. O banco `travel` não foi tocado.
- **Build:** `dotnet build Projeto-Hotel-Aviao.sln` com `0 erro(s), 0 aviso(s)`.
- **Configuração usada nos testes:** credenciais apenas por variáveis de ambiente (`Authentication__AdminEmail`, `Authentication__AdminPassword`, `Authentication__Admin2Email`, `Authentication__Admin2Password`), com valores fictícios de teste.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| A. Banco novo, sem nenhuma configuração `Authentication:Admin*` | app sobe, registra aviso, não cria usuário/admin | home 200, login 200; log `>>> DB SEED: Administrador inicial não criado. Configure Authentication:AdminEmail e Authentication:AdminPassword via user-secrets ou variáveis de ambiente.`; usuários 0; admins 0 | - | Passou |
| A. Login com credenciais antigas `admin@gmail.com`/`12345678` e `admin@gmail.com`/`admin123` | não autenticar | 200 (permanece no login) nos dois | - | Passou |
| B. `AdminEmail` + `AdminPassword` configurados (banco sem usuários) | 1 admin criado com papel `Admin` | log `Admin user created: admin.teste@example.com`; 1 usuário; 1 vínculo com papel `Admin` | - | Passou |
| B. Login do admin configurado | 302 para `/Admin` | 302 `Location: /Admin`; `GET /Admin` 200; `GET /Admin/GestaoUsuarios` 200 | - | Passou |
| B. Login com `admin@gmail.com`/`12345678` e com senha errada | não autenticar | 200 (sem redirect) nos dois | - | Passou |
| B. `Admin2Email` informado sem `Admin2Password` | segundo admin ignorado com aviso | log `>>> DB SEED: Segundo administrador ignorado. Informe Authentication:Admin2Email e Authentication:Admin2Password juntos.`; total permanece 1 usuário | - | Passou |
| C. Reinício sem configuração, banco já contendo 1 admin | não cria admin novo nem duplica; mantém o existente | log de aviso; 1 usuário; 1 papel `Admin`; login do admin configurado 302 `/Admin` | - | Passou |
| D. Banco novo com `AdminEmail`/`AdminPassword` e `Admin2Email`/`Admin2Password` completos | 2 admins criados e ambos logam | logs `Admin user created: admin1.teste@example.com` e `Admin2 user created: admin2.teste@example.com`; 2 usuários; 2 papéis `Admin`; ambos login 302 `/Admin` | - | Passou |
| Código: fallbacks `admin@gmail.com`/`12345678` e `admin2@gmail.com`/`12345678` | removidos do seed | conferido no diff: `Data/DbInitializer.cs` não contém esses valores; também removidos os `UPDATE`/`INSERT` manuais que referenciavam `admin@gmail.com` | - | Passou |
| README: instruções de configuração segura | documenta `user-secrets`/variáveis de ambiente e ausência de admin padrão | seção "4. Configure o administrador inicial (opcional)" e "Credenciais de Acesso" atualizadas; apenas placeholders, sem segredos reais | - | Passou |

### Limitações e observações
- A validação do README foi por revisão de texto; o comando `dotnet user-secrets init` não foi executado nesta rodada (não altera o repositório).
- Fora do escopo (registrado no `PLAN.md`): com o admin configurado, as ações de Admin Master em `AdminController` (`AtualizarAdmin`, `ExcluirUsuario`) e a view `GestaoUsuarios` continuam presas ao e-mail fixo `admin@gmail.com` — **TASK-17**. A conta `admin@gmail.com` deixou de ser criada pelo seed, então esses botões não aparecem e as ações retornam "Apenas o Admin Master...".
- Fora do escopo: o seed novo não remove contas `admin@gmail.com`/`admin2@gmail.com` já existentes em bancos antigos — **TASK-18** (operacional, exige aprovação).
- `wwwroot/js/Account/auth.js` não é carregado por nenhuma view atual; a função `isAdmin()` também compara com `admin@gmail.com` (TASK-17).

## Ciclo TASK-12 - Handlers de exceção e HTTPS por ambiente
- **PR / Task:** `fix/TASK-12-erros-e-https-por-ambiente` (PR #7)
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-12-erros-e-https-por-ambiente` (commit `c4cee36`, base `developer` em `04c7d72`); diff restrito a `Program.cs`.
- **Ambiente:** app ASP.NET Core real em `http://127.0.0.1:5091` (Production) e `http://127.0.0.1:5092` (Development) via `dotnet run --no-build`, contra o MySQL 8 de testes `travel_tester` (recriado com `EnsureDeleted/EnsureCreated` e descartado ao final). O banco `travel` não foi tocado.
- **Build:** `dotnet build Projeto-Hotel-Aviao.sln` com `0 erro(s), 0 aviso(s)`.
- **Gatilho de exceção:** `GET /Flights/Listing?pageNumber=-5` (parâmetro negativo gera erro no MySQL/Pomelo), após cadastro de usuário de teste.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Production: login e cadastro de usuário | app funcional | `/Account/Login` 200; signup 302 `/` | - | Passou |
| Production: exceção não tratada | 500 com página de erro amigável, sem detalhes técnicos | status 500; corpo contém `An error occurred while processing your request`; não contém `MySqlConnector`, erro SQL nem `Stack Trace` | - | Passou |
| Production: `UseHsts`/`UseHttpsRedirection` fora de Development | pipeline de produção com HSTS + redirect | `UseHttpsRedirection` ativo: log `Failed to determine the https port for redirect.` (teste HTTP sem porta HTTPS configurada); `UseHsts` presente no mesmo bloco fora de Development (revisão de código) | - | Passou |
| Production: página detalhada de desenvolvedor | ausente | nenhuma ocorrência de `DeveloperExceptionPage` no log | - | Passou |
| Development: mesma exceção | página detalhada do desenvolvedor | status 500 com detalhes técnicos (`MySqlConnector`/SQL) no corpo | - | Passou |
| Development: sem redirecionamento HTTPS forçado | sem aviso de porta HTTPS | nenhum aviso `Failed to determine the https port` no log | - | Passou |
| Código: `Program.cs` | `UseDeveloperExceptionPage` só em Development | `if (app.Environment.IsDevelopment())` para exception page; `else` com `UseExceptionHandler("/Home/Error")`, `UseHsts()` e `UseHttpsRedirection()` | - | Passou |

### Limitações e observações
- O teste foi HTTP (sem certificado); o redirecionamento efetivo para HTTPS não foi exercitado, apenas a presença/atividade do middleware.
- O teste em Development não repetiu o cenário com `UseHsts` (não se aplica).

## Ciclo TASK-13 - Validar datas de viagem e hospedagem
- **PR / Task:** `fix/TASK-13-validacao-datas-reservas` (PR #8)
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-13-validacao-datas-reservas` (commit `0898b73`, base `developer` em `e4c08ba`); diff restrito a `Controllers/FlightsController.cs` e `Controllers/HotelsController.cs`.
- **Ambiente:** app ASP.NET Core real em `http://127.0.0.1:5093` (`Development`) contra o MySQL 8 de testes `travel_tester` (recriado com `EnsureDeleted/EnsureCreated` e descartado ao final). O banco `travel` não foi tocado. Voo, hotel e cartão de teste inseridos apenas no banco de testes; usuário cadastrado via `/Account/Signup` e autenticado via `/Account/Login`.
- **Build:** `dotnet build Projeto-Hotel-Aviao.sln` com `0 erro(s), 0 aviso(s)`.
- **Datas usadas:** passado = hoje-2 dias; futuro = hoje+10 e hoje+15 dias.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Voo `Booking` GET com ida no passado | 302 para listagem, mensagem clara, sem renderizar reserva | 302 `/Flights/Listing`; mensagem "A data de ida não pode ser anterior a hoje." visível na listagem | - | Passou |
| Voo `Booking` GET com volta anterior à ida | 302 com mensagem clara | 302 `/Flights/Listing`; mensagem "A data de volta não pode ser anterior à data de ida." visível | - | Passou |
| Voo `Booking` GET com datas válidas | 200 | 200 | - | Passou |
| Voo `Payment` GET com ida no passado / volta anterior à ida | 302 para listagem, sem tela de pagamento | 302 `/Flights/Listing` com mensagem visível nos dois casos | - | Passou |
| Voo `Payment` GET com datas válidas | 200 | 200 | - | Passou |
| Voo `CompletePayment` POST com ida no passado | sem criar reserva, 302 para listagem com mensagem | 302 `/Flights/Listing`; `Bookings` 0 -> 0; mensagem visível | - | Passou |
| Voo `CompletePayment` POST com volta anterior à ida | sem criar reserva, mensagem clara | 302 `/Flights/Listing`; `Bookings` 0; mensagem de volta visível | - | Passou |
| Voo `CompletePayment` POST com datas válidas | reserva criada e 302 para `Ticket` | 302 `/Flights/Ticket`; 1 reserva com `TravelDate` = data futura informada | - | Passou |
| Hotel `Booking` GET com check-in no passado | rejeitar com mensagem clara, sem tela de reserva | 302 `/Hotels/Payment/1?guests=1` (sem repassar datas); mensagem de entrada anterior a hoje visível no alerta | - | Passou |
| Hotel `Booking` GET com check-out = check-in | rejeitar com mensagem clara | 302 `/Hotels/Payment/1?guests=1`; mensagem de saída posterior à entrada visível | - | Passou |
| Hotel `Booking` GET com datas válidas | 200 | 200 | - | Passou |
| Hotel `Payment` GET com check-in no passado / check-out anterior ao check-in | rejeitar com mensagem clara, sem tela de pagamento com dados inválidos | 302 `/Hotels/Payment/1?guests=1` (sem datas); mensagem visível nos dois casos | - | Passou |
| Hotel `Payment` GET com datas válidas | 200 | 200 | - | Passou |
| Hotel `CompletePayment` POST com check-in no passado | sem criar reserva, mensagem clara | 302 `/Hotels/Payment/1?...` sem datas; `HotelBookings` 0 -> 0; mensagem visível | - | Passou |
| Hotel `CompletePayment` POST com check-out = check-in | sem criar reserva, mensagem clara | 302 sem datas; `HotelBookings` 0; mensagem visível | - | Passou |
| Hotel `CompletePayment` POST com datas válidas | reserva criada com noites corretas e 302 para `Ticket` | 302 `/Hotels/Ticket`; 1 reserva `2027-01-09` a `2027-01-14`, 5 noites | - | Passou |

### Limitações e observações
- `Views/Hotels/hotel-booking.cshtml` e `Views/Hotels/Listing.cshtml` não renderizam `TempData["Error"]` (comportamento pré-existente). Como a TASK-13 tem views fora de escopo, as rejeições de hotel redirecionam para `Payment` **sem** as datas inválidas, onde o alerta é exibido. Registrado como **TASK-19** no `PLAN.md` (exibir erro também nas telas de reserva/listagem de hotéis).
- A validação de disponibilidade/calendário do voo (`FlightOperatesOn`) não foi alterada.

## Ciclo TASK-15 - Validar dados do cartão antes de salvar
- **PR / Task:** `fix/TASK-15-validacao-cartao`
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-15-validacao-cartao` (base `developer`); diff restrito a `Controllers/CardsController.cs`.
- **Ambiente:** app real em `http://127.0.0.1:5094` (`Development`) contra `travel_tester` (recriado e descartado). Usuário de teste criado via signup/login; cartões enviados via POST `/Cards/AddCard` com token antiforgery.
- **Build:** `0 erro(s), 0 aviso(s)`.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Visa válido `4242 4242 4242 4242`, validade `12/30` | grava só últimos 4 + bandeira | `4242\|Visa\|12/30` | - | Passou |
| Mastercard `5105105105105100` | grava Mastercard | `5100\|Mastercard\|01/2031` | - | Passou |
| Mastercard faixa 2221-2720 (`2223...`, Luhn ok) | grava Mastercard | `0007\|Mastercard\|04/30` | - | Passou |
| Amex `378282246310005` | grava Amex | `0005\|Amex\|02/29` | - | Passou |
| Elo BIN `457631...` (Luhn ok) | grava Elo (não Visa) | `0009\|Elo\|03/30` | - | Passou |
| Luhn inválido | rejeita, nada gravado | total permaneceu 5 ao final; nenhum registro do número | - | Passou |
| Número curto (12 dígitos) | rejeita | não gravado | - | Passou |
| Número com letras | rejeita | não gravado | - | Passou |
| Validade expirada `01/20` | rejeita | não gravado | - | Passou |
| Validade mês `13/30` | rejeita | não gravado | - | Passou |
| Validade formato `2030-12` | rejeita | não gravado | - | Passou |
| Bandeira desconhecida (prefixo 9, Luhn ok) | rejeita em vez de assumir Visa | não gravado | - | Passou |
| Titular vazio | rejeita | não gravado | - | Passou |
| Total gravado | exatamente os 5 válidos | `COUNT(*)=5` | - | Passou |

### Limitações e observações
- A lista de BINs Elo é a de prefixos públicos conhecidos; BINs novos não cobertos retornam erro (comportamento seguro).
- Validação de feedback nos JS (`account.js` etc.) não foi alterada: a rejeição no servidor já exibe `TempData["Error"]` nos fluxos atuais.

## Ciclo TASK-11 - Endurecer autenticação: lockout e política de senha
- **PR / Task:** `fix/TASK-11-lockout-politica-senha`
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-11-lockout-politica-senha` (base `developer`); diff em `Program.cs` e `Controllers/AccountController.cs` (somente `Login`).
- **Ambiente:** app real `http://127.0.0.1:5095` (`Development`) + `travel_tester` (recriado/descartado). Fim do lockout simulado no banco de testes (`LockoutEnd` no passado) para não esperar 5 minutos.
- **Build:** `0 erro(s), 0 aviso(s)`.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Signup senha curta `abc123` | rejeitar (mín. 8) | 200 com erro "at least 8 characters"; usuário não criado | - | Passou |
| Signup sem número `abcdefgh` | rejeitar | 200 com erro "at least one digit" | - | Passou |
| Signup sem letra `12345678` | rejeitar | 200 com erro "at least one lowercase" | - | Passou |
| Signup senha válida `Senha@123` | criar e logar | 302 `/`; somente 1 usuário `@example.com` criado | - | Passou |
| Falhas de login 1-4 | contador incrementa, sem lockout | `AccessFailedCount` 1..4, `LockoutEnd` null | - | Passou |
| 5ª falha | bloqueia 5 min | contador zera e `LockoutEnd` = +5 min | - | Passou |
| 6ª tentativa com senha correta durante lockout | bloqueia, mensagem genérica | 200 com mensagem "temporarily locked..." | - | Passou |
| Após expirar lockout (simulado) | login válido volta | 302 `/` | - | Passou |
| 4 falhas + login válido (2º usuário) | zera contador | `count=4` -> login 302 -> `count=0` | - | Passou |
| Login com e-mail inexistente | mesma mensagem genérica, sem revelar existência | 200 com a mesma mensagem de bloqueio/falha | - | Passou |

### Limitações e observações
- O tempo real de 5 minutos foi simulado movendo `LockoutEnd` no banco de testes; o valor configurado (5 min) foi conferido pelo `LockoutEnd` gravado.
- A política exige letra minúscula (Identity não tem "qualquer letra"): senhas só com maiúsculas + números são rejeitadas — comportamento mais estrito que o mínimo do critério.

## Ciclo TASK-10 - Remover alteração de schema em ações GET
- **PR / Task:** `fix/TASK-10-migrations-sem-ddl-em-get`
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-10-migrations-sem-ddl-em-get` (base `developer`); diff em `Controllers/AdminController.cs` e `Data/DbInitializer.cs`.
- **Ambiente:** app real `http://127.0.0.1:5096` (`Development`) + `travel_tester` (recriado/descartado). Tabela `AdminTasks` removida manualmente no banco de testes antes de subir o app.
- **Build:** `0 erro(s), 0 aviso(s)`.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Código: DDL no `AdminController` | nenhum `ExecuteSqlRaw`/`CREATE`/`ALTER`/`FixDb` | grep sem ocorrências | - | Passou |
| Startup recria `AdminTasks` | tabela criada no boot, antes das verificações de coluna | após drop = 0; após startup = 1 | - | Passou |
| Colunas de `Hotels` (Region/BookingMode/Country) | garantidas no startup (como já fazia `EnsureSchemaRepair`) | presentes em `information_schema` | - | Passou |
| `GET /Admin/FixDb` | 404 (ação removida) | 404 | - | Passou |
| `GET /Admin/GerenciarTarefas` | 200 listando tarefas | 200 | - | Passou |
| `POST /Admin/CreateTask` + listagem | persiste e exibe | 200 `{"success":true,"id":1}`; título visível na página | - | Passou |

### Limitações e observações
- A criação idempotente permanece no `DbInitializer` (startup), padrão pré-existente do projeto; não foram criadas migrations EF novas porque o schema real diverge das migrations antigas (fora do escopo).
- `FixDb` não era referenciada por nenhuma view/JS (grep sem resultados).

## Ciclo TASK-17 - Remover hardcode de `admin@gmail.com` como Admin Master
- **PR / Task:** `fix/TASK-17-admin-master-configuravel`
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-17-admin-master-configuravel` (base `developer`); diff em `Controllers/AdminController.cs`, `Views/Admin/GestaoUsuarios.cshtml` e remoção de `wwwroot/js/Account/auth.js`.
- **Ambiente:** app real `http://127.0.0.1:5097` (`Development`) + `travel_tester` (recriado/descartado); master = `Authentication__AdminEmail=master.t17@example.com`, segundo admin via `Admin2*`.
- **Build:** `0 erro(s), 0 aviso(s)`.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| Código: hardcode | nenhum `admin@gmail.com` em controller/view | grep sem ocorrências; `auth.js` removido (não referenciado por nenhuma view) | - | Passou |
| Master configurado em `GestaoUsuarios` | badge Admin Master, botões editar/excluir visíveis | 200; badge presente; `edit-admin-btn` presente; 1 form `ExcluirUsuario` (apenas para o não-master) | - | Passou |
| Master tenta se autoexcluir | bloqueado | 302; master continua existindo (1) | - | Passou |
| Master edita segundo admin | altera dados | 302; `FirstName=EditadoPeloMaster` no banco | - | Passou |
| Segundo admin (não-master) em `GestaoUsuarios` | sem botões, "Somente Master" | 200; sem `edit-admin-btn`; texto presente; 0 forms de exclusão | - | Passou |
| Não-master tenta editar o master (POST direto) | bloqueado, banco inalterado | 302; `FirstName` do master inalterado (`Admin`) | - | Passou |
| Master exclui segundo admin | remove apenas o segundo | 302; segundo = 0, master = 1 | - | Passou |

### Limitações e observações
- O `DbInitializer` da `developer` ainda contém o `UPDATE ... WHERE Email='admin@gmail.com'` pré-existente; esse trecho é removido pela **TASK-07** (PR #6) — na integração das duas branches ele desaparece.
- Sem `Authentication:AdminEmail` configurado, nenhum usuário é tratado como Master (comportamento seguro; ninguém edita/exclui admins).

## Ciclo TASK-08 - Antiforgery no AdminController e JS admin
- **PR / Task:** `fix/TASK-08-antiforgery-admin`
- **Status:** `Aprovado`
- **Código testado:** branch `fix/TASK-08-antiforgery-admin` (base `developer`); diff em `Controllers/AdminController.cs`, `wwwroot/js/Admin/admin-tasks.js`, `wwwroot/js/Admin/admin-management.js`, `Views/Admin/GerenciarTarefas.cshtml`, `Views/Admin/GestaoViagens.cshtml`, `Views/Admin/GestaoHospedagens.cshtml`.
- **Ambiente:** app real `http://127.0.0.1:5098` (`Development`) + `travel_tester` (recriado/descartado), logado como admin; voos/hotéis de teste inseridos no banco de testes.
- **Build:** `0 erro(s), 0 aviso(s)`.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| `CreateTask` sem token | 400, nada gravado | 400; `AdminTasks=0` | - | Passou |
| `CreateTask` com header `RequestVerificationToken` | 200 e persiste | 200 `{"success":true,"id":1}` | - | Passou |
| `UpdateTaskStatus` sem/com token | 400 sem alterar; 200 alterando | sem: 400, status `afazer`; com: 200, `concluido` | - | Passou |
| `DeleteTask` sem/com token | 400 mantendo; 200 removendo | sem: 400, 1 tarefa; com: 200, 0 tarefas | - | Passou |
| `DeleteMassFlight` sem/com token | 400 mantendo; 200 removendo | sem: 400, 2 voos; com: 200, 1 voo | - | Passou |
| `DeleteMassHotel` sem/com token | idem | sem: 400, 2 hotéis; com: 200, 1 hotel | - | Passou |
| `DeleteFlight` (form) sem/com token | 400 mantendo; 302 removendo | sem: 400; com: 302, 0 voos | - | Passou |
| `DeleteHotel` (form) sem/com token | idem | sem: 400; com: 302, 0 hotéis | - | Passou |
| `SalvarAdmin` sem/com token | 400 sem criar; 302 criando | sem: 400, usuário 0; com: 302, usuário 1 | - | Passou |
| `AtualizarAdmin`/`ExcluirUsuario` sem token | 400 | 400 nos dois | - | Passou |
| `CreateFlight`/`CreateHotel` sem token | 400 | 400 nos dois | - | Passou |
| Código: cobertura | todo POST do controller com validação | 14/14 `[HttpPost]` com `[ValidateAntiForgeryToken]` (12 novos + `UpdateFlight`/`UpdateHotel` pré-existentes); formulários Razor já emitem token automaticamente | - | Passou |

### Limitações e observações
- `CreateFlight`/`CreateHotel` com token são exercitados pelos formulários multipart existentes (token de formulário Razor) e serão validados em profundidade na TASK-09 (uploads).
- Os JS leem o primeiro `__RequestVerificationToken` da página (campo oculto adicionado nas views de gestão/tarefas); tokens do ASP.NET são intercambiáveis na mesma sessão.

## Ciclo TASK-09 - Validar uploads de imagem no AdminController
- **Data:** 2027-01-01
- **PR / Task:** `fix/TASK-09-validacao-uploads` (PR #23, docs) — implementação integrada em `developer` via PR #18 (commit `78ebfda`, merge `5aa5fc6`).
- **Status:** `Aprovado`
- **Código testado:** `origin/developer` em `5aa5fc6` (código `78ebfda`) + branch `fix/TASK-09-validacao-uploads` em `99ea7a5` (docs). Diff de código restrito a `Controllers/AdminController.cs` e `Services/ImageUploadValidator.cs`.
- **Build:** `dotnet build Projeto-Hotel-Aviao.sln` → `0 erro(s), 0 aviso(s)`.
- **Testes do repositório:** `dotnet test Projeto-Hotel-Aviao.sln` → 17/17 aprovados. Composição: 10 casos de `Tests/SecurityIntegrationTests.cs` (TASK-01/02/03) + 7 testes placeholder `Assert.True(true)` de `tests/Tests.cs` (arquivo não rastreado, mantido intacto). Nenhum teste do repositório exercita uploads/TASK-09.
- **Validação funcional da TASK-09:** harness temporário de QA fora do repositório (`%TEMP%\task09_qa`, descartado), referenciando o projeto e reutilizando a `TravelSysFactory` oficial: app ASP.NET Core real via `WebApplicationFactory`, banco SQLite em memória (descartável), admin autenticado via `/Account/Login`, POSTs multipart reais em `/Admin/CreateFlight`, `/Admin/UpdateFlight/{id}`, `/Admin/CreateHotel` e `/Admin/UpdateHotel/{id}` com token antiforgery. Nenhum dado real/MySQL foi tocado; os arquivos gravados ficaram somente no diretório temporário do harness. **Limitação:** não foi executado contra MySQL/`dotnet run` nem houve inspeção visual em navegador; a persistência foi conferida via `ApplicationDbContext` SQLite.
- **Resultado do harness:** 17 cenários executados, 17 aprovados.
- **Arquivos enviados nos testes:** JPEG mínimo `FF D8 FF E0...`, PNG com assinatura de 8 bytes, WebP `RIFF....WEBP`; arquivos inválidos: texto com extensão `.jpg`/`.png`, `.gif` com `GIF89a`, `.jpg` com conteúdo PNG, arquivo de 5 MB + 1 byte, nomes com `..\..\` / `../../`.

| Cenário | Esperado | Obtido | Severidade | Status |
|---|---|---|---|---|
| CreateFlight: logo `.JPEG`, main `.png`, 2 galerias `.webp`/`.jpg` válidos | 302 `/Admin/GestaoViagens`, voo criado, 4 arquivos | 302; voo criado; `Logo` GUID `.jpg`, `MainImage` GUID `.png`, galeria 2 caminhos GUID `.webp`/`.jpg`; 4 arquivos novos; nomes originais não usados | - | Passou |
| CreateFlight: main `.jpg` com conteúdo texto (logo e galeria válidos) | rejeitar, não gravar voo nem arquivos | 200; 0 arquivos novos; total de voos inalterado | - | Passou (server-side) |
| CreateFlight: logo `.gif` com `GIF89a` | rejeitar por extensão | 200; 0 arquivos novos; total de voos inalterado | - | Passou (server-side) |
| CreateFlight: logo `.jpg` com conteúdo PNG | rejeitar por divergência extensão × conteúdo | 200; 0 arquivos novos; total de voos inalterado | - | Passou (server-side) |
| CreateFlight: logo com 5 MB + 1 byte | rejeitar por tamanho | 200; 0 arquivos novos; total de voos inalterado | - | Passou (server-side) |
| CreateFlight: 8 imagens na galeria (logo/main válidos) | rejeitar antes de gravar qualquer arquivo | 200; 0 arquivos novos; total de voos inalterado | - | Passou (server-side) |
| CreateFlight: 7 imagens na galeria (limite exato) | aceitar | 302; voo criado; 7 caminhos na galeria; 9 arquivos novos (logo+main+7) | - | Passou |
| CreateFlight: nomes `..\..\evil.jpg` e `../../evil.jpg` | nomes GUID dentro de `wwwroot/images/uploads`, sem traversal | 302; 2 arquivos distintos com GUID dentro da pasta de uploads; nenhum `evil`/arquivo fora da pasta | - | Passou |
| CreateHotel: main `.jpg` + galeria `.png`/`.webp` | 302, hotel criado, 3 arquivos | 302; hotel criado; `MainImage` GUID `.jpg`; galeria com 2 GUIDs; 3 arquivos novos | - | Passou |
| CreateHotel: main `.png` com conteúdo texto | rejeitar sem gravar | 200; 0 arquivos novos; total de hotéis inalterado | - | Passou (server-side) |
| CreateHotel: 8 imagens na galeria | rejeitar sem gravar | 200; 0 arquivos novos; total de hotéis inalterado | - | Passou (server-side) |
| UpdateFlight: só logo válido | atualizar logo; preservar `MainImage` e galeria; 1 arquivo novo | 302; logo GUID `.jpg`; `MainImage` e `GalleryImages` antigos preservados; 1 arquivo novo | - | Passou |
| UpdateFlight: galeria atual com 7 + 1 nova (e logo válido) | rejeitar sem gravar nem alterar | 200; 0 arquivos novos; `Logo`, `GalleryImages` inalterados no banco | - | Passou (server-side) |
| UpdateFlight: logo válido + galeria inválida (texto `.png`) | rejeitar tudo, não gravar nem o logo | 200; 0 arquivos novos; `Logo`, `MainImage`, `GalleryImages` inalterados | - | Passou (server-side) |
| UpdateFlight: galeria atual com 2 + 1 `.webp` válida | acrescentar à galeria; preservar demais campos | 302; galeria com 3 caminhos (2 antigos + GUID `.webp`); logo/main preservados; 1 arquivo novo | - | Passou |
| UpdateHotel: main `.png` + galeria `.jpg` válidos | atualizar e gravar 2 arquivos | 302 `/Admin/GestaoHospedagens`; `MainImage` GUID `.png`; galeria com 2 caminhos; 2 arquivos novos | - | Passou |
| UpdateHotel: main `.jpg` com conteúdo texto + galeria válida | rejeitar sem gravar nem alterar | 200; 0 arquivos novos; `MainImage` e `GalleryImages` inalterados | - | Passou (server-side) |
| UpdateHotel: galeria atual com 7 + 1 nova | rejeitar sem gravar nem alterar | 200; 0 arquivos novos; `MainImage` e `GalleryImages` inalterados | - | Passou (server-side) |

### Limitações e observações
- **Mensagens de erro na tela (UX):** no harness, a mensagem de validação apareceu no HTML apenas em `CreateHotel` (a view `CreateHotel.cshtml` tem `asp-validation-summary="All"`). Em `CreateFlight` (POST re-renderiza `GestaoViagens`, sem validation summary), `UpdateHotel` (`EditHotel` sem validation summary) e nos erros de campo da galeria em `UpdateFlight` (`EditFlight` só tem summary `ModelOnly`) a rejeição ocorreu no servidor (200, sem gravar), mas o texto do erro não foi renderizado. As views estão fora do escopo da TASK-09; achado registrado como **TASK-26** no `PLAN.md`.
- O harness não testou remoção de imagens antigas do disco via `ImagesToDelete` (comportamento pré-existente: só remove da lista) nem falha de I/O/banco durante a gravação (limpeza tudo-ou-nada conferida por revisão de código).
- Os arquivos não rastreados `tests/Tests.cs`, `tests/Projeto-Api-Tests.csproj` e `build_output.txt` foram preservados sem alteração.
- **Segurança:** não avaliada nesta etapa; parecer pendente em `SECURITY.md`.

## Ciclo TASK-25 - Refinamento do backlog das TASK-20 a TASK-24 (planejamento)

- **Data:** 2027-01-01
- **Task / Branch:** `feature/TASK-25-refinamento-backlog` (a partir de `developer` @ `edd4596`, PR para `developer`)
- **Natureza:** tarefa de planejamento (PM). Nenhum código, view, controller, CSS ou JS foi alterado; build e testes automatizados não se aplicam a esta entrega.
- **Escopo revisado:** `origin/developer` @ `edd4596` — `PLAN.md` (TASK-20 a TASK-25), `Controllers/HotelsController.cs` (action `Listing`), `Views/Hotels/Listing.cshtml`, `Views/Hotels/_HotelListingCard.cshtml`, `wwwroot/css/Hotels/hotel-listing.css`, `wwwroot/css/Flights/flights-listing.css`, `wwwroot/js/Hotels/hotel-listing.js`, `Models/Hotels/Hotel.cs` e referências de carregamento de CSS nas views.
- **Artefatos:** `PLAN.md` — seção "Backlog refinado — decisão de 2027-01-01 (TASK-25)" (baseline B1–B7, decisões D1–D8, convenções de URL/DOM, ordem priorizada, dependências, matriz de propriedade de arquivos) e blocos das TASK-20 a TASK-25 atualizados (critérios de aceite, prioridades, dependências e branch/status da TASK-25). `TEST.md` — este registro.
- **Decisão de refinamento:** backlog refinado em 2027-01-01, sem reunião; ordem vinculante **TASK-20 → TASK-21 → TASK-22 → TASK-23 → TASK-24**. TASK-25 passa a `Em Teste`; TASK-20 a TASK-24 permanecem `A Fazer`.
- **Achados relevantes da revisão (detalhados em `PLAN.md`):** filtros e sort da listing existem no HTML mas estão ocultos por `hotel-listing.css:58-60`; o skeleton via `ViewData["Loading"]` nunca é ativado; `sortOrder` enviado pela view (`rating`, `name_asc`, `name_desc`) não é reconhecido pelo controller; `freebies` não é aplicado à consulta e "Estrelas" filtra `Hotel.Rating` em vez de `Hotel.Stars`; a paginação só preserva `location`; `home.css` não é carregado pela listing (os estilos ficam em `hotel-listing.css`).
- **Limitações:** não houve execução da aplicação nem auditoria axe/Lighthouse nesta etapa (fora do escopo de planejamento); os critérios que dependem dessas verificações ficam para as TASK-20 a TASK-24 e seus pareceres de QA/Security.
- **Pareceres:** QA e Security não emitidos nesta entrega (restritos ao papel PM).

### Verificação de QA (2027-01-01)
- **Resultado:** `Aprovado` — `Dentro do Escopo`.
- **Diff do PR #28 (`origin/developer` @ `edd4596` ... `8011ca1`):** somente `PLAN.md` (+163/−57) e `TEST.md` (+12); nenhum código, view, CSS, JS, model ou migration alterado. Branch/worktree de QA em checkout temporário isolado; árvore local de outro bot preservada.
- **Build:** `dotnet build Projeto-Hotel-Aviao.sln` → `0 Aviso(s), 0 Erro(s)` (exit 0).
- **Testes:** `dotnet test Projeto-Hotel-Aviao.sln` → `Aprovado: 10, Com falha: 0, Ignorado: 0` (exit 0). São os 10 casos rastreados de `Tests/SecurityIntegrationTests.cs`; os 7 placeholders de `tests/Tests.cs` são arquivos não rastreados da árvore principal, ausentes neste checkout e não tocados.
- **Conferência documental contra o código de `origin/developer` @ `edd4596`:**
  - Baseline B1–B7 confirmado em `Controllers/HotelsController.cs` (`Listing`), `Views/Hotels/Listing.cshtml`, `Views/Hotels/_HotelListingCard.cshtml`, `wwwroot/css/Hotels/hotel-listing.css` (linhas 58-60), `wwwroot/js/Hotels/hotel-listing.js`, `Models/Hotels/Hotel.cs` e referências de `home.css` nas views.
  - Critérios das TASK-20 a TASK-24 completos, verificáveis e sem contradição com o código atual; ordem 20 → 21 → 22 → 23 → 24 e dependências (20→21, 20→22, 21→22, 21→23, {20,21,22,23}→24) consistentes entre tabela, grafo e blocos das tasks.
  - Único status alterado: TASK-25 (`A Fazer` → `Em Teste`); TASK-20..24 seguem `A Fazer`; demais tasks intactas.
- **Observações não bloqueantes:** registradas em `QA.md` (redação de TASK-21/TASK-23; redundância do critério de consolidação de textos duplicados já removidos pela TASK-21).
- **Limitação:** task de planejamento; não houve execução da aplicação nem auditoria axe/Lighthouse — essas evidências pertencem às TASK-20 a TASK-24.
- **Parecer:** `Aprovado` — `Dentro do Escopo` (detalhes em `QA.md`). TASK-25 segue para `Em Revisão`; Security e aprovação manual pendentes. Sem merge.

## TASK-20 — Desenvolvimento (Developers) — filtros avançados na listing de hotéis

- **Data:** 2027-01-01
- **Task / Branch:** `feature/TASK-20-filtros-hoteis` (PR #31 para `developer`, commit de código `6694655`; docs em commit próprio). Não integrada.
- **Natureza:** implementação executada por Developers. **Pareceres de QA e Security não emitidos nesta etapa.**
- **Arquivos alterados:** `Controllers/HotelsController.cs` (somente action `Listing`), `Views/Hotels/Listing.cshtml` (sidebar `#filterForm`, tabs de categoria, link "Limpar filtros", paginação), `wwwroot/css/Hotels/hotel-listing.css` (somente visibilidade de sidebar/tabs/toggle) e novo `Models/Hotels/HotelListingViewModel.cs`. Nenhuma alteração de schema/modelo/migrations/JS/testes rastreados.
- **Build:** `dotnet build Projeto-Hotel-Aviao.sln` → `0 Aviso(s), 0 Erro(s)`.
- **Ambiente da evidência HTTP:** app ASP.NET Core real (`dotnet run --no-build --urls http://127.0.0.1:5190`) contra uma instância MySQL 8.0.44 temporária e isolada (`127.0.0.1:3307`, datadir em pasta temporária, banco `travel_t20` criado com o schema do `ApplicationDbContext` via `EnsureCreated` e descartado ao final). O banco do projeto não foi acessado nem alterado. Usuário comum criado via `POST /Account/Signup` e autenticado via `POST /Account/Login` com token antiforgery. Requisições HTTP reais em `GET /Hotels/Listing` com todas as páginas necessárias coletadas por script. A execução em SQLite (`WebApplicationFactory`) foi descartada por limitação do provider com `ORDER BY` em `decimal`; a evidência usa o MySQL alvo.
- **Massa controlada (40 hotéis):** IDs 1–15 com `Stars` 5/4/3/nulo, `Type` Hotel/Resort/Motel/Apartment/Villa, preços de 45 a 1500 (incluindo limites 200, 300, 400) e `Amenities` em pt-BR (`Wi-Fi`, `Piscina`, `Academia`, `Estacionamento`, `Ar-condicionado`, `Café da manhã`), em inglês legado (`wifi`, `pool`, `fitness`, `parking`, `air-conditioned`, `breakfast`, `Internet`, `Gym`), em caixa alta (`PISCINA, CAFÉ DA MANHÃ`) e nulos/vazios (IDs 8 e 9). IDs 16–40: 25 hotéis em `Lote City`, `Stars=3`, preços 101–125 e comodidades `Wi-Fi`/`Piscina` ou `Internet`/`Pool` (mais ID 15 em `Lote City`, total 26 no filtro de paginação).

### Cenários HTTP executados (25/25 aprovados)

Os IDs abaixo são os IDs dos hotéis retornados na ordem em que aparecem na página; a comparação com o conjunto esperado foi feita por igualdade de conjuntos para filtros e por sequência para paginação. Todas as requisições retornaram HTTP 200.

| Cenário | URL | Status | Qtd. | IDs retornados (ordem da página) |
|---|---|---:|---:|---|
| stars=5 | `/Hotels/Listing?stars=5` | 200 | 6 | 8, 1, 10, 14, 2, 12 |
| stars=4&stars=5 (OR) | `/Hotels/Listing?stars=4&stars=5` | 200 | 10 | 13, 3, 4, 9, 8, 1, 10, 14, 2, 12 |
| stars inválidos ignorados | `/Hotels/Listing?stars=abc&stars=0&stars=6` | 200 | 40 | 11, 16–40, 5, 6, 7, 13, 3, 4, 9, 8, 15, 1, 10, 14, 2, 12 |
| min=200&max=400 inclusivo | `/Hotels/Listing?minPrice=200&maxPrice=400` | 200 | 6 | 6, 7, 13, 3, 4, 9 |
| somente min=300 | `/Hotels/Listing?minPrice=300` | 200 | 10 | 3, 4, 9, 8, 15, 1, 10, 14, 2, 12 |
| somente max=200 | `/Hotels/Listing?maxPrice=200` | 200 | 28 | 11, 16–40, 5, 6 |
| min>max normalizado por troca | `/Hotels/Listing?minPrice=400&maxPrice=200` | 200 | 6 | 6, 7, 13, 3, 4, 9 |
| preços não numéricos ignorados | `/Hotels/Listing?minPrice=abc&maxPrice=xyz` | 200 | 40 | todos os 40 hotéis |
| amenities=piscina&wifi (AND, sinônimos) | `/Hotels/Listing?amenities=piscina&amenities=wifi` | 200 | 31 | 16–40, 7, 3, 15, 1, 2, 12 |
| amenities=academia&cafe-da-manha | `/Hotels/Listing?amenities=academia&amenities=cafe-da-manha` | 200 | 2 | 1, 2 |
| amenities=ar-condicionado&estacionamento | `/Hotels/Listing?amenities=ar-condicionado&amenities=estacionamento` | 200 | 2 | 1, 2 |
| amenities desconhecida ignorada | `/Hotels/Listing?amenities=spa` | 200 | 40 | todos os 40 hotéis |
| location contains case-insensitive | `/Hotels/Listing?location=rio` | 200 | 4 | 7, 1, 14, 2 |
| location em branco ignorado | `/Hotels/Listing?location=%20%20` | 200 | 40 | todos os 40 hotéis |
| propertyType=Resort | `/Hotels/Listing?propertyType=Resort` | 200 | 2 | 2, 12 |
| grupos combinados AND | `/Hotels/Listing?stars=5&amenities=wifi&maxPrice=600&location=rio` | 200 | 1 | 1 |
| paginação filtrada p1 | `/Hotels/Listing?stars=3&amenities=wifi&minPrice=100&maxPrice=1000&location=Lote&sortOrder=price_desc&checkIn=2027-02-01&checkOut=2027-02-05&guests=3&pageNumber=1` | 200 | 24 | 15, 40, 39, 38, 37, 36, 35, 34, 33, 32, 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18 (total 26) |
| paginação filtrada p2 (link preserva parâmetros) | `/Hotels/Listing?location=Lote&checkIn=2027-02-01&checkOut=2027-02-05&guests=3&minPrice=100&maxPrice=1000&stars=3&amenities=wifi&sortOrder=price_desc&pageNumber=2` | 200 | 2 | 17, 16 (total 26) |
| pageNumber=0 → 1 | `/Hotels/Listing?stars=3&amenities=wifi&minPrice=100&maxPrice=1000&location=Lote&sortOrder=price_desc&pageNumber=0` | 200 | 24 | página ativa 1; mesmos IDs da p1 |
| pageNumber=-7 → 1 | `/Hotels/Listing?stars=3&amenities=wifi&minPrice=100&maxPrice=1000&location=Lote&sortOrder=price_desc&pageNumber=-7` | 200 | 24 | página ativa 1; mesmos IDs da p1 |
| pageNumber=999 → última | `/Hotels/Listing?stars=3&amenities=wifi&minPrice=100&maxPrice=1000&location=Lote&sortOrder=price_desc&pageNumber=999` | 200 | 2 | página ativa 2; IDs 17, 16 |
| controles refletem URL + Limpar filtros com sortOrder | `/Hotels/Listing?propertyType=Hotel&location=Gramado&minPrice=200&maxPrice=400&stars=4&amenities=piscina&sortOrder=price_desc&checkIn=2027-02-01&checkOut=2027-02-05&guests=2` | 200 | 0 | cenário de controles/links (combinação sem hotéis na massa): `stars=4` marcado, `stars=5` desmarcado, `amenities=piscina` marcado, `amenities=wifi` desmarcado, sliders 200/400, hiddens `sortOrder=price_desc`, `checkIn`, `checkOut`, `guests=2`; link "Limpar filtros" = `/Hotels/Listing?sortOrder=price_desc` |
| sem filtros (todos participam) | `/Hotels/Listing` | 200 | 24 | primeira página (24 de 40), sem "Limpar filtros"; link de "Limpar filtros" com filtros sem `sortOrder` = `/Hotels/Listing` |
| links de categoria preservam estado | `/Hotels/Listing?location=Gramado&propertyType=Resort&checkIn=2027-02-01&checkOut=2027-02-05&guests=2&minPrice=200&maxPrice=400&stars=4&amenities=piscina&sortOrder=price_desc` | 200 | 0 | link da tab Resorts gera `propertyType=Resort` sem `pageNumber`; link da tab Hotéis (ativa) remove `propertyType`; ambos preservam `stars`, `amenities`, preços, `location`, `sortOrder`, `checkIn`, `checkOut`, `guests` |
| parâmetros inválidos + reflexão codificada | `/Hotels/Listing?pageNumber=999999999999999999999999&minPrice=1e999&maxPrice=--&stars=abc&amenities=foo&guests=abc` (+ `propertyType`/`location`/`sortOrder`/`checkIn`/`checkOut` inválidos com `<script>`) | 200 | 0 | sem HTTP 500; payload refletido como `&lt;script&gt;alert(1)&lt;/script&gt;`, sem `<script>alert(1)</script>` no HTML |

### Outras verificações registradas

- **Autorização:** `GET /Hotels/Listing?stars=5` sem sessão retorna `302` com `Location` para `/Account/Login` (`[Authorize]` mantido).
- **Link de página 2:** comparação dos parâmetros de query (exceto `pageNumber`) entre a URL original e o `href` do link de página 2: conjuntos idênticos, alterando somente `pageNumber` para 2. Os links de anterior/números/próxima usam o mesmo construtor.
- **Links de `Details`:** no HTML da página filtrada, os cards repassam `checkIn=2027-02-01`, `checkOut=2027-02-05` e `guests=3` (via `_HotelListingCard.cshtml`, arquivo não editado).
- **Markup do formulário:** `#filterForm` com `method="get"` e `action="/Hotels/Listing"`; 5 checkboxes `name="stars"` (1–5); 6 checkboxes `name="amenities"` (`wifi`, `estacionamento`, `ar-condicionado`, `piscina`, `academia`, `cafe-da-manha`) com título "Comodidades e benefícios"; ausência de `name="freebies"` e `name="rating"`; presença de `#listingSidebar`, `#btnToggleFilters` (`type="button"`), `.category-tabs-bar` sem `onclick` e tabs como links GET reais.
- **CSS (somente visibilidade):** regra geral não oculta mais `.category-tabs-bar` nem `.listing-sidebar`; `@media (min-width: 1024px)` exibe `.listing-page .listing-sidebar` como `block` e oculta `#btnToggleFilters`; abaixo de 1024px a sidebar permanece controlada por `.listing-sidebar.open` (classe alternada pelo JS existente, não editado).
- **Observação de UX (fora do escopo de correção):** os sliders mantêm os defaults 50–1200; ao submeter o formulário sem ajustá-los, o GET envia `minPrice=50&maxPrice=1200`, comportamento já existente na listing original.

### Limitações

- Não houve inspeção visual em navegador real (viewport 1024px/390px, clique no toggle, layout dos sliders). A visibilidade foi verificada por análise das regras CSS aplicadas e por asserts sobre o HTML/CSS entregue; a validação visual e de acessibilidade cabe a QA/TASK-24.
- Não foram executados os testes automatizados rastrados de `Tests/` nesta evidência (nenhum teste rastreado foi alterado); o harness temporário criado em `Tests/` para a tentativa em SQLite foi removido antes do commit.
- **Pareceres:** QA e Security não avaliados nesta entrega; aprovação e merge pendentes.
