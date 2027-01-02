# QA.md - Qualidade e Escopo

## TASK-01 - Restringir acesso ao ticket de voo ao próprio usuário
- **PR / Task:** `fix/TASK-01-ticket-voo-autorizacao`
- **Escopo:** `Dentro do Escopo`
- **Veredito:** `Aprovado`

### Conferência diff × PLAN.md × TEST.md
- Único arquivo alterado: `Controllers/FlightsController.cs`.
- Única ação alterada: `Ticket` — adiciona filtro por `UserId`/`UserEmail` do usuário autenticado e troca o fallback `flight-ticket` por redirecionamento para `Account/Index?tab=bookings` com `TempData["ErrorMessage"]`.
- Nada além do escopo foi tocado (sem views, models, rotas ou banco).
- TEST.md registra todos os cenários de aceite aprovados no app real.

### Observações
- Nenhuma mudança de layout, HTML, CSS ou JavaScript — sem impacto de responsividade ou acessibilidade.
- A mensagem usa `TempData["ErrorMessage"]`, a mesma convenção já usada em `HotelsController.Ticket`; a tela de conta não renderiza esse TempData atualmente (comportamento herdado), mas o redirecionamento seguro ocorre.
- Observação fora do escopo: `Account/Index` filtra reservas por `b.UserId == user.Id || b.UserEmail == user.Email`; o ticket segue a mesma regra, mantendo consistência.

## TASK-02 - Reforçar autorização e proteção CSRF em ações de escrita
- **PR / Task:** `fix/TASK-02-protecao-escrita-csrf`
- **Escopo:** `Dentro do Escopo`
- **Veredito:** `Aprovado`

### Conferência diff × PLAN.md × TEST.md
- Arquivos alterados: `Controllers/AccountController.cs` (+3 atributos), `Controllers/FlightsController.cs` (+2 atributos), `Controllers/HotelsController.cs` (+1 atributo) — exatamente o escopo permitido.
- Sem alteração de regras de negócio, views, JS, models ou rotas.
- TEST.md confirma: anônimo bloqueado em `CompletePayment`; usuário comum bloqueado em `Flights/Create` e `Hotels/Create`; admin continua podendo criar; `UpdateProfile` e os dois `Delete*Booking` rejeitam sem token e funcionam com token.

### Observações
- O JS `wwwroot/js/Account/account.js` já envia o header `RequestVerificationToken`, portanto o fluxo real de perfil/exclusão não quebra (confirmado em execução).
- Os GETs `Flights/Create` e `Hotels/Create` continuam públicos (apenas renderizam formulário); a proteção pedida era sobre as ações POST. Se quiser restringir também os GETs, abrir task própria.
- Sem impacto de UX, responsividade ou acessibilidade (apenas atributos de autorização/antiforgery).

## TASK-03 - Impedir redirecionamento aberto no controller de cartões
- **PR / Task:** `fix/TASK-03-redirecionamento-cartao`
- **Escopo:** `Dentro do Escopo`
- **Veredito:** `Aprovado`

### Conferência diff × PLAN.md × TEST.md
- Único arquivo alterado: `Controllers/CardsController.cs`.
- `AddCard` e `DeleteCard` passam por `RedirectToLocal`, que só aceita `Url.IsLocalUrl`; fallback `RedirectToAction("Index","Account", new { tab = "payments" })`.
- Exceção ao salvar cartão agora exibe mensagem genérica.
- TEST.md confirma URLs externas/protocolo-relativo caindo em `/Account?tab=payments`, URL local preservada, cartão removido corretamente e persistência só dos 4 últimos dígitos.

### Observações
- O fallback gera `/Account?tab=payments` (ação default omitida pela rota), URL local válida que abre a aba de pagamentos.
- Sem mudança de views/CSS/JS — sem impacto de UX visual, responsividade ou acessibilidade.
- Observação fora do escopo (pré-existente): formulário ainda envia o número completo do cartão ao servidor, que persiste apenas os 4 últimos dígitos; recomenda-se tokenização por gateway em produção.

