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

## TASK-04 - Fluxo de redefinição de senha inseguro
- **PR / Task:** não há PR nem código implementado (backlog).
- **Escopo:** não aplicável.
- **Veredito:** pendente de decisão do usuário; não entra nesta rodada de QA.

## Parecer geral de QA
- **Escopo:** todas as branches de código estão `Dentro do Escopo`.
- **Veredito:** `Aprovado` para TASK-01, TASK-02, TASK-03 e TASK-05.
- Nenhuma alteração fora do escopo foi encontrada nos diffs revisados contra `developer`.
