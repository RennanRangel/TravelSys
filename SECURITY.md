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

## TASK-09 - Validar uploads de imagem no AdminController
- **PR / Task:** `fix/TASK-09-validacao-uploads` (PR #23, registros em docs na branch) — implementação integrada em `developer` via PR #18 (commit `78ebfda`, merge `5aa5fc6`).
- **Data:** 2027-01-01.
- **Status:** `Liberado`
- **Arquivos revisados:** diff de código de `78ebfda` — `Controllers/AdminController.cs` (`UploadsPath`, `AddValidatedUpload`, `ReadGalleryPaths`, `CreateFlight`, `UpdateFlight`, `CreateHotel`, `UpdateHotel`) e `Services/ImageUploadValidator.cs` (novo, 209 linhas). Confirmado por `git show --name-only 78ebfda`: nenhum outro arquivo de código, view, config ou dependência foi alterado.
- **Escopo da checagem:** upload de arquivos (extensão, assinatura, tamanho, nome/path traversal, limite da galeria, gravação condicional), exposição de erros, entrada não confiável, autenticação/autorização, CSRF, segredos e dependências.

### Controles verificados

| Controle | Evidência no diff | Situação |
|---|---|---|
| Autorização | `[Authorize(Roles = "Admin")]` na classe (linha 14); as quatro ações de upload são `[HttpPost]` no mesmo controller. | OK |
| CSRF | `[ValidateAntiForgeryToken]` em `CreateFlight` (496), `UpdateFlight` (756), `CreateHotel` (640) e `UpdateHotel` (894). | OK |
| Extensão | Lista fechada `AllowedExtensions` (`.jpg`, `.jpeg`, `.png`, `.webp`), comparação `OrdinalIgnoreCase`, derivada de `Path.GetExtension` (não do nome inteiro). `.gif`/`.html`/`.svg`/`.cshtml` rejeitados antes de qualquer gravação. | OK |
| Conteúdo (magic bytes) | `DetectType` confere assinatura JPEG (`FF D8 FF`), PNG (8 bytes) e WebP (`RIFF....WEBP`); a extensão precisa ser compatível com o tipo detectado (`expected` × `detected`). Bloqueia HTML/SVG disfarçado de `.jpg` e extensão divergente do conteúdo. | OK (ver TASK-28) |
| Tamanho | `MaxFileSize = 5 MB`: checado em `file.Length` antes de ler o conteúdo e recontado durante a cópia (`total > MaxFileSize` lança e dispara a limpeza). Leitura do header limitada a 12 bytes e restaura `Position = 0`. | OK |
| Gravação condicional | Todos os arquivos (logo/main/galeria) são validados antes de `SaveValidatedImagesAsync`; a gravação só ocorre dentro de `if (ModelState.IsValid)`. | OK |
| Limite da galeria | `Create*`: `galleryFiles.Count > 7` rejeita antes de gravar. `Update*`: `galleryPaths.Count + galleryFiles.Count > 7` (galeria atual menos `ImagesToDelete`) antes de gravar. | OK |
| Nomes / path traversal | Nome final é `Guid.NewGuid().ToString("N")` + extensão canônica vinda do tipo detectado; `FileMode.CreateNew` em pasta fixa `wwwroot/images/uploads`. Nome original nunca compõe o caminho. `DeleteUploadedImages` usa `Path.GetFileName` e só apaga dentro da pasta de uploads; `DeleteFilesByFullPath` só apaga caminhos criados no próprio request. | OK |
| Tudo-ou-nada | Falha de validação em qualquer arquivo invalida o `ModelState` e nada é gravado. Falha de I/O remove os arquivos já criados; `DbUpdateException`/`DbUpdateConcurrencyException` removem os arquivos novos e não persistem o registro. | OK |
| Exposição de erros | `DbUpdateException` retorna mensagem genérica; nenhum stack trace/SQL no corpo. Ressalva: `SaveValidatedImagesAsync` concatena `ex.Message` de `IOException`/`UnauthorizedAccessException` na mensagem de validação (ver TASK-27, severidade Baixa). | OK com ressalva |
| Segredos / injeção | Nenhum segredo, token, senha ou string de conexão no diff; sem `Html.Raw`, `FromSqlRaw`, `ExecuteSqlRaw` ou log de dados sensíveis no trecho. | OK |

### Achados

| Severidade | Arquivo/Trecho | Risco | Correção recomendada |
|---|---|---|---|
| Baixa | `Services/ImageUploadValidator.cs` (linha 146, `SaveValidatedImagesAsync`) | Em falha de I/O, `ex.Message` (que pode conter o caminho absoluto do servidor, ex.: `Could not find a part of the path 'C:\...\wwwroot\images\uploads\...'`) é devolvido em `SavedImagesResult.Error` e vai para o `ModelState`; em `CreateHotel`, que tem `asp-validation-summary="All"`, aparece na tela. Acesso restrito a admin autenticado; sem stack trace. | **TASK-27**: registrar o detalhe apenas em log e devolver mensagem genérica ao usuário. Não bloqueia a TASK-09. |
| Baixa | `Services/ImageUploadValidator.cs` (`TryValidateImage`/`DetectType`, linhas 45-88) | A validação é só de assinatura (12 primeiros bytes), não decodifica a imagem. Um poliglota com header JPEG/PNG/WebP válido e payload acrescentado (ex.: HTML) é aceito. O impacto é limitado: é gravado com extensão canônica e servido pelo StaticFileMiddleware com `Content-Type` de imagem; o nome é GUID e o upload exige admin. Ainda assim, é defesa incompleta contra conteúdo ativo. | **TASK-28**: decodificar/re-encodar a imagem com biblioteca dedicada (rejeitando arquivo que não decodifica) e/ou garantir `X-Content-Type-Options: nosniff` nas respostas de upload. Não bloqueia a TASK-09. |
| Baixa (informativa) | `Controllers/AdminController.cs` (`ImagesToDelete` em `UpdateFlight`/`UpdateHotel`) | Remover imagem da galeria só tira o caminho da lista; o arquivo antigo permanece em `wwwroot/images/uploads` (órfãos). Comportamento pré-existente, sem execução de código ou exposição de dados; apenas acúmulo de disco. | Limpeza periódica ou remoção do arquivo antigo após `SaveChanges`, com validação de que o caminho está dentro de `UploadsPath`. Pode ser tratado junto com a TASK-27/28. |

Nenhum achado `Crítico` ou `Alto` introduzido ou remanescente no diff da TASK-09.

### Dependências
- `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive` (2027-01-01, fonte nuget.org): **"O projeto fornecido `Projeto-Hotel-Aviao` não tem nenhum pacote vulnerável, considerando as fontes atuais."**
- O PR #18 não adicionou nem alterou pacotes (`Projeto-Hotel-Aviao.csproj` fora do diff). `ImageUploadValidator` usa apenas BCL/ASP.NET Core.
- Os advisories registrados anteriormente neste documento (TASK-06) não aparecem mais porque as dependências vulneráveis foram removidas/atualizadas na `developer` (PR #15, merge `5212de9`); a lista resolvida hoje tem `MySqlConnector` 2.6.2 e não inclui mais `SQLitePCLRaw`, `Microsoft.AspNetCore.Authentication.Cookies` 2.2.0 nem os `System.*` 4.3.0/4.5.0 citados.

### Segredos
- Nenhum segredo, credencial, token ou string de conexão adicionado pelo diff. Nenhum `.env`/`appsettings*.json` alterado.

### Observações (fora do diff, pré-existentes)
- `GalleryImages`, `Logo`, `MainImage` e `ImagesToDelete` continuam vindo de campos ocultos do formulário via model binding. Um admin poderia gravar caminhos/URLs arbitrários nesses campos (inclusive persistir o caminho antigo ao remover da galeria sem excluir o arquivo). É autoconfiguração do próprio admin, não escalada de privilégio; recomendação futura: reidratar a galeria do banco pelo `id` no servidor.
- O limite é de 5 MB por arquivo; um POST com logo + imagem principal + 7 da galeria pode chegar a 45 MB. O limite padrão de corpo do Kestrel (30 MB) rejeita a requisição antes do controller; não há amplificação de privilégio (rota admin, CSRF exigido). Se o produto quiser aceitar os 9 arquivos no limite, será preciso configurar `FormOptions`/Kestrel de forma explícita.
- O diff **elimina** vetores do código anterior: antes, qualquer extensão (inclusive `.html`/`.svg`) e qualquer tamanho eram aceitos e gravados com o nome original concatenado ao GUID; agora há lista fechada, checagem de conteúdo, limite de tamanho, extensão canônica e nome GUID.

### Parecer
- `Liberado` — nenhum achado Crítico/Alto; controles de autorização, CSRF, validação de extensão/conteúdo/tamanho, limite da galeria, nome seguro e gravação condicional conferidos no diff `78ebfda`. Achados de severidade Baixa registrados como **TASK-27** e **TASK-28** no `PLAN.md` (backlog, não bloqueiam esta task).
- Com o parecer de segurança, os três pareceres da TASK-09 (`TEST.md`, `QA.md` e `SECURITY.md`) estão prontos. **Não autorizo merge:** a task segue para **aprovação manual do usuário**.

## TASK-25 - Refinamento do backlog das TASK-20 a TASK-24 (planejamento)

- **PR / Task:** `feature/TASK-25-refinamento-backlog` (PR #28, base `developer`, commits `8011ca1` e `2ba0e40` sobre `edd4596`).
- **Data:** 2027-01-01.
- **Natureza:** tarefa de planejamento (PM), docs-only; sem alteração de código, views, CSS, JS, models, migrations ou dependências.
- **Status:** `Liberado`

### Diff auditado
- `git diff --name-status edd4596..2ba0e40`: somente `M PLAN.md` (+164/−57), `M QA.md` (+32) e `M TEST.md` (+25). Nenhum arquivo não-`.md` alterado; nenhum binário, script ou código executável adicionado.
- **Segredos:** 221 linhas adicionadas verificadas por padrão de segredo/credencial (`password`, `senha`, `secret`, `token`, `api_key`, `connection string`, `Server=`, `Pwd=`, chave privada). Nenhum segredo, credencial, token, string de conexão ou dado pessoal. O único casamento do padrão de conteúdo ativo é a palavra literal `<script>` dentro de um critério da TASK-21 que **proíbe** o fragmento parcial de conter `<script>`.
- **Escopo/status:** apenas os blocos da TASK-25 e das TASK-20 a TASK-24 foram editados. TASK-20..24 permanecem `A Fazer`; a TASK-25 mudou `A Fazer` → `Em Teste` (`8011ca1`) → `Em Revisão` (`2ba0e40`) → `Aguardando Aprovação` (este parecer). Demais tasks (01–19, 26–28) intactas. Nenhuma alteração de branch/merge em `developer`/`master`.
- **Coerência do refinamento:** ordem TASK-20 → 21 → 22 → 23 → 24 compatível com as dependências (20→21, 20→22, 21→22, 21→23, {20,21,22,23}→24) e com a matriz de propriedade de arquivos/regiões (sem sobreposição); baseline B1–B7 confere com `origin/developer` @ `edd4596` (incluindo `[Authorize]` em `HotelsController.Listing`, linha 37).

### Dependências
- `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive` (2027-01-01, fonte nuget.org): **"O projeto fornecido `Projeto-Hotel-Aviao` não tem nenhum pacote vulnerável, considerando as fontes atuais."**
- O diff não adiciona nem altera pacotes (`Projeto-Hotel-Aviao.csproj` fora do diff). Não há `package.json` (projeto .NET). Os critérios das TASK-21 e TASK-24 proíbem novas bibliotecas JS/CSS.

### Risco de segurança dos critérios novos (TASK-20 a TASK-24)

| Tema | Critério avaliado | Avaliação |
|---|---|---|
| Uploads | D8 e fora de escopo das TASK-20..24 | Fora do escopo; nenhuma nova superfície de upload. Controles da TASK-09 (`ImageUploadValidator`) permanecem intactos. |
| Autenticação/autorização | D1 (fragmento parcial na mesma URL via `X-Requested-With`) | `Listing` é `[Authorize]` (`HotelsController.cs:37`). O critério não cria endpoint novo nem relaxa autorização; o fragmento expõe os mesmos dados da página completa ao mesmo usuário autenticado. `X-Requested-With` é negociação de formato, não autenticação. |
| CSRF | TASK-20/21/22/23 (filtros, ordenação, paginação, empty/CTA) | Todas as operações são GET somente-leitura; nenhum POST ou mutação de estado é introduzido. Antiforgery existente (TASK-02/08) não é afetado. |
| XSS / reflexão de parâmetros | Chaves de URL `location`, `propertyType`, `amenities`, `stars`, `sortOrder`, `minPrice`, `maxPrice`, `pageNumber`, `checkIn`, `checkOut`, `guests` | Os critérios restringem `amenities` a chaves controladas e `sortOrder` a um `switch` com valor desconhecido caindo no padrão. Razor codifica por padrão. Nenhum critério exige `Html.Raw` ou renderização insegura. Ver requisitos de verificação abaixo. |
| Exposição de erros | TASK-21, estado `error` | O critério proíbe explicitamente `ex.Message`, stack trace e detalhe de banco no corpo 5xx do fragmento (detalhe só em log) e exige mensagem fixa na UI — alinhado a TASK-12/27. Reduz risco. |
| Injeção SQL | TASK-20/22 (filtros e ordenação) | Critérios operam sobre campos existentes via LINQ/EF, sem SQL bruto, sem `FromSqlRaw`/`ExecuteSqlRaw` e sem coluna nova. `sortOrder` é whitelist por `switch`. |
| Path traversal / redirect | TASK-23 (CTA "Limpar filtros") | CTA aponta para `/Hotels/Listing` (ou com `sortOrder` atual); nenhum caminho de arquivo ou redirecionamento externo é introduzido. |
| Cache | TASK-21 (`Vary: X-Requested-With`) | `Vary` está correto para a negociação página × fragmento. Página autenticada: o fragmento não deve ser armazenado em cache compartilhado (sem `ResponseCache` público). Observação para a implementação da TASK-21, não bloqueante. |
| Cadeia de suprimentos | TASK-21/24 | Proíbem novas bibliotecas/dependências externas; nenhum pacote novo no diff. |

### Requisitos de verificação para as etapas de Security das TASK-20 a TASK-24 (não bloqueiam a TASK-25)
- Manter `[Authorize]` na action `Listing` ao adicionar o retorno do fragmento parcial, sem `[AllowAnonymous]` e sem `ResponseCache` público; conferir `Vary: X-Requested-With`.
- Codificar toda saída derivada da query string (atributos `value`, `checked`/`selected`, links de paginação/CTA). No JS, montar URL com `URLSearchParams`/`encodeURIComponent` e trocar o DOM por APIs de texto/DOM, nunca `innerHTML` com dados de servidor/URL.
- Manter consultas parametrizadas via LINQ; não usar SQL bruto nem ordenação dinâmica por string do usuário.
- No estado `error` do cliente, exibir apenas a mensagem fixa; nunca o corpo de erro do servidor.

### Achados
- Nenhum achado `Crítico`, `Alto` ou `Médio`. Nenhum bloqueio introduzido pelo diff.
- Observação informativa: a codificação de saída de parâmetros refletidos na UI/JS e no fragmento não está escrita de forma literal nos critérios das TASK-20..23; fica registrada como requisito de verificação para o parecer de Security de cada uma dessas tasks (o Razor já codifica por padrão e nesta task não há código).

### Parecer
- `Liberado` — diff estritamente documental (`PLAN.md`, `QA.md`, `TEST.md`), sem segredos, sem código executável, sem alteração indevida de escopo/status de outras tasks, com critérios e dependências coerentes e sem risco de segurança relevante introduzido. Requisitos de verificação acima valem para as implementações das TASK-20..24.
- TASK-25 não altera banco real, schema ou dados; não há bloqueio de segurança. Próximo passo: `Aguardando Aprovação` e integração do PR #28 em `developer` pelo Merger. Sem merge nesta etapa.

## TASK-20 - Filtros avançados na listing de hotéis

- **PR / Task:** PR #31 (https://github.com/RennanRangel/TravelSys/pull/31), integrado em `developer` pelo merge `45ca9ae`; commits de código `6694655` (implementação) e `46f6fec` (docs). Auditoria sobre `origin/developer` @ `45ca9ae`.
- **Data:** 2027-01-02.
- **Status:** `Liberado`

### Diff auditado
- `git show --stat 6694655`: somente `Controllers/HotelsController.cs` (action `Listing`), `Models/Hotels/HotelListingViewModel.cs` (novo), `Views/Hotels/Listing.cshtml` e `wwwroot/css/Hotels/hotel-listing.css`. `git show --stat 46f6fec`: somente `PLAN.md` e `TEST.md` (documentação).
- Nenhum arquivo de configuração, `.csproj`, `wwwroot/js`, `Data/`, `Migrations/`, banco ou outro controller foi alterado.

### Controles verificados

| Controle | Evidência | Situação |
|---|---|---|
| Autenticação/autorização | `HotelsController.Listing` mantém `[Authorize]` (linhas 36-38) e `[HttpGet]`; nenhum `[AllowAnonymous]`; a action continua recebendo só parâmetros de query e devolvendo a view para usuário autenticado. | OK |
| CSRF / método | A única action alterada é GET somente-leitura; nenhum POST/PUT/DELETE nem mutação de estado; o formulário `#filterForm` usa `method="get"`. | OK |
| XSS / reflexão de query string | `location` aparece apenas em `value="@filters.Location"`, no `<h2>` via `@(...)` e em URLs montadas com `Uri.EscapeDataString`; `sortOrder`, `propertyType`, `checkIn`, `checkOut`, `guests`, preços, estrelas e comodidades são emitidos com `@` do Razor (HTML-encoded). `BuildUrl`/`AddParameter` escapam nome e valor com `Uri.EscapeDataString` e retornam apenas caminho relativo `/Hotels/Listing?...` (sem open redirect). Evidência de QA em `TEST.md`: payload com `<script>` refletido como `&lt;script&gt;`. | OK |
| Whitelist de `stars` | `FromQuery` aceita apenas inteiros 1–5, remove duplicatas e ordena; `stars=abc/0/6` é ignorado; a query usa `selectedStars.Contains(h.Stars.Value)` (LINQ parametrizado). | OK |
| Whitelist de `amenities` | `KnownAmenities` (comparação ordinal) contém apenas as 6 chaves da tabela; as chaves são normalizadas para minúsculas e reordenadas por `AmenityOptions`; o `switch` do controller só trata `wifi`, `estacionamento`, `ar-condicionado`, `piscina`, `academia` e `cafe-da-manha` — valor desconhecido é ignorado. A view itera `AmenityOptions`, não a entrada bruta. | OK |
| Ordenação | `sortOrder` é avaliado por `switch` com whitelist (`price_desc`, `rating_desc`, default `price asc`); nenhuma ordenação dinâmica por string. Observação não bloqueante: o valor bruto (após trim) é preservado no hidden/Limpar filtros/paginação, sempre codificado e escapado; não vira SQL nem HTML/JS. | OK |
| Injeção SQL | Nenhum `FromSqlRaw`, `ExecuteSqlRaw`, `ExecuteSqlInterpolated` ou SQL concatenado no diff; os filtros usam `IQueryable` LINQ/EF com parâmetros; `ToLower().Contains(...)` é traduzido pelo provider. | OK |
| Preços e paginação | `minPrice`/`maxPrice` usam `decimal.TryParse` (invariante, apenas sinal e ponto decimal); valores inválidos viram `null` e `min>max` é trocado; a saída usa `ToString("0.##", InvariantCulture)`. `pageNumber` é `int.TryParse`; a página é limitada a `[1, totalPages]` (ou 1 quando vazio); nenhum 500 nos casos de QA. | OK |
| JS/DOM | O diff não altera JS; `hotel-listing.js` não recebe dados da query. O script inline da view só alterna a classe `open` da sidebar e não interpola entrada de usuário. Nenhum `Html.Raw`, `innerHTML`, `eval` ou `document.write` nos arquivos alterados. | OK |
| Exposição de erros / logs | Nenhuma mensagem de exceção, stack trace ou dado interno adicionada; sem novos logs com dados sensíveis. | OK |
| Segredos | Nenhum segredo, credencial, token, string de conexão ou chave adicionada nos commits `6694655` e `46f6fec`; padrão de segredo verificado nas linhas adicionadas. | OK |
| Dependências | `Projeto-Hotel-Aviao.csproj` fora do diff; nenhum pacote novo. `dotnet list Projeto-Hotel-Aviao.csproj package --vulnerable --include-transitive` (2027-01-02): "O projeto fornecido `Projeto-Hotel-Aviao` não tem nenhum pacote vulnerável, considerando as fontes atuais." Não há `package.json`. | OK |

### Achados
- Nenhum achado `Crítico`, `Alto` ou `Médio`.
- Observações informativas (não bloqueantes, sem impacto de segurança comprovado):
  - `sortOrder` não é reduzido à whitelist no `HotelListingViewModel` (apenas trim); valores desconhecidos são ignorados na consulta e refletidos somente codificados/escapados em hidden e URLs. Hardening futuro: normalizar para a whitelist também no ViewModel.
  - `checkIn`, `checkOut`, `propertyType` e `guests` são preservados como texto trimado e refletidos de forma codificada em hidden/URLs (não filtram hotéis nesta fase, conforme critério); validação de formato de data é hardening futuro, sem injeção.

### Build
- `dotnet build Projeto-Hotel-Aviao.sln` em `45ca9ae` (worktree `docs/TASK-20-security`): **0 Avisos, 0 Erros**.

### Parecer
- `Liberado` — a TASK-20 mantém a autorização, é GET somente-leitura, usa whitelists para estrelas/comodidades/ordenação, não usa SQL bruto, não adiciona segredos nem dependências e codifica/escapa toda saída derivada da query string. Com este parecer, os três pareceres da TASK-20 ficam completos (`TEST.md` e `QA.md` aprovados; `SECURITY.md` liberado) e a task segue para `Em Revisão`.