## TASK-05 - Corrigir aviso de possível referência nula em UpdateProfile
- **PR / Task:** `fix/TASK-05-aviso-nulidade-perfil`
- **Escopo:** `Dentro do Escopo`
- **Veredito:** `Aprovado`

### Conferência diff × PLAN.md × TEST.md
- Único arquivo alterado: `Controllers/AccountController.cs`, uma única linha adicionada na ação `UpdateProfile` (checagem de nulo após `FindByIdAsync`).
- Build final com 0 erros e 0 avisos; fluxo normal de `UpdateProfile` validado em TEST.md.

### Observações
- Sem impacto de UX, responsividade ou acessibilidade.

## TASK-07 - Remover credenciais padrão do seed de administradores
- **PR / Task:** `fix/TASK-07-seed-sem-credenciais-padrao` (PR #6, aberto, não integrado)
- **Escopo:** `Dentro do Escopo`
- **Veredito:** `Aprovado`

### Conferência diff × PLAN.md × TEST.md
- Arquivos alterados: `Data/DbInitializer.cs` e `README.md` — exatamente o escopo permitido (`Program.cs` não foi necessário).
- `Data/DbInitializer.cs`: removidos os fallbacks `admin@gmail.com`/`12345678` e `admin2@gmail.com`/`12345678`; o admin inicial só é criado quando `Authentication:AdminEmail` e `Authentication:AdminPassword` estão preenchidos; o segundo admin é opcional e só é criado com `Admin2Email` + `Admin2Password` juntos; sem configuração o app inicia sem criar admin e registra aviso no log. Também foram removidos os `UPDATE`/`INSERT` manuais que referenciavam `admin@gmail.com` no reparo de schema.
- `README.md`: nova seção "4. Configure o administrador inicial (opcional)" com `dotnet user-secrets` e variáveis de ambiente; "Credenciais de Acesso" atualizada; removida a promessa de admin criado automaticamente. Nenhum segredo real no texto.
- TEST.md registra os cenários A (sem config), B (admin configurado + admin2 parcial), C (reinício sem config) e D (dois admins), todos aprovados, além de build 0 erros/0 avisos.
- Sem alterações em controllers, views, models, migrations ou banco; nenhuma mudança de layout, CSS ou JavaScript — sem impacto de UX, responsividade ou acessibilidade.

### Observações (fora do escopo, registradas no PLAN.md)
- `Controllers/AdminController.cs` (`AtualizarAdmin`, `ExcluirUsuario`), `Views/Admin/GestaoUsuarios.cshtml` e `wwwroot/js/Account/auth.js` ainda tratam `admin@gmail.com` como "Admin Master". Com a TASK-07, o admin configurado não é reconhecido como master: os botões de editar/excluir administradores não aparecem e as ações retornam "Apenas o Admin Master...". Registrado como **TASK-17**.
- Contas `admin@gmail.com`/`admin2@gmail.com` já criadas em bancos existentes não são removidas pelo seed novo e continuam com a senha conhecida. Registrado como **TASK-18** (operacional, depende de aprovação e acesso ao banco real).

## TASK-04 - Fluxo de redefinição de senha inseguro
- **PR / Task:** não há PR nem código implementado (backlog).
- **Escopo:** não aplicável.
- **Veredito:** pendente de decisão do usuário; não entra nesta rodada de QA.

## Parecer geral de QA
- **Escopo:** todas as branches de código estão `Dentro do Escopo`.
- **Veredito:** `Aprovado` para TASK-01, TASK-02, TASK-03, TASK-05 e TASK-07.
- Nenhuma alteração fora do escopo foi encontrada nos diffs revisados contra `developer`.
- TASK-07 está com PR #6 aberto e aguarda aprovação do usuário para integração; TASK-04 e TASK-06 seguem em backlog; TASK-17 e TASK-18 foram abertas a partir de achados da TASK-07.

## TASK-12 - Handlers de exceção e HTTPS por ambiente
- **PR / Task:** `fix/TASK-12-erros-e-https-por-ambiente` (PR #7, aguardando aprovação).
- **Escopo:** `Program.cs` apenas; nenhuma view/controller/model alterado.
- **Critérios de aceite:**
  - [x] `UseDeveloperExceptionPage` restrito a `Development`.
  - [x] Fora de `Development`: `UseExceptionHandler("/Home/Error")` com a página genérica já existente (`Views/Home/Error.cshtml`), sem detalhes técnicos (confirmado em execução).
  - [x] `UseHsts()` e `UseHttpsRedirection()` habilitados no bloco fora de `Development`.
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.
- **Observações:** teste realizado em HTTP; o redirecionamento para HTTPS em si não foi exercitado (sem certificado), apenas o middleware ativo.

## TASK-13 - Validar datas de viagem e hospedagem
- **PR / Task:** `fix/TASK-13-validacao-datas-reservas` (PR #8, aguardando aprovação).
- **Escopo:** apenas `Controllers/FlightsController.cs` e `Controllers/HotelsController.cs`.
- **Critérios de aceite:**
  - [x] Voos rejeitam ida anterior a hoje e volta anterior à ida em `Booking`, `Payment` e `CompletePayment`.
  - [x] Hotéis rejeitam check-in anterior a hoje e check-out menor ou igual ao check-in em `Booking`, `Payment` e `CompletePayment`.
  - [x] Rejeições exibem mensagem clara (`TempData["Error"]`), não criam reserva e não encaminham datas inválidas ao pagamento.
  - [x] Reservas com datas válidas continuam funcionando (voo e hotel).
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.
- **Observações:** em hotéis, a rejeição redireciona para `Payment` sem datas porque `hotel-booking.cshtml`/`Listing.cshtml` não exibem `TempData["Error"]`; registrado como TASK-19 para exibir o alerta também nessas telas.

## TASK-15 - Validar dados do cartão antes de salvar
- **PR / Task:** `fix/TASK-15-validacao-cartao` (aguardando aprovação).
- **Escopo:** apenas `Controllers/CardsController.cs`.
- **Critérios de aceite:**
  - [x] Luhn + 13-19 dígitos após remover espaços/hífens.
  - [x] Validade `MM/AA`/`MM/AAAA` validada e rejeitada se expirada.
  - [x] Bandeira Visa/Mastercard/Amex/Elo identificada por BIN; desconhecida retorna erro (sem padrão Visa).
  - [x] Persiste apenas últimos 4 dígitos e bandeira; nenhum dado inválido gravado.
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.

## TASK-11 - Endurecer autenticação: lockout e política de senha
- **PR / Task:** `fix/TASK-11-lockout-politica-senha` (aguardando aprovação).
- **Escopo:** `Program.cs` (opções Identity) e `Controllers/AccountController.cs` (somente `Login`).
- **Critérios de aceite:**
  - [x] Contabiliza falhas e bloqueia após 5 tentativas por 5 minutos, desbloqueando após o período.
  - [x] Login válido funciona e zera o contador.
  - [x] Senha mínima de 8 caracteres com pelo menos uma letra e um número.
  - [x] Mensagem de bloqueio genérica, sem revelar existência do e-mail.
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.
- **Observação:** a política aplicada no cadastro decorre das opções de Identity em `Program.cs` (a ação de signup não foi alterada).

## TASK-10 - Remover alteração de schema em ações GET
- **PR / Task:** `fix/TASK-10-migrations-sem-ddl-em-get` (aguardando aprovação).
- **Escopo:** `Controllers/AdminController.cs` (remoção de `FixDb` e do DDL em `GerenciarTarefas`) e `Data/DbInitializer.cs` (criação de `AdminTasks` no startup).
- **Critérios de aceite:**
  - [x] `FixDb` removida (não executa DDL via GET).
  - [x] Criação de `AdminTasks` fora de `GerenciarTarefas`, no startup idempotente.
  - [x] `GerenciarTarefas` continua listando normalmente.
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.

## TASK-17 - Remover hardcode de `admin@gmail.com` como Admin Master
- **PR / Task:** `fix/TASK-17-admin-master-configuravel` (aguardando aprovação).
- **Escopo:** `Controllers/AdminController.cs` (checagens de Admin Master), `Views/Admin/GestaoUsuarios.cshtml` e remoção de `wwwroot/js/Account/auth.js` (sem uso).
- **Critérios de aceite:**
  - [x] E-mail do Admin Master vem de `Authentication:AdminEmail` (ponto único, mesma chave do seed).
  - [x] Admin configurado edita/exclui demais administradores e vê os botões.
  - [x] Conta mestre protegida contra autoexclusão.
  - [x] `auth.js`: removido por não ser usado por nenhuma view.
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.
- **Observação:** o `UPDATE` com `admin@gmail.com` em `DbInitializer` é resolvido pela TASK-07 (PR #6) na integração.

## TASK-08 - Antiforgery no AdminController e JS admin
- **PR / Task:** `fix/TASK-08-antiforgery-admin` (aguardando aprovação).
- **Escopo:** atributos em `AdminController`, header de token em `admin-tasks.js`/`admin-management.js` e token exposto nas views `GerenciarTarefas`/`GestaoViagens`/`GestaoHospedagens`.
- **Critérios de aceite:**
  - [x] Todas as ações POST do `AdminController` rejeitam requisição sem token (400 testado em todas).
  - [x] `admin-tasks.js` e `admin-management.js` enviam `RequestVerificationToken` nos `fetch` POST.
  - [x] Fluxos de salvar admin, excluir voo/hotel (unitário e massa) e gerenciar tarefas funcionam com token válido.
  - [x] Build 0 erros/0 avisos.
- **Veredito:** `Aprovado` - `Dentro do Escopo`.

## TASK-09 - Validar uploads de imagem no AdminController
- **PR / Task:** implementação integrada em `developer` via PR #18 (commit `78ebfda`, merge `5aa5fc6`); registros/docs na branch `fix/TASK-09-validacao-uploads` (PR #23, base `developer`).
- **Escopo:** `Dentro do Escopo` (ver ressalva de registro abaixo).
- **Veredito:** `Aprovado`.
- **Data:** 2027-01-01.

### Conferência diff × PLAN.md × TEST.md
- Diff de código do commit `78ebfda`: `Controllers/AdminController.cs` e novo `Services/ImageUploadValidator.cs` (209 linhas). Nenhuma view, model, migration, dependência ou outro controller foi alterado; o diff docs-only da branch é apenas `PLAN.md`/`QA.md`/`TEST.md`.
- **Ressalva de registro de escopo:** o PLAN listava `Controllers/AdminController.cs` (trechos de upload) e "helpers privados necessários". O PR criou o helper como arquivo próprio em `Services/ImageUploadValidator.cs`. Verificado por grep: a classe é consumida exclusivamente pelo `AdminController` (validação/salvamento dos uploads), sem regra de negócio de outro domínio; por finalidade, é o helper necessário à TASK-09 e foi classificado como dentro do escopo. O texto do `PLAN.md` foi ajustado nesta branch para nomear explicitamente o arquivo, deixando o registro fiel ao diff.
- **Critérios de aceite conferidos:**
  - [x] Extensões permitidas `.jpg`/`.jpeg`/`.png`/`.webp` validadas por lista fechada (case-insensitive) e assinatura (magic bytes) compatível com a extensão; `.gif`, conteúdo texto com extensão `.jpg` e `.jpg` com conteúdo PNG foram rejeitados em execução.
  - [x] Limite de 5 MB (`5 * 1024 * 1024`) aplicado antes da gravação e recontado durante a cópia; arquivo de 5 MB + 1 byte foi rejeitado sem gravar nada.
  - [x] Todos os arquivos e o limite de 7 da galeria são validados antes de qualquer escrita; gravação é tudo-ou-nada com limpeza em falha de I/O ou de banco. Em execução: falha de validação em upload principal com logo/galeria válidos não deixou nenhum arquivo novo nem alterou o registro.
  - [x] Nomes são `Guid.NewGuid().ToString("N")` + extensão canônica derivada do conteúdo; nomes originais com `..\..\` / `../../` resultaram em arquivos com GUID dentro de `wwwroot/images/uploads`, sem arquivo fora da pasta.
- **Conferência test × implementação:** `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros / 0 avisos; `dotnet test Projeto-Hotel-Aviao.sln` → 17/17. Ressalva de evidência: desses 17, 10 são casos Theory/Fact de `Tests/SecurityIntegrationTests.cs` (TASK-01/02/03) e 7 são testes placeholder `Assert.True(true)` do arquivo não rastreado `tests/Tests.cs`; o repositório não tem teste automatizado cobrindo uploads. A validação funcional da TASK-09 foi feita por harness temporário fora do repositório (17 cenários, 17 aprovados), com app real via `WebApplicationFactory` e SQLite em memória — registrado em `TEST.md`.
- **UX / acessibilidade:** o diff não altera Razor, CSS ou JS, portanto não há mudança de layout ou acessibilidade. Achado de UX (pré-existente nas views, fora do escopo permitido da TASK-09): em execução, as mensagens de validação de upload não aparecem em `CreateFlight` (POST re-renderiza `GestaoViagens`, sem validation summary), `UpdateHotel` (`EditHotel` sem validation summary) e, em `UpdateFlight`, erros de campo da galeria não aparecem porque `EditFlight` só tem summary `ModelOnly` (erros gerais aparecem). Em `CreateHotel` a mensagem é exibida. Como views estão explicitamente fora do escopo, isso não bloqueia a TASK-09; registrado como **TASK-26** no `PLAN.md`.
- **Observações (fora do escopo):** remover imagem da galeria via `ImagesToDelete` continua apenas retirando o caminho da lista, sem apagar o arquivo antigo do disco (comportamento pré-existente). Não foi avaliado parecer de segurança nesta etapa — segue pendente para o Security.

### Parecer
- `Aprovado` — `Dentro do Escopo`. Implementação atende aos cinco critérios com evidência de build, testes e execução real dos quatro fluxos. Próximo passo: parecer de segurança (`SECURITY.md`).

## TASK-25 - Refinamento do backlog das TASK-20 a TASK-24 (planejamento)
- **PR / Task:** `feature/TASK-25-refinamento-backlog` (PR #28, base `developer`, commit `8011ca1`).
- **Natureza:** tarefa de planejamento (PM), docs-only.
- **Escopo:** `Dentro do Escopo`.
- **Data:** 2027-01-01.

### Conferência diff × PLAN.md × TEST.md × código
- `git diff --name-status origin/developer...HEAD` (`edd4596..8011ca1`): somente `M PLAN.md` (+163/−57) e `M TEST.md` (+12). Nenhum arquivo de código, Razor, CSS, JS, model, migration ou dependência foi alterado. PR #28 aberto com base `developer`.
- **Status:** único status alterado no `PLAN.md` foi TASK-25 (`A Fazer` → `Em Teste`). TASK-20 a TASK-24 permanecem `A Fazer`; prioridades, branches, dependências e critérios foram revisados apenas nessas cinco tasks e na TASK-25. Demais tasks (01–19, 26–28) intactas.
- **Critérios das TASK-20 a TASK-24:** os cinco blocos têm status, prioridade, branch, dependência, escopo permitido, fora de escopo, critérios verificáveis por HTTP/DOM/CSS/inspeção e critério de build + evidência em `TEST.md`.
- **Ordem e dependências:** tabela, grafo e blocos das tasks consistentes — cadeia 20 → 21 → 22 → 23 → 24; arestas 20→21, 20→22, 21→22, 21→23, {20,21,22,23}→24; matriz de propriedade cobre controller, view/partial, CSS e JS sem sobreposição.
- **Baseline B1–B7 conferido no código de `origin/developer` @ `edd4596`:**
  - B1: `HotelsController.Listing` retorna `View("Listing", paginatedHotels)`; nenhum `fetch`/`XMLHttpRequest`/`pushState` em `wwwroot/js/Hotels/*.js`; `ViewData["Loading"]` só aparece em `Listing.cshtml:302` (nunca atribuído no controller).
  - B2: `hotel-listing.css:58-60` oculta `.category-tabs-bar`, `.listing-sidebar`, `.listing-search-bar`, `.results-info` e `.property-grid`; carrosséis `#hotel-search-results`, `#recommended-hotels`, `#affordable-hotels` e "Que bom que você voltou!" presentes em `Listing.cshtml`.
  - B3: `select[name="sortOrder"]` (`Listing.cshtml:280-287`) envia `price_asc`, `price_desc`, `rating`, `name_asc`, `name_desc`; `switch` do controller só trata `price_desc` e `rating_desc`.
  - B4: `freebies` é recebido e não aplicado; `amenities` usa `Contains` com termos fixos (`24hr front desk`, `Air-conditioned`, `Fitness`, `Pool`); `name="rating"` valores 1–5 filtra `Hotel.Rating >= minRate`; `Hotel.Stars` (`int?`) existe.
  - B5: paginação (`Listing.cshtml:376-397`) preserva apenas `location` e `pageNumber`.
  - B6: `Listing.cshtml:11-14` carrega `flights-listing.css` e `hotel-listing.css`; `home.css` só é carregado em `Index`, `Findstays` e `Findflight`.
  - B7: `Hotel` tem `Price`, `Rating`, `Reviews`, `Stars`, `Name`, `Amenities`, `Type`, `Location`; não há campo de data de disponibilidade nem de popularidade (`CheckIn`/`CheckOut` em `Hotel` são strings de apresentação, não datas de busca).
- **Observações não bloqueantes (redação, sem contradição com o código):**
  - TASK-23 cita consolidar os textos duplicados de `Listing.cshtml:227` e `:319-323`, que a TASK-21 já remove ao eliminar os carrosséis/`.property-grid`; o critério permanece válido como garantia de empty state único.
  - Em TASK-23, "Não depende de: TASK-22 (feita depois por prioridade...)" tem redação ambígua; a tabela e o grafo deixam claro que TASK-22 é 3ª e TASK-23 é 4ª, com TASK-23 podendo iniciar após a TASK-21 se a TASK-22 atrasar.
  - TASK-21 já exige que a mudança do `select[name="sortOrder"]` dispare a atualização assíncrona antes de a TASK-22 refinar opções/mapeamento; a matriz atribui à TASK-21 apenas o container da toolbar e à TASK-22 a edição do select.

### Verificação executada por QA
- `dotnet build Projeto-Hotel-Aviao.sln` → 0 erros / 0 avisos.
- `dotnet test Projeto-Hotel-Aviao.sln` → 10/10 aprovados (0 falhas), somente `Tests/` rastreados.
- Nenhuma aplicação em execução, banco ou auditoria axe/Lighthouse foi acessada: diff docs-only.

### Parecer
- `Aprovado` — `Dentro do Escopo`. Refinamento das TASK-20 a TASK-24 está completo, verificável, coerente com o código de `developer` e sem alteração indevida de status. Próximo passo: TASK-25 → `Em Revisão`; segue para Security e aprovação manual. Sem merge.

## TASK-20 - Filtros avançados na listing de hotéis
- **PR / Task:** PR #31 (https://github.com/RennanRangel/TravelSys/pull/31), integrado em `developer` pelo merge `45ca9ae`; implementação `6694655`, docs de desenvolvimento `46f6fec`. Parecer emitido na branch `docs/TASK-20-qa` (base `origin/developer` @ `45ca9ae`, somente docs).
- **Escopo:** `Dentro do Escopo`.
- **Veredito:** `Aprovado`.
- **Data:** 2027-01-01.

### Conferência diff × PLAN.md × TEST.md × escopo
- `git show --name-status --format=%s 6694655`: somente `M Controllers/HotelsController.cs`, `M Views/Hotels/Listing.cshtml`, `M wwwroot/css/Hotels/hotel-listing.css` e `A Models/Hotels/HotelListingViewModel.cs` (model opcional permitido). `46f6fec`: somente `M PLAN.md` e `M TEST.md`. Nenhum arquivo reservado às TASK-21..24 foi tocado: `wwwroot/js/Hotels/hotel-listing.js`, `Views/Shared/_Header.cshtml`, `Views/Shared/_Layout.cshtml`, `wwwroot/css/Shared/home.css`, `wwwroot/css/Flights/flights-listing.css`, `Models/Hotels/Hotel.cs`, `Data/`, `Migrations/`, demais controllers, `Tests/` e banco intactos.
- **Escopo permitido respeitado:** no controller apenas a action `Listing`; na view apenas sidebar `#filterForm`, tabs de categoria, "Limpar filtros" e paginação; no CSS apenas regras de visibilidade de sidebar/toggle/tabs (a regra legada que ocultava `.listing-sidebar`/`.category-tabs-bar` foi removida e o `@media (min-width: 1024px)` restaura sidebar e oculta `#btnToggleFilters`).
- **Critérios de aceite do PLAN.md:** todos os 11 critérios verificados e atendidos — controles visíveis/operáveis (≥1024px) e acessíveis via `#btnToggleFilters` (<1024px); `stars` sobre `Hotel.Stars` com OR no grupo, exclusão de nulos e deduplicação; preço inclusivo, limites isolados, não numéricos ignorados e troca de `min>max`; `amenities` por sinônimos case-insensitive em pt-BR/inglês, AND entre chaves, desconhecidas ignoradas, nulo/vazio sem exceção; `location` (Location/Name) e `propertyType` (Type) com AND entre grupos; persistência de URL, controles, paginação, `sortOrder` e retorno à página 1; robustez de `pageNumber` e parâmetros inválidos sem 500; "Limpar filtros" preservando `sortOrder`; sem mudança de schema; build 0/0; evidência em `TEST.md`.
- **Status no PLAN.md:** TASK-20 alterada de `Em Teste` para `Em Revisão`; nenhuma outra task alterada.

### Verificação executada por QA
- `dotnet build Projeto-Hotel-Aviao.sln` no clone isolado → `0 Aviso(s), 0 Erro(s)`.
- **HTTP:** 48/48 cenários `PASS` com app real (`127.0.0.1:5195`), MySQL 8.0.44 descartável (`travel_qa20`, `127.0.0.1:3311`) e massa controlada de 38 hotéis, com login/cookie reais; autorização anônima `302 → /Account/Login`; payloads XSS refletidos escapados. Detalhes em `TEST.md`.
- **Navegador (Edge headless via CDP):** 12/12 cenários `PASS` — viewports 1280/1024/1023/390px, computed styles de sidebar/toggle/tabs, controles refletindo a URL, clique real no toggle mobile abrindo e fechando a sidebar, aplicar filtro por GET em 390px, tab "Villas" preservando filtros/datas/guests/sortOrder e ausência de overflow horizontal em 1280px. O `browser-results.json` da rodada anterior (10/12) estava desatualizado: os 2 `FAIL` eram expectativas incorretas do próprio harness (checkbox já marcado na URL e tab testada com `stars` incompatível), corrigidas e reexecutadas com `PASS` nas 12 linhas de `browser-qa.out.txt`; não eram bugs do produto. Detalhes em `TEST.md`.
- **Observações não bloqueantes (UX):**
  - Em 390px a página completa apresenta overflow horizontal pré-existente, fora do escopo da TASK-20 (a task só altera visibilidade de sidebar/toggle/tabs); o grid responsivo é da TASK-21 e a auditoria de acessibilidade/performance da TASK-24.
  - Ao aplicar filtros sem mover os sliders, o GET envia os defaults `minPrice=50&maxPrice=1200` (comportamento herdado, coerente com os valores exibidos).
  - A ordenação foi exercitada apenas quanto à persistência de `sortOrder` e ao comportamento existente de `price_desc`; opções/mapeamento completos são da TASK-22.

### Parecer
- `Aprovado` — `Dentro do Escopo`. A implementação da TASK-20 atende a todos os critérios de aceite com evidência de build, 48/48 cenários HTTP e 12/12 cenários em navegador real, sem arquivos fora do escopo e sem mudança de schema/banco. TASK-20 → `Em Revisão`. Próximo passo: parecer de Segurança (`SECURITY.md`) e aprovação manual; nenhum merge foi realizado nesta etapa.
