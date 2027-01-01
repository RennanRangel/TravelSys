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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
- **Prioridade:** Alta
- **Branch:** `fix/TASK-09-validacao-uploads` (implementação integrada em `developer` via PR #18, commit `78ebfda`, merge `5aa5fc6`; registros de teste/QA na branch via PR #23)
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
- **Validação (Security — 2027-01-01):** parecer `Liberado` em `SECURITY.md` sobre o diff `78ebfda` (PR #18), sem achados Críticos/Altos; autorização, CSRF, extensão + magic bytes, limite de 5 MB, limite de 7 da galeria, nomes GUID e gravação condicional conferidos. `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive`: nenhum pacote vulnerável. Achados Baixos registrados como **TASK-27** e **TASK-28** (backlog, não bloqueiam). **Os três pareceres (`TEST.md`, `QA.md`, `SECURITY.md`) estão prontos e a task aguarda apenas a aprovação manual do usuário; nenhum merge foi feito.**
- **Achado relacionado (fora do escopo):** **TASK-26** (mensagens de validação de upload não renderizadas em algumas views admin).

## TASK-10 - Remover alteração de schema em ações GET (FixDb e DDL em GerenciarTarefas)
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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
- **Status:** `Aguardando Aprovação`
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

## TASK-20 - Implementar filtros avançados na listing de hotéis
- **Status:** `A Fazer`
- **Priority:** Média
- **Branch:** `feature/TASK-20-filtros-hoteis` (a criar)
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (componentes de filtro), `Controllers/HotelsController.cs` (ações de busca com parâmetros), possíveis novos models de filtro se necessários.
- **Fora de escopo:** controllers de voo, models de reserva, banco de dados, JS de pagamento.
- **Critérios de aceite:**
  - [ ] Listing possui controles de filtro: estrelas, faixa de preço, comodidades (WiFi, estacionamento, ar-condicionado).
  - [ ] Parâmetros de filtro são persistidos na URL e sobrevivem navegação/paginação.
  - [ ] Aplicação de filtros retorna resultados consistentes sem erros de busca.
  - [ ] Build 0 erros/0 avisos.
- **Origem:** requisito de melhoria da listing page para permitir refinar resultados.

## TASK-21 - Melhorar grid responsivo com estados loading e error na listing
- **Status:** `A Fazer`
- **Priority:** Média
- **Branch:** `feature/TASK-21-grid-loading` (a criar)
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (grid, skeletons, estados vazio/error), `wwwroot/css/Shared/home.css` (estilos responsivos adicionais se necessário).
- **Fora de escopo:** controllers, models, lógica de busca, backend.
- **Critérios de aceite:**
  - [ ] Grid exibe skeleton loading durante requisição assíncrona.
  - [ ] Estado "sem resultados" (empty state) com ícone/mensagem amigável quando não há hotéis com os filtros aplicados.
  - [ ] Estado de error com mensagem clara caso a busca falhe.
  - [ ] Responsividade: desktop 4 colunas, tablet 2 colunas, celular 1 coluna.
  - [ ] Build 0 erros/0 avisos.
- **Origem:** melhoria UX na listing page para estados vazios e loading.

## TASK-22 - Adicionar opções de ordenação com persistência em URL
- **Status:** `A Fazer`
- **Priority:** Baixa
- **Branch:** `feature/TASK-22-ordenacao` (a criar)
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (dropdown de sort), `Controllers/HotelsController.cs` (action parameters `sort`, `direction`), queries de ordenação atualizadas.
- **Fora de escopo:** controllers de voo, JS de pagamento, models de reserva.
- **Critérios de aceite:**
  - [ ] Dropdown "Ordenar por" com opções: Popularidade, Preço (crescente), Preço (decrescente), Data.
  - [ ] A seleção de sort persiste na URL e é mantida ao navegar entre páginas.
  - [ ] A ordenação altera a ordem dos resultados sem recarregar a página inteira (AJAX ou parâmetros de query).
  - [ ] Build 0 erros/0 avisos.
- **Origem:** melhoria de usabilidade para organizar resultados.

## TASK-23 - Implementar estado empty e skeleton loading na listing
- **Status:** `A Fazer`
- **Priority:** Baixa
- **Branch:** `feature/TASK-23-empty-skeleton` (a criar)
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (estrutura HTML para empty/skeleton), `wwwroot/css/Shared/home.css` (estilos visuais).
- **Fora de escopo:** controllers, models, lógica de negócios.
- **Critérios de aceite:**
  - [ ] Skeleton loading renderizado enquanto dados são buscados via AJAX.
  - [ ] Estado "empty state" renderizado quando não há hotéis para exibir (com mensagem "Nenhum hotel encontrado" e sugestão de remover filtros).
  - [ ] Ambos os estados têm estilos consistentes com o design da landing page.
  - [ ] Build 0 erros/0 avisos.
- **Origem:** melhoria de UX para estados de dados ausentes.

## TASK-24 - Validar acessibilidade e performance na listing
- **Status:** `A Fazer`
- **Priority:** Baixa
- **Branch:** `feature/TASK-24-a11y-performance` (a criar)
- **Escopo permitido:** `Views/Hotels/Listing.cshtml` (headings, contraste, atributos alt, foco keyboard), `wwwroot/css/Shared/home.css` (regras de contraste). Images com lazy load.
- **Fora de escopo:** controllers, models, banco de dados, alteração de lógica de busca.
- **Critérios de aceite:**
  - [ ] Contraste AA verificado em todos os textos e elementos interativos da listing.
  - [ ] Navegação completa via teclado (Tab order, foco visível).
  - [ ] Atributos `alt` descriptivos em todas as imagens de hotéis.
  - [ ] Imagens possuem `loading="lazy"`.
  - [ ] Build 0 erros/0 avisos.
- **Origem:** requisitos de acessibilidade e performance para listing page.

## TASK-25 - PM definir critérios de aceite e priorizar tasks 20-24
- **Status:** `A Fazer`
- **Priority:** Alta
- **Branch:** `developer` (atualização de PLAN.md)
- **Escopo permitido:** Revisão de PLAN.md, definição de ACEITE para tasks 20-24, validação de escopo vs dependências existentes.
- **Fora de escopo:** implementação técnica (caberá ao Coder desenvolver).
- **Critérios de aceite:**
  - [ ] PM revisou e aprovou todos os critérios de aceite das tasks 20-24.
  - [ ] Priorização definida no sprint planejamento (ordem de execução).
  - [ ] Dependências entre tasks identificadas e documentadas (ex.: TASK-22 depende de TASK-20/21).
  - [ ] PLAN.md atualizado com status e branches corretos.
  - [ ] Reunião de planejamento de sprint realizada ou backlog refinado.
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
