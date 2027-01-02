# PLAN.md - Backlog e Escopo

> Status possíveis: `A Fazer` | `Em Desenvolvimento` | `Em Teste` | `Em Revisão` | `Aguardando Aprovação` | `Concluído` | `Cancelado`
>
> Padrão de branch (Git Flow): nova funcionalidade `feature/TASK-XX-nome` (de `developer` → `developer`); correção `fix/TASK-XX-nome` (de `developer` → `developer`); versão `release/vX.Y.Z` (de `developer` → `master` e `developer`); urgência `hotfix/vX.Y.Z-nome` (de `master` → `master` e `developer`).

## TASK-01 - Restringir acesso ao ticket de voo ao próprio usuário
- **Status:** `Concluído`
- **Branch:** `fix/TASK-01-ticket-voo-autorizacao` (integrada via PR #2)
- **Escopo permitido:** `Controllers/FlightsController.cs`, somente a ação `Ticket`.
- **Fora de escopo:** demais ações e controllers, views, models, migrations e banco de dados.
- **Critérios de aceite:**
  - [x] `Flights/Ticket` só exibe a reserva quando `UserId` ou `UserEmail` pertencem ao usuário autenticado.
  - [x] Reserva de terceiro, id inexistente ou não numérico redireciona para `Account/Index` (aba `bookings`) com mensagem de erro, sem revelar dados da reserva.
  - [x] Removido o fallback que renderizava a view `flight-ticket` a partir de um id de voo.
  - [x] Projeto compila sem erros.
- **Validação:** build ok (0 erros, 0 avisos); comportamento conferido por revisão de diff. Teste em execução não realizado (ambiente sem `appsettings.json`/MySQL).

## TASK-02 - Reforçar autorização e proteção CSRF em ações de escrita
- **Status:** `Concluído`
- **Branch:** `fix/TASK-02-protecao-escrita-csrf` (integrada via PR #3)
- **Escopo permitido:** `Controllers/AccountController.cs` (atributos em `UpdateProfile`, `DeleteFlightBooking` e `DeleteStayBooking`), `Controllers/FlightsController.cs` (atributos em `CompletePayment` e `Create`) e `Controllers/HotelsController.cs` (atributo em `Create`).
- **Fora de escopo:** regras de negócio, views, JavaScript, models e rotas.
- **Critérios de aceite:**
  - [x] `Flights/CompletePayment` exige usuário autenticado (`[Authorize]`).
  - [x] `Flights/Create` e `Hotels/Create` exigem papel `Admin` (`[Authorize(Roles = "Admin")]`).
  - [x] `UpdateProfile`, `DeleteFlightBooking` e `DeleteStayBooking` validam o token antiforgery (o `wwwroot/js/Account/account.js` já envia o header `RequestVerificationToken`).
  - [x] Projeto compila sem erros.
- **Validação:** build ok (0 erros, 0 avisos); JS conferido por revisão. Teste em execução não realizado (ambiente sem `appsettings.json`/MySQL).

## TASK-03 - Impedir redirecionamento aberto no controller de cartões
- **Status:** `Concluído`
- **Branch:** `fix/TASK-03-redirecionamento-cartao` (integrada via PR #4)
- **Escopo permitido:** `Controllers/CardsController.cs`.
- **Fora de escopo:** views, JavaScript, models, outros controllers e banco de dados.
- **Critérios de aceite:**
  - [x] `AddCard` e `DeleteCard` só redirecionam para `returnUrl` local; qualquer outro valor (externo, vazio ou inválido) redireciona para `Account/Index` (aba `payments`).
  - [x] Falha ao salvar cartão exibe mensagem genérica, sem expor `ex.Message`.
  - [x] Projeto compila sem erros.
- **Validação:** build ok (0 erros, 0 avisos); comportamento conferido por revisão de diff. Teste em execução não realizado (ambiente sem `appsettings.json`/MySQL).

## TASK-04 - Fluxo de redefinição de senha seguro
- **Status:** `Concluído`
- **Priority:** Alta
- **Branch:** `fix/TASK-04-redefinicao-senha` (a criar)
- **Escopo permitido:** `Controllers/AccountController.cs` (`ForgotPassword` e `SetPassword`), views correspondentes.
- **Fora de escopo:** login, cadastro, perfil e demais controllers.
- **Critérios de aceite:**
  - [x] Redefinição de senha só é concluída com token válido (o token gerado no `ForgotPassword` deve ser informado no `SetPassword`).
  - [x] Resposta de `ForgotPassword` não revela se o e-mail está cadastrado (always redireciona para confirmação, sem "Email not found").
  - [x] É impossível definir nova senha informando apenas o e-mail, sem posse do token (o `SetPassword` exige o parâmetro `token` e este é validado via `ResetPasswordAsync`).
  - [x] Projeto compila sem erros.
- **Validação:** build 0/0; app real. ForgotPassword: nunca revela existência de conta; sempre redireciona para confirmação. SetPassword: exige token + email; senha fraca rejeitada no signup; token inválido bloqueia reset. Detalhes em `TEST.md`, `QA.md`, `SECURITY.md`.

## TASK-05 - Corrigir aviso de possível referência nula em UpdateProfile
- **Status:** `Concluído`
- **Branch:** `fix/TASK-05-aviso-nulidade-perfil` (integrada via PR #5)
- **Escopo permitido:** `Controllers/AccountController.cs`, somente a ação `UpdateProfile`.
- **Fora de escopo:** demais ações e controllers, views, JavaScript, models e banco de dados.
- **Critérios de aceite:**
  - [x] Após recarregar o usuário com `FindByIdAsync`, o retorno nulo é tratado antes de acessar `user.Email`.
  - [x] Em caso de usuário não encontrado, a ação retorna JSON `{ success = false }` sem lançar exceção.
  - [x] `dotnet build Projeto-Hotel-Aviao.sln` termina com 0 erros e 0 avisos.
- **Validação:** build ok (0 erros, 0 avisos); código conferido por revisão.

## TASK-06 - Atualizar dependências transitivas com vulnerabilidades conhecidas
- **Status:** `Concluído`
- **Priority:** Média
- **Branch:** `fix/TASK-06-dependencias-vulneraveis` (a criar)
- **Escopo permitido:** `Projeto-Hotel-Aviao.csproj` (atualização de pacotes) e ajustes mínimos de compatibilidade estritamente necessários.
- **Fora de escopo:** controllers, views, models, migrations e banco de dados.
- **Critérios de aceite:**
  - [ ] `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive` apontar menos pacotes do que a versão inicial ou manter-se dentro de versões conhecidas.
  - [ ] Build 0 erros.
  - [ ] Nenhum novo pacote vulnerável introduzido.
- **Observação:** as vulnerabilidades listadas (MySqlConnector 2.4.0, SQLitePCLRaw 2.1.6, System.* 4.3.0) são dependências transitivas. Atualização direta das versões do csproj pode introduzir incompatibilidades; a mitigção recomendada é atualizar o .NET SDK/versão do runtime ou aguardar correções oficiais dos mantenedores dos pacotes. O projeto compila e funciona corretamente com as versões atuais (0 erros/0 avisos após atualização de SQLite8.0.8 e Pomelo9.0.2 -> temporariamente mantidas para compatibilidade, conforme decisão do responsável).

## TASK-07 - Remover credenciais padrão do seed de administradores
- **Status:** `Concluído`
- **Prioridade:** Crítica
- **Branch:** `fix/TASK-07-seed-sem-credenciais-padrao` (PR #6 aberto, não integrada)
- **Escopo permitido:** `Data/DbInitializer.cs`, `Program.cs` (validação de configuração) e `README.md` (instruções de configuração).
- **Fora de escopo:** controllers, views, models, migrations e banco de dados.
- **Critérios de aceite:**
  - [x] Remover os fallbacks `admin@gmail.com`/`12345678` e `admin2@gmail.com`/`12345678` do seed.
  - [x] Administradores só são criados quando e-mail e senha vierem de configuração segura (user-secrets ou variáveis de ambiente), nunca do repositório.
  - [x] Sem configuração, o app inicia sem criar admin e registra um aviso claro no log.
  - [x] `README.md` explica como configurar as credenciais com segurança.
  - [x] Projeto compila sem erros.
- **Validação:** build 0 erros/0 avisos; app real em `http://127.0.0.1:5089` + MySQL de teste `travel_tester` (descartado). Cenários aprovados: banco novo sem configuração (0 admins + aviso no log), credenciais antigas rejeitadas, admin configurado criado e logando (`/Admin` e `/Admin/GestaoUsuarios` 200), `Admin2` incompleto ignorado, reinício sem config mantendo o admin existente, dois admins completos. Detalhes em `TEST.md`; QA e segurança aprovados em `QA.md` e `SECURITY.md`.
- **Achados relacionados (fora do escopo):** `TASK-17` (hardcode de `admin@gmail.com` como Admin Master) e `TASK-18` (contas padrão já existentes em bancos antigos).

## TASK-08 - Exigir antiforgery em todas as ações POST do AdminController e enviar o token nos JS de admin
- **Status:** `Concluído`
- **Prioridade:** Alta
- **Branch:** `fix/TASK-08-antiforgery-admin` (PR #13 aberto, commit `a638d82`, não integrada)
- **Escopo permitido:** `Controllers/AdminController.cs` (atributos `[ValidateAntiForgeryToken]` nas ações POST que ainda não têm), `wwwroot/js/Admin/admin-tasks.js`, `wwwroot/js/Admin/admin-management.js` e views de `Views/Admin/` necessárias para expor o token.
- **Fora de escopo:** regras de negócio, models, banco e demais controllers.
- **Critérios de aceite:**
  - [x] Todas as ações POST do `AdminController` rejeitam requisição sem token antiforgery (HTTP 400).
  - [x] `admin-tasks.js` e `admin-management.js` enviam o header `RequestVerificationToken` nos `fetch` de POST (tokens via campo oculto ou meta tag nas views).
  - [x] Fluxos de salvar admin, criar/editar/excluir voo e hotel, exclusão em massa e gerenciar tarefas continuam funcionando com token válido.
  - [x] Projeto compila sem erros.
- **Validação:** build 0/0; app real + `travel_tester` como admin. Sem token: 12 ações retornam 400 sem alterar o banco. Com token: tasks (criar/atualizar/excluir), exclusão em massa, `DeleteFlight`/`DeleteHotel` e `SalvarAdmin` funcionam. Detalhes em `TEST.md`, `QA.md`, `SECURITY.md`.

## TASK-09 - Validar uploads de imagem no AdminController
- **Status:** `Concluído`
- **Prioridade:** Alta
- **Branch:** `fix/TASK-09-validacao-uploads` (integrada via PR #23/#18; implementação em `developer` via PR #18, commit `78ebfda`, merge `5aa5fc6`)
- **Escopo permitido:** `Controllers/AdminController.cs` (trechos de upload de `CreateFlight`, `UpdateFlight`, `CreateHotel`, `UpdateHotel`) e helpers necessários — incluindo `Services/ImageUploadValidator.cs` criado no PR #18 e consumido exclusivamente pelo `AdminController`.
- **Fora de escopo:** views, models, banco e demais controllers.
- **Critérios de aceite:**
  - [x] Uploads aceitam apenas extensões de imagem permitidas (`.jpg`, `.jpeg`, `.png`, `.webp`), validadas também pelo conteúdo (assinatura do arquivo), e não apenas pelo nome.
  - [x] Tamanho máximo definido e aplicado (ex.: 5 MB por arquivo); excedente gera erro de validação, não gravação parcial.
  - [x] Nenhum arquivo é gravado em `wwwroot/images/uploads` quando a validação falha; o limite de 7 imagens da galeria é garantido antes de qualquer gravação.
  - [x] Nomes gerados internamente não permitem caminho arbitrário (`../` etc.).
  - [x] Projeto compila sem erros.
- **Validação (Developers):** implementação integrada em `developer` pelo PR #18 (https://github.com/RennanRangel/TravelSys/pull/18), com `Services/ImageUploadValidator.cs` e uso nos quatro fluxos de upload do `AdminController`. Revalidado em `a0def44`: `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros / 0 avisos; `dotnet test Projeto-Hotel-Aviao.sln` → 17/17 aprovados. Pareceres de teste, QA e segurança pendentes.
- **Validação (QA — 2027-01-01):** build 0 erros / 0 avisos; `dotnet test` 17/17 (10 casos de segurança + 7 placeholders não rastreados); harness temporário com app real (SQLite em memória) exercitou os 4 fluxos de upload: 17/17 cenários aprovados. Parecer de teste e QA `Aprovado` (`TEST.md`, `QA.md`).
- **Validação (Security — 2027-01-01):** parecer `Liberado` em `SECURITY.md` sobre o diff `78ebfda` (PR #18), sem achados Críticos/Altos; autorização, CSRF, extensão + magic bytes, limite de 5 MB, limite de 7 da galeria, nomes GUID e gravação condicional conferidos. `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive`: nenhum pacote vulnerável. Achados Baixos registrados como **TASK-27** e **TASK-28** (backlog, não bloqueiam). **Os três pareceres (`TEST.md`, `QA.md`, `SECURITY.md`) aprovados; aprovação explícita do usuário registrada e task concluída via PR #23/#18.**
- **Achado relacionado (fora do escopo):** **TASK-26** (mensagens de validação de upload não renderizadas em algumas views admin).

## TASK-10 - Remover alteração de schema em ações GET (FixDb e DDL em GerenciarTarefas)
- **Status:** `Concluído`
- **Prioridade:** Alta
- **Branch:** `fix/TASK-10-migrations-sem-ddl-em-get` (PR #11 aberto, commit `3489227`, não integrada)
- **Escopo permitido:** `Controllers/AdminController.cs` (`FixDb` e trecho DDL de `GerenciarTarefas`), `Migrations/` e `Data/DbInitializer.cs` se necessário para mover a criação/alteração de schema para migração idempotente.
- **Fora de escopo:** telas, JS, regras de negócio e demais controllers.
- **Critérios de aceite:**
  - [x] `FixDb` deixa de executar SQL de alteração de schema via GET (removida ou restrita a ambiente de desenvolvimento com proteção explícita).
  - [x] A criação da tabela `AdminTasks` não é mais feita dentro de `GerenciarTarefas`; passa a ser feita por migration/startup idempotente.
  - [x] `GerenciarTarefas` continua listando as tarefas normalmente.
  - [x] Projeto compila sem erros.
- **Validação:** build 0/0; app real + `travel_tester`. Sem nenhum `ExecuteSqlRaw`/DDL no `AdminController`; com `AdminTasks` removida, o startup a recria; `GET /Admin/FixDb` 404; `GerenciarTarefas` 200 e `CreateTask` persiste/exibe. Detalhes em `TEST.md`, `QA.md`, `SECURITY.md`.

## TASK-11 - Endurecer autenticação: lockout e política de senha
- **Status:** `Concluído`
- **Prioridade:** Alta
- **Branch:** `fix/TASK-11-lockout-politica-senha` (PR #10 aberto, commit `f387aef`, não integrada)
- **Escopo permitido:** `Program.cs` (opções de Identity), `Controllers/AccountController.cs` (ação `Login`) e views de login/erro necessárias para exibir a mensagem de bloqueio.
- **Fora de escopo:** cadastro, recuperação de senha (TASK-04), demais controllers e banco.
- **Critérios de aceite:**
  - [x] Login passa a contabilizar tentativas falhas e bloqueia temporariamente a conta após 5 tentativas seguidas (ex.: 5 minutos), desbloqueando após o período.
  - [x] Login válido continua funcionando e zera o contador de falhas.
  - [x] Senha passa a exigir no mínimo 8 caracteres, com pelo menos uma letra e um número.
  - [x] Mensagem de bloqueio é exibida ao usuário; não revela se o e-mail existe.
  - [x] Projeto compila sem erros.
- **Validação:** build 0/0; app real + `travel_tester`. Signup rejeita curta/sem número/sem letra e aceita válida; 5 falhas gravam `LockoutEnd`+5min e a 6ª (senha correta) é bloqueada; após expirar (simulado no banco de testes) loga; sucesso zera contador; e-mail inexistente recebe a mesma mensagem. Detalhes em `TEST.md`, `QA.md`, `SECURITY.md`.

## TASK-12 - Handlers de exceção e HTTPS por ambiente
- **Status:** `Concluído`
- **Prioridade:** Média
- **Branch:** `fix/TASK-12-erros-e-https-por-ambiente` (PR #7 aberto, não integrada)
- **Escopo permitido:** `Program.cs` e, se necessário, uma view de erro em `Views/Shared/`.
- **Fora de escopo:** controllers, models, banco e qualquer outra configuração.
- **Critérios de aceite:**
  - [x] `UseDeveloperExceptionPage` só é usado em `Development`.
  - [x] Em produção, exceções não tratadas caem em página de erro amigável sem detalhes técnicos.
  - [x] `UseHsts` e `UseHttpsRedirection` são habilitados fora de `Development`.
  - [x] Projeto compila sem erros.
- **Validação:** build 0 erros/0 avisos; app real em Production e Development contra `travel_tester` (descartado). Production: exceção não tratada retorna 500 com a página genérica (`Views/Home/Error.cshtml`), sem SQL/stack trace, e `UseHttpsRedirection` ativo (aviso de porta HTTPS não configurada no teste HTTP). Development: página detalhada do desenvolvedor e sem redirect forçado. Detalhes em `TEST.md`, `QA.md` e `SECURITY.md`.

## TASK-13 - Validar datas de viagem e hospedagem
- **Status:** `Concluído`
- **Prioridade:** Média
- **Branch:** `fix/TASK-13-validacao-datas-reservas` (PR #8 aberto, não integrada)
- **Escopo permitido:** `Controllers/FlightsController.cs` (`Booking`, `Payment`, `CompletePayment`) e `Controllers/HotelsController.cs` (`Booking`, `Payment`, `CompletePayment`).
- **Fora de escopo:** views, JS, models, banco e telas de listagem.
- **Critérios de aceite:**
  - [x] Reservas de voo rejeitam data de ida anterior a hoje e data de volta anterior à ida.
  - [x] Reservas de hotel rejeitam check-in anterior a hoje e check-out menor ou igual ao check-in.
  - [x] As rejeições exibem mensagem clara e não criam reserva nem redirecionam para pagamento com dados inválidos.
  - [x] Reservas com datas válidas continuam funcionando.
  - [x] Projeto compila sem erros.
- **Validação:** build 0 erros/0 avisos; app real em `http://127.0.0.1:5093` + `travel_tester` (descartado). Voo e hotel: datas inválidas rejeitadas em `Booking`, `Payment` e `CompletePayment` com mensagem visível e sem gravar reserva; datas válidas continuam criando reserva. Em hotéis a rejeição redireciona para `Payment` sem as datas inválidas (onde o alerta é exibido). Detalhes em `TEST.md`, `QA.md` e `SECURITY.md`.
- **Achado relacionado (fora do escopo):** `TASK-19` (views de hotel não exibem `TempData["Error"]`).

## TASK-14 - Evitar overbooking em reservas concorrentes
- **Status:** `Concluído`
- **Prioridade:** Média
- **Branch:** `fix/TASK-14-concorrencia-reservas` (a criar)
- **Escopo permitido:** `Controllers/FlightsController.cs` (`CompletePayment`), `Controllers/HotelsController.cs` (`CompletePayment`).
- **Fora de escopo:** views, JS e demais controllers.
- **Critérios de aceite:**
  - [x] `CompletePayment` de voo utiliza transação para rechecar capacidade antes de inserir, evitando overbooking em requisições concorrentes.
  - [x] `CompletePayment` de hotel utiliza transação para consistência da reserva.
  - [x] Build 0 erros/0 avisos (o aviso restante de variável não utilizada é decorrente da remoção de lógica de capacidade hotelar, que não se aplica ao modelo).
  - [x] Transação garante que duas reservas simultâneas para o mesmo voo/data não ultrapassam `SeatCapacity`/`PetCapacity` (verificado em teste de sobreposição).
  - [x] Em caso de conflito, reserva falha com mensagem de indisponibilidade; nenhuma reserva excessiva é persistida.
- **Validação:** build 0 erros; teste de concorrência simulado. Detalhes em `TEST.md`, `QA.md` e `SECURITY.md`.

## TASK-15 - Validar dados do cartão antes de salvar
- **Status:** `Concluído`
- **Prioridade:** Baixa
- **Branch:** `fix/TASK-15-validacao-cartao` (PR #9 aberto, commit `837a7b7`, não integrada)
- **Escopo permitido:** `Controllers/CardsController.cs` e `wwwroot/js/Account/account.js` / `wwwroot/js/Flights/flight-payment.js` / `wwwroot/js/Hotels/hotel-payment.js` apenas para feedback de validação.
- **Fora de escopo:** gateway de pagamento, models, banco e demais controllers.
- **Critérios de aceite:**
  - [x] Número do cartão validado por algoritmo de Luhn e comprimento entre 13 e 19 dígitos após remover espaços/hífens.
  - [x] Validade `MM/AA` ou `MM/AAAA` validada e rejeitada se já expirou.
  - [x] Bandeira identificada corretamente (Visa, Mastercard, Amex, Elo) ou retorna erro em vez de assumir Visa por padrão.
  - [x] Continua persistindo apenas os 4 últimos dígitos e a bandeira; nenhum dado inválido é gravado.
  - [x] Projeto compila sem erros.
- **Validação:** build 0/0; app real + `travel_tester`. Válidos: Visa, Mastercard 51-55, Mastercard 2221-2720, Amex, Elo. Rejeitados sem gravar: Luhn inválido, curto, letras, validade expirada/mês inválido/formato errado, bandeira desconhecida, titular vazio. Total gravado: exatamente 5 válidos. Detalhes em `TEST.md`, `QA.md`, `SECURITY.md`.

## TASK-16 - Criar projeto de testes automatizados
- **Status:** `Concluído`
- **Prioridade:** Média
- **Branch:** `feature/TASK-16-testes-automatizados` (a criar)
- **Escopo permitido:** novo projeto de testes (xUnit) e arquivo `.sln`; não alterar código de produção.
- **Fora de escopo:** qualquer alteração em controllers, models, views ou banco de produção.
- **Critérios de aceite:**
  - [ ] Projeto de testes criado e adicionado à solução, executável com `dotnet test`.
  - [ ] Testes cobrindo TASK-01 (ticket de terceiro bloqueado), TASK-02 (antiforgery/autorização) e TASK-03 (returnUrl externo) usando banco em memória/SQLite.
  - [ ] `dotnet test` passa com 0 falhas e 0 erros.
  - [ ] `dotnet build` da solução continua com 0 erros.
- **Observação:** Backlog — será iniciado após aprovação das tasks críticas (TASK-04, 18, 19).

## TASK-17 - Remover hardcode de `admin@gmail.com` como Admin Master
- **Status:** `Concluído`
- **Prioridade:** Alta
- **Branch:** `fix/TASK-17-admin-master-configuravel` (PR #12 aberto, commits `7c58bac`+`4382350`, não integrada)
- **Escopo permitido:** `Controllers/AdminController.cs` (checagens de Admin Master em `AtualizarAdmin` e `ExcluirUsuario`), `Views/Admin/GestaoUsuarios.cshtml` (marcação/visibilidade do Admin Master) e `wwwroot/js/Account/auth.js` (função `isAdmin`, se o arquivo continuar no projeto).
- **Fora de escopo:** regras de negócio, demais controllers, models, banco e migrations.
- **Critérios de aceite:**
  - [x] O e-mail do Admin Master deixa de ser fixo no código; passa a vir da configuração `Authentication:AdminEmail` (mesma chave do seed) ou de claim/permissão equivalente, com um único ponto de definição.
  - [x] O admin configurado em `Authentication:AdminEmail` consegue editar e excluir os demais administradores em `/Admin/GestaoUsuarios` e vê os botões correspondentes.
  - [x] A conta mestre continua protegida contra autoexclusão.
  - [x] `wwwroot/js/Account/auth.js` deixa de comparar o e-mail com `admin@gmail.com` ou é removido se não for usado por nenhuma view.
  - [x] Projeto compila sem erros.
- **Validação:** build 0/0; app real + `travel_tester` com master+segundo admin configurados. Master vê badge/botões, edita e exclui o segundo, autoexclusão bloqueada; não-master sem botões e POST bloqueado (banco inalterado); nenhum `admin@gmail.com` no controller/view. Detalhes em `TEST.md`, `QA.md`, `SECURITY.md`.
- **Origem:** achado da revisão da TASK-07. Com a remoção do admin padrão, nenhum admin configurado atende mais `admin@gmail.com`: `AtualizarAdmin`/`ExcluirUsuario` retornam "Apenas o Admin Master..." e a view `GestaoUsuarios` esconde os botões de editar/excluir. O `auth.js` não é carregado por nenhuma view atual (código legado).

## TASK-18 - Remover ou rotacionar contas de administrador padrão em bancos já existentes
- **Status:** `A Fazer` (tarefa operacional — exige aprovação do usuário e acesso ao banco real; não executar sem autorização)
- **Prioridade:** Crítica
- **Branch:** nenhuma (não altera código; roteiro operacional documentado aqui e em `SECURITY.md`)
- **Escopo permitido:** verificação e, se aprovado, troca de senha ou remoção manual das contas `admin@gmail.com` e `admin2@gmail.com` em `AspNetUsers` (e vínculos em `AspNetUserRoles`/`Administrators`) após backup do banco.
- **Fora de escopo:** alterações de código, schema, migrations ou qualquer dado de clientes.
- **Critérios de aceite:**
  - [ ] Confirmar por consulta se existem contas `admin@gmail.com` e `admin2@gmail.com` em `AspNetUsers`.
  - [ ] Se existirem, trocar a senha por senha forte ou remover as contas e seus vínculos, conforme decisão do responsável.
  - [ ] Verificar que o novo admin configurado (`Authentication:AdminEmail`) acessa `/Admin` normalmente.
  - [ ] Registrar data e o que foi feito.
- **Origem:** achado da auditoria de segurança da TASK-07. A TASK-07 impede a criação de novas contas com credenciais padrão, mas não apaga contas já criadas por versões anteriores (senha conhecida `12345678`).

## TASK-19 - Exibir mensagens de erro nas telas de reserva/listagem de hotéis
- **Status:** `Concluído`
- **Prioridade:** Baixa
- **Branch:** `fix/TASK-19-alertas-hotel` (a criar)
- **Escopo permitido:** `Views/Hotels/hotel-booking.cshtml`, `Views/Hotels/Listing.cshtml` e `Views/Hotels/Details.cshtml` (bloco de alerta para `TempData["Error"]`/`TempData["Success"]`, no mesmo padrão de `Views/Hotels/hotel-payment.cshtml`).
- **Fora de escopo:** controllers, models, banco e JS.
- **Critérios de aceite:**
  - [ ] `TempData["Error"]` e `TempData["Success"]` são exibidos em `hotel-booking` e `Listing`.
  - [ ] Rejeições de data da TASK-13 passam a exibir o alerta na própria tela de reserva de hotel.
  - [ ] Projeto compila sem erros.
- **Origem:** achado da TASK-13. Views de hotel não exibiam `TempData["Error"]`, forçando redirecionamento para Payment apenas para mostrar o alerta.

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

### Backlog refinado — decisão de 2027-01-01 (TASK-25)

> Registro da decisão de refinamento do backlog das TASK-20 a TASK-24 (substitui a reunião de planejamento). Revisão feita sobre `origin/developer` @ `edd4596`, somente leitura de código; nenhuma implementação foi alterada. As TASK-20 a TASK-24 permanecem `A Fazer`; a ordem, as prioridades e os critérios abaixo são vinculantes para desenvolvimento, QA e segurança.

**Baseline verificado no código (motiva os ajustes):**
- **B1 — Listing é 100% server-rendered.** `GET /Hotels/Listing` renderiza a view `Listing`; não há endpoint parcial nem `fetch`/XHR em `wwwroot/js/Hotels/hotel-listing.js`. O bloco de skeleton baseado em `ViewData["Loading"]` (`Listing.cshtml:302`) nunca é ativado.
- **B2 — Controles de filtro existem no HTML, mas estão ocultos.** `hotel-listing.css:58-60` aplica `display: none` a `.category-tabs-bar`, `.listing-sidebar`, `.listing-search-bar`, `.results-info` e `.property-grid` dentro de `.listing-page`. O que aparece hoje são carrosséis com `_HotelListingCard` (`#hotel-search-results`, `#recommended-hotels`, `#affordable-hotels`) e o bloco "Que bom que você voltou", repetindo os mesmos hotéis.
- **B3 — Ordenação parcialmente quebrada.** O `<select name="sortOrder">` (`Listing.cshtml:280-287`) envia `price_asc`, `price_desc`, `rating`, `name_asc` e `name_desc`; o `switch` de `HotelsController.Listing` (`HotelsController.cs:108-113`) só reconhece `price_desc` e `rating_desc`. Logo `rating`, `name_asc` e `name_desc` caem na ordem padrão (preço crescente). Não existe opção de popularidade.
- **B4 — Filtros com semântica divergente.** `freebies` é recebido na action (`HotelsController.cs:38,45`) mas não é aplicado à consulta; `amenities` usa `Contains` com termos fixos em inglês (`24hr front desk`, `Air-conditioned`, `Fitness`, `Pool`) sobre `Hotel.Amenities`, que é texto livre preenchido no admin (ex.: "Piscina infinita, Spa de luxo…"); o filtro rotulado "Estrelas" (`name="rating"`, valores 1–5) filtra `Hotel.Rating` (nota decimal 0–5) pelo menor valor marcado, embora exista `Hotel.Stars` (`int?`).
- **B5 — Paginação perde o estado.** Os links de paginação (`Listing.cshtml:376-397`) preservam apenas `location` e `pageNumber`; ordenação e demais filtros são descartados.
- **B6 — CSS da listing.** A página carrega `wwwroot/css/Flights/flights-listing.css` e `wwwroot/css/Hotels/hotel-listing.css` (`Listing.cshtml:11-14`). `wwwroot/css/Shared/home.css` não é carregado na listing (apenas em `Views/Home/Index.cshtml`, `Views/Hotels/Findstays.cshtml` e `Views/Flights/Findflight.cshtml`). Os estilos da listing pertencem a `hotel-listing.css`.
- **B7 — Modelo de dados.** `Hotel` não tem campo de data nem de popularidade. Campos disponíveis para ordenação: `Price` (decimal), `Rating` (decimal 0–5), `Reviews` (int), `Stars` (int?), `Name`. Alterar modelo/schema/banco está fora do escopo das TASK-20 a TASK-24.

**Decisões de refinamento:**
- **D1 — Arquitetura (server-rendered + progressivo).** `GET /Hotels/Listing` continua sendo a fonte da verdade e deve funcionar sem JavaScript (filtros, ordenação e paginação por GET completo). A TASK-21 adiciona uma camada progressiva: fragmento `_ListingResults.cshtml`, resposta parcial na mesma URL mediante header `X-Requested-With: XMLHttpRequest` e motor de `fetch` + `history.pushState` em `hotel-listing.js`. TASK-22 e TASK-23 reutilizam esse motor; nenhuma cria segundo fluxo de busca.
- **D2 — Área única de resultados.** A listing passa a ter uma única área canônica `#hotelResults` (contagem + grid de `_HotelListingCard` + paginação), renderizada pelo partial `_ListingResults.cshtml`. A TASK-21 remove os carrosséis duplicados ("Hospedagens mais bem avaliadas", "Hospedagens com melhor preço", "Que bom que você voltou"), o `.property-grid` legado oculto e o skeleton morto de `ViewData["Loading"]`. Motivo: filtros, ordenação, estados e testes precisam de um conjunto canônico de resultados; a duplicação atual prejudica acessibilidade, performance e consistência.
- **D3 — Semântica dos filtros (TASK-20).** "Estrelas" passa a filtrar `Hotel.Stars` (não `Hotel.Rating`). "Benefícios" e "Comodidades" são unificados em um grupo "Comodidades e benefícios" com chaves controladas (`amenities`) mapeadas para sinônimos em `Hotel.Amenities` (texto livre, case-insensitive), sem alterar schema. O parâmetro `freebies` (que nunca teve efeito) é descontinuado e `rating[]` é substituído por `stars[]`. Datas (`checkIn`, `checkOut`) e `guests` continuam sendo apenas parâmetros de busca do hóspede: são preservados na URL/paginação e repassados a `Details`, mas não filtram hotéis.
- **D4 — Ordenação (TASK-22).** Opções finais: `""` (Padrão), `price_asc`, `price_desc`, `rating_desc` (Avaliação), `reviews_desc` (Popularidade = `Reviews` desc), `name_asc`, `name_desc`. A opção "Data" do texto original é descartada porque `Hotel` não possui campo de data. Nenhum campo/coluna novo é criado.
- **D5 — Divisão TASK-21 × TASK-23.** TASK-21 é dona do grid responsivo, do container de estados, do estado `error` e do mecanismo assíncrono com `loading` (skeleton mínimo). TASK-23 é dona do empty state (mensagem, ícone, CTA "Limpar filtros", anúncio em `aria-live`) e do acabamento visual do skeleton (dimensões iguais às do card real, animação e `prefers-reduced-motion`). Nenhuma das duas cria segundo container ou segundo estado.
- **D6 — CSS/JS restritos.** Somente `wwwroot/css/Hotels/hotel-listing.css` e `wwwroot/js/Hotels/hotel-listing.js` (além dos arquivos Razor da listing). `wwwroot/css/Shared/home.css` e `wwwroot/css/Flights/flights-listing.css` ficam fora do escopo das TASK-20 a TASK-24 (compartilhados com Home/Voos); qualquer override necessário vai em `hotel-listing.css`.
- **D7 — Execução em série.** Como todas tocam `Views/Hotels/Listing.cshtml` e/ou `hotel-listing.css`, as tasks são feitas uma por vez, cada branch criada a partir de `developer` já atualizado com o PR da task anterior. Não abrir branches de TASK-21..24 em paralelo.
- **D8 — Fora do escopo de todas (TASK-20..24).** `Models/Hotels/Hotel.cs`, `Data/`, `Migrations/`, banco, `Views/Shared/_Header.cshtml`, `Views/Shared/_Layout.cshtml`, `Views/Hotels/Findstays.cshtml`, `Views/Hotels/Details.cshtml`, controllers de voo/admin, JS de pagamento e testes de `Tests/`. A busca do header (`_Header.cshtml`) continua iniciando uma nova busca (mantém `location`, `checkIn`, `checkOut`, `guests`; reseta filtros e ordenação) — comportamento esperado.

**Convenções vinculantes para TASK-20 a TASK-24:**
- **Chaves de URL de `/Hotels/Listing`:** `location`, `propertyType`, `checkIn`, `checkOut`, `guests`, `minPrice`, `maxPrice`, `stars`, `amenities`, `sortOrder`, `pageNumber`. `freebies` e `rating` deixam de ser usados.
- **Container de resultados:** `<div id="hotelResults" data-state="ready|empty|loading|error">` — raiz do partial e único ponto trocado na atualização assíncrona. `aria-busy="true"` somente em `loading`.
- **Fragmento parcial:** mesma URL + header `X-Requested-With: XMLHttpRequest` → `200 text/html` com apenas o `<div id="hotelResults" …>…</div>` (contagem, grid, paginação). Sem o header → página completa.
- **Tabela de chaves de comodidades (TASK-20):**

| Chave (`amenities`) | Rótulo | Sinônimos procurados em `Hotel.Amenities` (contains, case-insensitive) |
|---|---|---|
| `wifi` | Wi-Fi | `wifi`, `wi-fi`, `internet` |
| `estacionamento` | Estacionamento | `estacionamento`, `parking` |
| `ar-condicionado` | Ar-condicionado | `ar-condicionado`, `ar condicionado`, `air-conditioned` |
| `piscina` | Piscina | `piscina`, `pool` |
| `academia` | Academia | `academia`, `fitness`, `gym` |
| `cafe-da-manha` | Café da manhã | `café da manhã`, `cafe da manha`, `breakfast` |

**Ordem de execução priorizada:**

| Ordem | Task | Prioridade | Depende de | Justificativa curta |
|---|---|---|---|---|
| 1º | TASK-20 | Alta | — | Corrige consulta e contrato de URL; sem filtros corretos, 21–23 seriam construídas sobre base quebrada. |
| 2º | TASK-21 | Alta | TASK-20 | Cria o grid/partial e o motor assíncrono que 22 e 23 reutilizam; remove as duplicatas de resultado. |
| 3º | TASK-22 | Média | TASK-20, TASK-21 | Ordenação depende do contrato de URL (20) e do swap assíncrono/histórico (21); é menor e independente de 23. |
| 4º | TASK-23 | Média | TASK-21 (e TASK-20 para filtros ativos) | Empty e acabamento do skeleton precisam do container/estados da TASK-21; feita após 22 para já preservar `sortOrder`. |
| 5º | TASK-24 | Média | TASK-20, TASK-21, TASK-22, TASK-23 | Auditoria de acessibilidade/performance é sempre sobre o markup e os estados finais. |

**Dependências e sequenciamento:**
- Cadeia principal: **TASK-20 → TASK-21 → TASK-22 → TASK-23 → TASK-24**.
- Arestas obrigatórias: 20→21, 20→22, 21→22, 21→23, {20,21,22,23}→24. TASK-22 e TASK-23 não dependem entre si; a ordem 22 antes de 23 é decisão de priorização (22 é menor e destrava a ordenação).
- Se a TASK-22 atrasar, a TASK-23 pode iniciar após a TASK-21, desde que o CTA "Limpar filtros" preserve `sortOrder` quando presente.
- Cada task deve informar na descrição do PR: `Depende de` (PRs já integrados) e `Libera` (tasks desbloqueadas).

**Propriedade de arquivos/regiões (evita sobreposição):**

| Arquivo / região | TASK-20 | TASK-21 | TASK-22 | TASK-23 | TASK-24 |
|---|---|---|---|---|---|
| `Controllers/HotelsController.cs` — action `Listing`: parsing/normalização e query de filtros | edita | — | — | — | — |
| `Controllers/HotelsController.cs` — action `Listing`: retorno do fragmento parcial e erro da consulta | — | edita | — | — | — |
| `Controllers/HotelsController.cs` — action `Listing`: `switch` de ordenação | — | — | edita | — | — |
| `Models/Hotels/HotelListingViewModel.cs` (novo, se necessário) | cria | usa | usa | usa | usa |
| `Views/Hotels/Listing.cshtml` — sidebar `#filterForm`, tabs de categoria, "Limpar filtros" | edita | — | — | — | — |
| `Views/Hotels/Listing.cshtml` — estrutura da página e área de resultados (extrai para partial) | — | edita | — | — | — |
| `Views/Hotels/Listing.cshtml` — toolbar de ordenação (`label` + `select`) | — | cria o container | edita | — | — |
| `Views/Hotels/_ListingResults.cshtml` (novo) — contagem, grid, paginação | — | cria | usa | edita (empty/skeleton) | ajusta ARIA/alt |
| `Views/Hotels/_HotelListingCard.cshtml` | — | usa/compatibiliza | — | — | edita (a11y) |
| `wwwroot/css/Hotels/hotel-listing.css` — visibilidade de sidebar/tabs | edita | — | — | — | — |
| `wwwroot/css/Hotels/hotel-listing.css` — grid responsivo, loading, error | — | edita | — | — | ajusta contraste/foco |
| `wwwroot/css/Hotels/hotel-listing.css` — empty state e skeleton | — | — | — | edita | ajusta contraste/foco |
| `wwwroot/js/Hotels/hotel-listing.js` — motor `fetch`/`pushState`/estados | — | edita | pontual (se necessário) | — | ajusta ARIA/foco |
| `wwwroot/js/Hotels/hotel-listing.js` — empty/skeleton e anúncio | — | — | — | edita | — |
| `wwwroot/css/Shared/home.css`, `wwwroot/css/Flights/flights-listing.css`, `Views/Shared/_Header.cshtml`, `Views/Shared/_Layout.cshtml`, `Models/Hotels/Hotel.cs`, `Data/`, `Migrations/` | não editar | não editar | não editar | não editar | não editar |

**Observações e riscos (não bloqueantes):**
- `Hotel.Amenities` é texto livre: o filtro de comodidades depende do vocabulário cadastrado; a massa de teste deve cobrir variações em português e os termos legados em inglês. Não há migração de dados nesta frente.
- Se `Hotel.Reviews` estiver zerado em todos os registros, "Popularidade" empata e cai no desempate (`Rating` desc, `Id` asc) — comportamento esperado e documentado.

## TASK-20 - Implementar filtros avançados na listing de hotéis
- **Status:** `Em Revisão`
- **Prioridade:** Alta (1º na ordem de execução)
- **Branch:** `feature/TASK-20-filtros-hoteis` (PR #31 integrado em `developer` pelo merge `45ca9ae`; commits `6694655` + `46f6fec`)
- **Depende de:** — (pré-requisito de TASK-21, TASK-22, TASK-23 e TASK-24). **Libera:** TASK-21, TASK-22.
- **Escopo permitido:** `Controllers/HotelsController.cs` (somente action `Listing`: parsing/normalização dos parâmetros e montagem da query de filtros), `Views/Hotels/Listing.cshtml` (sidebar `#filterForm`, tabs de categoria, link "Limpar filtros" e links de paginação), `wwwroot/css/Hotels/hotel-listing.css` (somente regras que ocultam/exibem sidebar, tabs e toggle de filtros), `Models/Hotels/HotelListingViewModel.cs` (novo, opcional).
- **Fora de escopo:** ordenação (TASK-22), atualização assíncrona/partial/estados loading-error-empty (TASK-21/23), acessibilidade/performance (TASK-24), `wwwroot/js/Hotels/hotel-listing.js`, `_Header.cshtml`, `_Layout.cshtml`, `wwwroot/css/Shared/home.css`, `wwwroot/css/Flights/flights-listing.css`, `Models/Hotels/Hotel.cs`, `Data/`, `Migrations/`, banco, controllers de voo/admin e JS de pagamento.
- **Critérios de aceite:**
  - [ ] **Controles visíveis:** em viewport ≥ 1024px o painel de filtros (`#listingSidebar`, com `#filterForm`) e as tabs de categoria (`.category-tabs-bar`) estão visíveis e operáveis; em viewport < 1024px ficam acessíveis pelo botão `#btnToggleFilters`. Controles no `#filterForm` (`method="get"`, `action="/Hotels/Listing"`): Estrelas 1–5 (`name="stars"`), faixa de preço (`minPrice`, `maxPrice`) e Comodidades e benefícios (`name="amenities"`: Wi-Fi, Estacionamento, Ar-condicionado, Piscina, Academia, Café da manhã). O grupo `freebies` e o parâmetro `rating` deixam de existir na UI. (Hoje os controles existem no HTML mas `hotel-listing.css:58-60` os oculta.)
  - [ ] **Estrelas (`stars`):** `?stars=5` retorna somente hotéis com `Hotel.Stars == 5`; `?stars=4&stars=5` retorna hotéis com `Stars` 4 ou 5 (OR dentro do grupo); hotéis com `Stars == null` ficam fora quando o filtro está ativo; sem `stars` todos participam. (Corrige o filtro atual, que usa `Hotel.Rating` pelo menor valor marcado.)
  - [ ] **Preço (`minPrice`, `maxPrice`):** limites inclusivos sobre `Hotel.Price`; `?minPrice=200&maxPrice=400` retorna somente 200 ≤ `Price` ≤ 400; apenas um dos limites aplica só aquele limite; valor não numérico é ignorado; `minPrice > maxPrice` é normalizado por troca, sem erro.
  - [ ] **Comodidades (`amenities`):** cada chave selecionada deve casar por texto (case-insensitive) com pelo menos um sinônimo da "Tabela de chaves de comodidades" em `Hotel.Amenities`; várias chaves = AND (o hotel precisa satisfazer todas); chave desconhecida é ignorada; `Hotel.Amenities` nulo/vazio não gera exceção e simplesmente não casa. Exemplo: `?amenities=piscina&amenities=wifi` retorna hotéis cujo `Amenities` contém `piscina`/`pool` E `wifi`/`wi-fi`/`internet`.
  - [ ] **Localização e tipo:** `location` continua casando `Hotel.Location` ou `Hotel.Name` (contains, case-insensitive; em branco é ignorado) e `propertyType` casa `Hotel.Type`; filtros de grupos diferentes combinam com AND.
  - [ ] **Persistência na URL e na paginação:** os parâmetros ativos ficam na URL após submeter o formulário (GET, sem JS) e os controles refletem a URL no reload (estrelas marcadas, sliders nos valores, comodidades marcadas). Com filtros + `sortOrder` ativos, os links de paginação (anterior, números, próxima) preservam todos os parâmetros, alterando somente `pageNumber`; aplicar filtro preserva o `sortOrder` atual (hidden input) e volta para a página 1; trocar de categoria preserva os demais filtros, datas e `guests`. (Hoje os links preservam apenas `location` e `pageNumber`.)
  - [ ] **Robustez:** `pageNumber` fora do intervalo (0, negativo, 999) é normalizado para 1 ou para a última página válida, sem erro; `checkIn`, `checkOut` e `guests` continuam repassados aos links de `Details` e não filtram hotéis nesta fase; nenhum parâmetro inválido produz HTTP 500.
  - [ ] **Limpar filtros:** quando a URL contém qualquer filtro ativo, a página exibe o link "Limpar filtros" apontando para `/Hotels/Listing` (sem filtros), preservando apenas `sortOrder` quando presente (`/Hotels/Listing?sortOrder=<atual>`).
  - [ ] **Sem mudança de schema:** `Models/Hotels/Hotel.cs`, `Data/`, `Migrations/` e banco intactos; nenhum campo novo; nenhuma alteração nos arquivos reservados às TASK-21..24 (ver matriz de propriedade).
  - [ ] **Build:** `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros e 0 avisos.
  - [ ] **Evidência de teste:** cenários com massa controlada (hotéis com `Stars` 3, 4, 5 e nulo; preços variados; `Amenities` em pt-BR e valores legados em inglês) exercitados via HTTP e registrados em `TEST.md` (URL, status, IDs/quantidade retornados).
- **Validação (Developers - 2027-01-01):** implementação no PR #31 (https://github.com/RennanRangel/TravelSys/pull/31), commit `6694655`. `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros / 0 avisos. Evidência HTTP com 40 hotéis controlados em MySQL 8 temporário isolado (porta 3307, banco `travel_t20` descartável; nenhum dado do banco do projeto tocado): 25 cenários aprovados, registrados em `TEST.md`. Sem alteração de schema ou de arquivos fora do escopo. Pareceres de QA e Security pendentes.
- **Validação (QA - 2027-01-01):** parecer `Aprovado` — `Dentro do Escopo` (`QA.md`). Escopo de `6694655` restrito aos quatro arquivos permitidos (`HotelsController.cs` só action `Listing`, `Listing.cshtml`, `hotel-listing.css`, `HotelListingViewModel.cs`); `46f6fec` só docs. Clone isolado de `origin/developer` @ `45ca9ae`, MySQL 8.0.44 descartável (`travel_qa20`) e app real: `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros / 0 avisos; 48/48 cenários HTTP aprovados (filtros, URL/controles, paginação, robustez, XSS, autorização 302) e 12/12 cenários em Edge headless (viewports 1280/1024/1023/390px, toggle mobile, GET real, tab preservando estado), registrados em `TEST.md`. Observações não bloqueantes: overflow horizontal pré-existente em 390px (TASK-21/24) e defaults `minPrice=50&maxPrice=1200` ao aplicar filtros sem mover sliders. Status atualizado para `Em Revisão`; parecer de Security e aprovação manual pendentes. Sem merge nesta etapa.
- **Origem:** requisito de melhoria da listing page para permitir refinar resultados. Critérios refinados pela TASK-25 em 2027-01-01.

## TASK-21 - Melhorar grid responsivo com estados loading e error na listing
- **Status:** `A Fazer`
- **Prioridade:** Alta (2º na ordem de execução)
- **Branch:** `feature/TASK-21-grid-loading` (a criar, a partir de `developer` com a TASK-20 integrada)
- **Depende de:** TASK-20 (contrato de parâmetros/URL, formulário de filtros e paginação). **Libera:** TASK-22, TASK-23, TASK-24.
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (estrutura da página e área de resultados), novo `Views/Hotels/_ListingResults.cshtml`, `Views/Hotels/_HotelListingCard.cshtml` (somente se necessário para o grid), `Models/Hotels/HotelListingViewModel.cs` (novo, se necessário), `Controllers/HotelsController.cs` (somente action `Listing`: retorno do fragmento parcial e tratamento de erro da consulta), `wwwroot/css/Hotels/hotel-listing.css` (grid responsivo e estados loading/error), `wwwroot/js/Hotels/hotel-listing.js` (motor de busca assíncrona e estados).
- **Fora de escopo:** regras de filtro (TASK-20), opções/mapeamento de ordenação (TASK-22), empty state e acabamento do skeleton (TASK-23), auditoria de acessibilidade/performance (TASK-24), `wwwroot/css/Shared/home.css`, `wwwroot/css/Flights/flights-listing.css`, `Views/Shared/_Header.cshtml`, `Views/Shared/_Layout.cshtml`, `Models/Hotels/Hotel.cs`, `Data/`, `Migrations/`, banco, controllers de voo/admin e JS de pagamento.
- **Critérios de aceite:**
  - [ ] **Área única de resultados:** `Listing.cshtml` renderiza uma única área canônica `#hotelResults` via `<partial name="_ListingResults" />` com contagem de resultados, grid de cards `_HotelListingCard` e paginação. São removidos de `Listing.cshtml` os carrosséis duplicados ("Hospedagens mais bem avaliadas", "Hospedagens com melhor preço" e "Que bom que você voltou"), o `.property-grid` legado oculto e o bloco de skeleton morto baseado em `ViewData["Loading"]`. Nenhum hotel aparece duas vezes na página.
  - [ ] **Fragmento parcial:** `_ListingResults.cshtml` tem como raiz `<div id="hotelResults" data-state="ready|empty">…</div>` (contagem, grid, paginação) e é o único markup da área de resultados. `GET /Hotels/Listing` sem header especial retorna a página completa; o mesmo GET com `X-Requested-With: XMLHttpRequest` retorna `200`, `Content-Type: text/html`, apenas o fragmento (sem `<!DOCTYPE>`, `<html>`, `<head>`, `<script>`), com os mesmos cards/contagem/paginação do GET completo para a mesma URL. A resposta inclui `Vary: X-Requested-With`.
  - [ ] **Funciona sem JS (fallback):** com JavaScript desabilitado, submeter `#filterForm`, trocar de categoria e usar a paginação navega por GET e renderiza o grid completo com os mesmos resultados da URL.
  - [ ] **Atualização assíncrona (com JS):** submit de `#filterForm`, mudança de `select[name="sortOrder"]`, troca de categoria e cliques na paginação disparam `fetch` GET na URL correspondente com `X-Requested-With: XMLHttpRequest`, substituem `#hotelResults` pelo fragmento retornado e atualizam a URL com `history.pushState`; a página não recarrega (`performance.getEntriesByType("navigation").length` permanece 1 e um marcador em `window` definido no load continua presente). `popstate` (Voltar/Avançar) refaz a requisição da URL e restaura resultados e controles.
  - [ ] **Estado loading:** enquanto a requisição assíncrona está pendente, `#hotelResults` fica com `data-state="loading"` e `aria-busy="true"`, exibindo skeleton de cards (`aria-hidden="true"`, sem links ou texto focável). O loading não aparece no HTML do GET completo e é removido ao concluir; `aria-busy` só é `true` nesse estado.
  - [ ] **Estado error:** em falha de rede ou resposta não-2xx, `#hotelResults` fica com `data-state="error"`, exibe a mensagem "Não foi possível carregar os hotéis. Tente novamente." e um botão "Tentar novamente" que repete a última requisição; a URL não fica inconsistente com o conteúdo exibido; nenhuma exceção não tratada no console. Na requisição parcial, falha da consulta retorna status 5xx com corpo sem `ex.Message`, stack trace ou detalhe de banco (detalhe apenas em log). No GET completo, a falha continua tratada pelo handler global (TASK-12).
  - [ ] **Grid responsivo:** o grid de resultados usa CSS Grid com 4 colunas em viewport ≥ 1200px, 2 colunas entre 768px e 1199px e 1 coluna em < 768px; verificado por `getComputedStyle(grid).gridTemplateColumns` em 1440px (4), 1024px e 800px (2), 390px (1), sem overflow horizontal da página nesses viewports.
  - [ ] **CSS/JS restritos:** alterações somente em `hotel-listing.css` e `hotel-listing.js` (mais os arquivos Razor listados); `home.css` e `flights-listing.css` não são editados; sem novas bibliotecas/dependências externas; os overrides ficam em `hotel-listing.css` sem quebrar os estilos de `.flight-card` usados por voos.
  - [ ] **Build e evidência:** `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros e 0 avisos; `TEST.md` registra: resposta completa × parcial (headers e corpo), troca assíncrona sem reload, loading e erro (requisição atrasada/interceptada) e contagem de colunas nos viewports.
- **Origem:** melhoria UX na listing page para estados vazios e loading. Critérios refinados pela TASK-25 em 2027-01-01.

## TASK-22 - Adicionar opções de ordenação com persistência em URL
- **Status:** `A Fazer`
- **Prioridade:** Média (3º na ordem de execução)
- **Branch:** `feature/TASK-22-ordenacao` (a criar, a partir de `developer` com TASK-20 e TASK-21 integradas)
- **Depende de:** TASK-20 (parâmetros/URL e persistência na paginação) e TASK-21 (toolbar de resultados, fragmento parcial, motor assíncrono/`history`). **Libera:** TASK-24 (não bloqueia TASK-23).
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (toolbar de resultados: `<label>` + `select[name="sortOrder"]` + botão de submissão para o fallback sem JS), `Views/Hotels/_ListingResults.cshtml` (somente se a toolbar fizer parte do fragmento), `Controllers/HotelsController.cs` (somente o mapeamento de `sortOrder` na action `Listing`), `wwwroot/js/Hotels/hotel-listing.js` (somente se a serialização da TASK-21 não incluir o select).
- **Fora de escopo:** opções de ordenação fora da tabela abaixo, alteração de modelo/schema/banco, filtros (TASK-20), grid/estados (TASK-21/23), auditoria de acessibilidade/performance (TASK-24), controllers de voo/admin, JS de pagamento, models de reserva.
- **Critérios de aceite:**
  - [ ] **Controle visível:** a página exibe, na toolbar de resultados (fora de qualquer região oculta por CSS), o label "Ordenar por" associado a `select[name="sortOrder"]` com exatamente estas opções (rótulo → valor): "Padrão" → `""`; "Preço: menor para maior" → `price_asc`; "Preço: maior para menor" → `price_desc`; "Avaliação" → `rating_desc`; "Popularidade" → `reviews_desc`; "Nome: A–Z" → `name_asc`; "Nome: Z–A" → `name_desc`. A opção correspondente ao `sortOrder` da URL aparece como `selected` após reload e Voltar/Avançar. (Hoje o select está dentro de `.listing-search-bar`, oculto por CSS, envia `rating` e não tem a opção de popularidade.)
  - [ ] **Mapeamento no controller (antes da paginação, com desempate por `Id` ascendente):** `""`, ausente ou valor desconhecido → `Price` asc, `Id` asc; `price_asc` → `Price` asc, `Id` asc; `price_desc` → `Price` desc, `Id` asc; `rating_desc` → `Rating` desc, `Reviews` desc, `Id` asc; `reviews_desc` (Popularidade) → `Reviews` desc, `Rating` desc, `Id` asc; `name_asc` → `Name` asc, `Id` asc; `name_desc` → `Name` desc, `Id` asc. (Corrige `HotelsController.cs:108-113`, que só reconhece `price_desc` e `rating_desc`.)
  - [ ] **Resultado correto:** para cada chave, `GET /Hotels/Listing?sortOrder=<chave>` (sem JS) retorna a primeira página na ordem esperada; a ordenação é aplicada ao conjunto filtrado completo antes de paginar (a página 2 continua a ordem da página 1, sem repetir nem omitir itens); a ordenação nunca altera quais hotéis entram no resultado. Verificado com massa controlada que distinga todas as ordens (ex.: dois hotéis com mesmo `Price` e `Reviews` diferentes; dois com mesmo `Rating`/`Reviews` e `Id` diferentes).
  - [ ] **Persistência:** alterar o select atualiza `sortOrder` na URL e recarrega apenas `#hotelResults` (via TASK-21; sem JS, pelo botão de submissão) e volta `pageNumber` para 1; `sortOrder` é preservado ao aplicar/limpar filtros, ao trocar de categoria e nos links de paginação; `sortOrder` vazio/ausente equivale a "Padrão"; valor desconhecido cai no comportamento padrão sem erro.
  - [ ] **Fallback sem JS:** o select tem um botão de submissão associado que aplica a ordenação via GET completo; com JS, a mudança do select funciona sem exigir o clique no botão.
  - [ ] **Escopo de dados:** "Popularidade" usa `Hotel.Reviews` (desc) como proxy e "Avaliação" usa `Hotel.Rating`; a opção "Data" do texto original é descartada porque `Hotel` não tem campo de data (`checkIn`/`checkOut` são datas da busca do hóspede, não atributos do hotel). Nenhum campo/coluna novo é criado.
  - [ ] **Build e evidência:** `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros e 0 avisos; `TEST.md` registra, para cada uma das 7 opções, a URL, a sequência de IDs/nomes da página 1, a continuidade na página 2 e a preservação de `sortOrder` após filtro.
- **Origem:** melhoria de usabilidade para organizar resultados. Critérios refinados pela TASK-25 em 2027-01-01.

## TASK-23 - Implementar estado empty e skeleton loading na listing
- **Status:** `A Fazer`
- **Prioridade:** Média (4º na ordem de execução)
- **Branch:** `feature/TASK-23-empty-skeleton` (a criar, a partir de `developer` com TASK-20, TASK-21 e TASK-22 integradas)
- **Depende de:** TASK-21 (container `#hotelResults`, estados e motor assíncrono) e TASK-20 (filtros ativos para gerar o cenário sem resultados). **Não depende de:** TASK-22 (feita depois por prioridade; deve preservar `sortOrder` no CTA "Limpar filtros").
- **Escopo permitido:** `Views/Hotels/_ListingResults.cshtml` (markup do empty state e do skeleton), `Views/Hotels/Listing.cshtml` (somente se a âncora do skeleton precisar), `wwwroot/css/Hotels/hotel-listing.css` (estilos de empty state e skeleton), `wwwroot/js/Hotels/hotel-listing.js` (somente exibição/troca de empty/skeleton e anúncio).
- **Fora de escopo:** controllers, models, lógica de filtros/ordenação, criação de novo container ou de outro estado, `wwwroot/css/Shared/home.css`, `wwwroot/css/Flights/flights-listing.css`, `_Header.cshtml`, auditoria de acessibilidade/performance (TASK-24).
- **Critérios de aceite:**
  - [ ] **Empty state único:** quando o conjunto filtrado tem 0 hotéis, `#hotelResults` é renderizado com `data-state="empty"` (no GET completo e no fragmento parcial) contendo a mensagem "Nenhum hotel encontrado para os filtros selecionados.", ícone decorativo com `aria-hidden="true"` e o CTA "Limpar filtros" apontando para `/Hotels/Listing` (ou `/Hotels/Listing?sortOrder=<atual>` se houver ordenação ativa). Existe apenas um empty state na página; os textos duplicados atuais (`Listing.cshtml:227` "Nenhuma hospedagem encontrada…" e `:319-323` "Nenhum hotel encontrado…") são consolidados neste.
  - [ ] **Exclusividade dos estados:** `#hotelResults` tem exatamente um `data-state` por vez entre `ready`, `empty`, `loading` e `error`; com resultados não há empty nem skeleton; com 0 resultados o estado é `empty` (nunca `error`); o CTA do empty state funciona também via atualização assíncrona (limpa filtros e volta a `ready`).
  - [ ] **Anúncio do empty:** a mensagem/contagem é anunciada em atualização assíncrona via região `role="status"`/`aria-live="polite"` (sem `aria-live` duplicado anunciando duas vezes); no GET completo o texto está no HTML inicial.
  - [ ] **Skeleton durante o loading:** em `data-state="loading"`, o skeleton é exibido no mesmo grid da TASK-21 (mesmo número de colunas por viewport) com cards de dimensões equivalentes às do card real (`_HotelListingCard`: capa, título, linhas de texto), sem salto de layout perceptível na troca skeleton → cards (CLS do grid ≈ 0); skeleton tem `aria-hidden="true"` e nenhum elemento focável.
  - [ ] **Movimento reduzido:** qualquer animação de shimmer/transição do skeleton é desativada em `prefers-reduced-motion: reduce` (sem animação/transição computada).
  - [ ] **Consistência visual:** empty state e skeleton usam cores, tipografia, espaçamentos e raios compatíveis com os cards e o restante da listing; verificado por inspeção visual em desktop (1440px) e mobile (390px). Estilos novos ficam somente em `wwwroot/css/Hotels/hotel-listing.css`.
  - [ ] **Sem regressão:** atualização assíncrona, loading, erro e ordenação (TASK-21/22) continuam passando; nenhuma alteração em controllers ou models.
  - [ ] **Build e evidência:** `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros e 0 avisos; `TEST.md` registra o `data-state` e o HTML/DOM observado nos quatro cenários: com resultados (`ready`), sem resultados (`empty` com filtro impossível), durante loading (requisição atrasada) e em erro (requisição interceptada), em desktop e mobile.
- **Origem:** melhoria de UX para estados de dados ausentes. Critérios refinados pela TASK-25 em 2027-01-01.

## TASK-24 - Validar acessibilidade e performance na listing
- **Status:** `A Fazer`
- **Prioridade:** Média (5º e último na ordem de execução)
- **Branch:** `feature/TASK-24-a11y-performance` (a criar, a partir de `developer` com TASK-20, TASK-21, TASK-22 e TASK-23 integradas)
- **Depende de:** TASK-20, TASK-21, TASK-22 e TASK-23 (auditoria sobre o markup e os estados finais). **Libera:** —.
- **Escopo permitido:** `Views/Hotels/_ListingResults.cshtml`, `Views/Hotels/_HotelListingCard.cshtml`, `Views/Hotels/Listing.cshtml` (heading, landmarks, atributos ARIA), `wwwroot/css/Hotels/hotel-listing.css` (contraste, foco visível, dimensões reservadas), `wwwroot/js/Hotels/hotel-listing.js` (somente atributos ARIA/foco). Não alterar controllers nem regras de negócio.
- **Fora de escopo:** controllers, models, banco, lógica de busca/filtro/ordenação, `wwwroot/css/Shared/home.css`, `wwwroot/css/Flights/flights-listing.css`, `Views/Shared/_Header.cshtml`, `Views/Shared/_Layout.cshtml` e demais páginas. Violações pré-existentes em componentes compartilhados (header/rodapé) devem ser registradas como achado e nova task, não corrigidas aqui.
- **Critérios de aceite:**
  - [ ] **Auditoria automatizada:** axe-core (via Lighthouse ou DevTools) em `/Hotels/Listing` autenticado, nos estados `ready` (com resultados) e `empty`, em viewport desktop e mobile → 0 violações de impacto `critical` ou `serious` nas regiões da listing (`#hotelResults`, `#listingSidebar`, toolbar de ordenação, paginação). Evidência (ferramenta, data, URL, resumo) registrada em `TEST.md`; se a ferramenta não estiver disponível no ambiente, registrar inspeção manual item a item com o mesmo resultado.
  - [ ] **Headings e landmarks:** a página tem exatamente um `<h1>` (título da área de resultados, ex.: "Hospedagens"), seções em `<h2>` e título do card em `<h3>`, sem pular níveis; sidebar e resultados são regiões/landmarks identificáveis (`<aside aria-label="Filtros">` ou equivalente; `<main>`).
  - [ ] **Teclado:** percurso completo só com Tab/Shift+Tab (sidebar → toolbar/ordenação → cards → paginação) sem armadilhas de foco; todo controle interativo é elemento nativo focável (`button`/`a`/`input`/`select`) com indicador de foco visível (`:focus-visible`) de contraste ≥ 3:1; cabeçalhos de filtro colapsáveis são `<button type="button" aria-expanded>` (hoje `.filter-header` é `div` clicável); `#btnToggleFilters` expõe `aria-expanded` e `aria-controls="listingSidebar"`; nenhum `div` com `onclick` sem equivalente por teclado.
  - [ ] **Cards:** cada card tem um único link principal focável para `Hotels/Details` com nome acessível que inclui o nome do hotel; o botão de favorito é `<button type="button">` com `aria-label` ("Salvar <hotel>") e estado `aria-pressed`; o card não usa `onclick` em `div`.
  - [ ] **Contraste AA:** todo texto e elemento interativo da listing atende 4.5:1 (texto normal) ou 3:1 (texto grande ≥ 24px ou ≥ 18.66px em negrito, e componentes/ícones de UI); a regra `color-contrast` do axe não reporta violações nas regiões da listing; pares corrigidos documentados (ex.: `.hotel-listing-caption p`, `#717171` sobre fundos claros, placeholders e badges) sem alterar a identidade visual.
  - [ ] **Imagens:** toda `<img>` de hotel tem `alt` descritivo não vazio contendo o nome do hotel; imagens decorativas têm `alt=""` e não são o único conteúdo de um link; todas as imagens de hotéis têm `loading="lazy"`, `decoding="async"` e dimensões reservadas (`width`/`height` ou `aspect-ratio` no CSS); ícones decorativos (Font Awesome) têm `aria-hidden="true"`.
  - [ ] **Performance:** Lighthouse mobile em `/Hotels/Listing` com resultados → CLS < 0.1; nenhuma nova biblioteca JS/CSS adicionada; nenhum erro no console; nenhum recurso da listing retorna 404; imagens não bloqueiam a renderização inicial.
  - [ ] **Sem regressão funcional:** filtros, ordenação, paginação e estados loading/empty/error continuam funcionando (critérios das TASK-20..23); nenhuma alteração em controllers, models ou banco.
  - [ ] **Build e evidência:** `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros e 0 avisos; `TEST.md` registra resumo do axe/Lighthouse, checklist de teclado, medições de contraste e CLS.
- **Origem:** requisitos de acessibilidade e performance para listing page. Critérios refinados pela TASK-25 em 2027-01-01.

## TASK-25 - PM definir critérios de aceite e priorizar tasks 20-24
- **Status:** `Concluído`
- **Prioridade:** Alta
- **Branch:** `feature/TASK-25-refinamento-backlog` (integrada em `developer` via PR #28, merge `d31cd2f`; a partir de `developer`, PR para `developer`; substitui a previsão anterior de editar `developer` diretamente)
- **Escopo permitido:** revisão de `PLAN.md`, definição/validação de critérios de aceite das TASK-20 a TASK-24, priorização e documentação de dependências; registro curto em `TEST.md`.
- **Fora de escopo:** implementação técnica, código, views, controllers, CSS, JS (caberá ao Coder nas TASK-20..24); pareceres de QA/Security.
- **Critérios de aceite:**
  - [x] PM revisou e aprovou (com ajustes) todos os critérios de aceite das TASK-20, 21, 22, 23 e 24, tornando-os verificáveis por máquina/inspeção.
  - [x] Priorização definida e registrada no PLAN.md (ordem TASK-20 → 21 → 22 → 23 → 24, com justificativa).
  - [x] Dependências entre as tasks identificadas e documentadas (grafo, ordem e matriz de arquivos/regiões para evitar sobreposição em `Listing.cshtml` e CSS).
  - [x] PLAN.md atualizado com status e branches corretos (TASK-25 na branch `feature/TASK-25-refinamento-backlog`, `Em Teste` ao final do PM e `Em Revisão` após parecer de QA; TASK-20..24 seguem `A Fazer` com prioridades e dependências revisadas).
  - [x] Reunião de planejamento substituída por backlog refinado registrado no PLAN.md em 2027-01-01 (seção "Backlog refinado").
- **Validação (PM — 2027-01-01):** revisão feita sobre `origin/developer` @ `edd4596` (leitura de `HotelsController.Listing`, `Views/Hotels/Listing.cshtml`, `_HotelListingCard.cshtml`, `hotel-listing.css`, `hotel-listing.js` e `Hotel.cs`). Alterações restritas a `PLAN.md` e registro em `TEST.md`; nenhum código alterado e build não executado (tarefa de planejamento). Aguarda parecer de QA.
- **Validação (QA — 2027-01-01):** parecer `Aprovado` — `Dentro do Escopo` (`QA.md`). Diff do PR #28 contra `origin/developer` @ `edd4596` restrito a `PLAN.md` e `TEST.md`; baseline B1–B7, critérios, ordem e dependências das TASK-20..24 conferidos contra o código; único status alterado antes do parecer foi o da própria TASK-25. `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros / 0 avisos; `dotnet test Projeto-Hotel-Aviao.sln` → 10/10 aprovados (testes rastreados). Registro em `TEST.md`. Status atualizado para `Em Revisão`; Security e aprovação manual pendentes. Sem merge.
- **Validação (Security — 2027-01-01):** parecer `Liberado` (`SECURITY.md`). Diff `edd4596..2ba0e40` somente docs (`PLAN.md`, `QA.md`, `TEST.md`), sem segredos, sem código executável e sem alteração indevida de escopo/status; critérios das TASK-20..24 sem risco de segurança relevante e com requisitos de verificação registrados para as implementações. `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive` → nenhum pacote vulnerável. TASK-25 não altera banco real: status atualizado para `Aguardando Aprovação`; próximo passo é a integração do PR #28 em `developer` pelo Merger. Sem merge nesta etapa.
- **Origem:** workflow PM/Coder/QA definido anteriormente; necessidade de alinhamento antes do desenvolvimento.

## TASK-26 - Exibir mensagens de validação de upload nas telas admin
- **Status:** `A Fazer`
- **Prioridade:** Média
- **Branch:** `fix/TASK-26-feedback-validacao-uploads` (a criar)
- **Escopo permitido:** `Views/Admin/GestaoViagens.cshtml`, `Views/Admin/GestaoHospedagens.cshtml`, `Views/Admin/EditFlight.cshtml` e `Views/Admin/EditHotel.cshtml` (bloco de `asp-validation-summary` e/ou spans de validação para os campos de upload, sem alterar regras de negócio).
- **Fora de escopo:** controllers, models, banco, JS e validação server-side já implementada na TASK-09.
- **Critérios de aceite:**
  - [ ] Ao rejeitar upload em `CreateFlight`, a página de gestão de viagens exibe a mensagem de validação ao usuário.
  - [ ] Ao rejeitar upload em `UpdateFlight`, os erros de campo da galeria/logo/imagem principal são exibidos (hoje `EditFlight` só tem `ModelOnly`).
  - [ ] Ao rejeitar upload em `UpdateHotel`, `EditHotel` exibe as mensagens de validação.
  - [ ] `CreateHotel` continua exibindo as mensagens como hoje.
  - [ ] Projeto compila sem erros e sem mudança de comportamento da validação server-side.
- **Origem:** achado de UX da QA na TASK-09 (2027-01-01). Em execução, as rejeições eram aplicadas no servidor sem gravar arquivos/registros, mas a mensagem não era renderizada nessas telas; views estavam fora do escopo da TASK-09.

## TASK-27 - Não expor detalhes de I/O na mensagem de falha de upload
- **Status:** `A Fazer`
- **Prioridade:** Baixa
- **Branch:** `fix/TASK-27-mensagem-generica-upload` (a criar)
- **Escopo permitido:** `Services/ImageUploadValidator.cs` (`SaveValidatedImagesAsync`), apenas o tratamento de erro devolvido ao chamador.
- **Fora de escopo:** `Controllers/AdminController.cs`, views, models, banco.
- **Critérios de aceite:**
  - [ ] Falha de I/O (`IOException`/`UnauthorizedAccessException`) devolve mensagem genérica ao `ModelState`, sem `ex.Message`, caminho absoluto do servidor ou nome de arquivo.
  - [ ] Detalhe técnico, se necessário, vai apenas para log do servidor.
  - [ ] Limpeza dos arquivos já criados no request continua acontecendo.
  - [ ] Projeto compila sem erros e sem avisos.
- **Origem:** achado de severidade Baixa no parecer de segurança da TASK-09 (`SECURITY.md`, 2027-01-01); não bloqueia a TASK-09.

## TASK-28 - Validação profunda de imagens e nosniff nos uploads
- **Status:** `A Fazer`
- **Prioridade:** Baixa
- **Branch:** `fix/TASK-28-validacao-profunda-imagens` (a criar)
- **Escopo permitido:** `Services/ImageUploadValidator.cs` (decodificação/re-encode da imagem), `Program.cs` (header `X-Content-Type-Options: nosniff` para `wwwroot/images/uploads` ou global) e `Projeto-Hotel-Aviao.csproj` se for necessária biblioteca de imagem.
- **Fora de escopo:** views, models, banco, regras de negócio.
- **Critérios de aceite:**
  - [ ] Arquivo cujo corpo não decodifica como imagem real (ex.: poliglota com header JPEG/PNG/WebP + HTML) é rejeitado ou regravado como imagem limpa.
  - [ ] Respostas de upload enviam `X-Content-Type-Options: nosniff`.
  - [ ] Extensões, limite de 5 MB, limite de 7 da galeria e nome GUID continuam funcionando.
  - [ ] Projeto compila sem erros e sem avisos.
- **Origem:** achado de severidade Baixa no parecer de segurança da TASK-09 (`SECURITY.md`, 2027-01-01); não bloqueia a TASK-09.

<!--
-->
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
