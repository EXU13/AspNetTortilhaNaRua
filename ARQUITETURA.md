# 🏛️ ARQUITETURA TÉCNICA - TORTILHA NA RUA

## Diagrama de Arquitetura em Camadas

```
┌─────────────────────────────────────────────────────────────┐
│                   CAMADA DE APRESENTAÇÃO (Web)              │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────────┐  │
│  │  Controllers │  │    Hubs      │  │   Views (Razor)  │  │
│  │  - Account   │  │ - PedidosHub │  │  - Home          │  │
│  │  - Menu      │  │   (SignalR)  │  │  - Account       │  │
│  │  - Carrinho  │  │              │  │  - Carrinho      │  │
│  │  - Pedidos   │  │              │  │  - Menu          │  │
│  │  - Admin/*   │  │              │  │  - Admin/*       │  │
│  └──────────────┘  └──────────────┘  └──────────────────┘  │
└──────────────────────────┬───────────────────────────────────┘
                           │
         ┌─────────────────┴─────────────────┐
         │                                   │
┌────────▼──────────────────┐    ┌──────────▼──────────────┐
│   CAMADA DE NEGÓCIO (Core) │    │  EXTENSÕES             │
│  ┌────────────────────┐    │    │ ┌──────────────────┐   │
│  │  Models            │    │    │ │ SessionExtensions│   │
│  │  - Usuario         │    │    │ │                  │   │
│  │  - Produto         │    │    │ └──────────────────┘   │
│  │  - Pedido          │    │    │                        │
│  │  - ItemPedido      │    │    │ Utilitários e Helpers  │
│  │  - Pagamento       │    │    │                        │
│  ├────────────────────┤    │    └────────────────────────┘
│  │  ViewModels        │    │
│  │  - ProdutoViewModel│    │
│  ├────────────────────┤    │
│  │  Enums             │    │
│  │  - TipoUsuario     │    │
│  │  - StatusPedido    │    │
│  └────────────────────┘    │
└────────┬─────────────────────┘
         │
┌────────▼──────────────────────────────────┐
│   CAMADA DE DADOS (Data)                   │
│  ┌───────────────────────────────────────┐ │
│  │  TortilhaNaRuaDbContext (EF Core)     │ │
│  │  ┌─────────────────────────────────┐ │ │
│  │  │ DbSet<T> para cada Entidade     │ │ │
│  │  │ - Usuarios                      │ │ │
│  │  │ - Produtos                      │ │ │
│  │  │ - Pedidos                       │ │ │
│  │  │ - ItensPedido                   │ │ │
│  │  │ - Pagamentos                    │ │ │
│  │  └─────────────────────────────────┘ │ │
│  └───────────────────────────────────────┘ │
│  ┌───────────────────────────────────────┐ │
│  │  Migrations (Code-First)              │ │
│  │  - OnModelCreating (Seed Data)        │ │
│  └───────────────────────────────────────┘ │
└────────┬──────────────────────────────────┘
         │
┌────────▼──────────────────────┐
│   BANCO DE DADOS              │
│  ┌────────────────────────┐   │
│  │  SQLite 3.0            │   │
│  │  File: tortilhanaruadb │   │
│  │  .db                   │   │
│  └────────────────────────┘   │
└───────────────────────────────┘
```

## Fluxo de Requisição (Request/Response)

```
Cliente (Navegador)
    │
    ├─ HTTP Request
    │
    ▼
┌─────────────────────────────────┐
│  ASP.NET Core Pipeline          │
│  1. Routing                      │
│  2. Authentication              │
│  3. Authorization               │
│  4. Model Binding               │
└──────────┬──────────────────────┘
           │
           ▼
┌─────────────────────────────────┐
│  Controller Action              │
│  - Validação de dados           │
│  - Lógica de negócio            │
│  - Chamadas ao DbContext        │
└──────────┬──────────────────────┘
           │
           ▼
┌─────────────────────────────────┐
│  Entity Framework Core          │
│  - Query Translation (LINQ)     │
│  - SQL Generation               │
│  - Connection Management        │
└──────────┬──────────────────────┘
           │
           ▼
┌─────────────────────────────────┐
│  SQLite Database                │
│  - Execute SQL                  │
│  - Return Data                  │
└──────────┬──────────────────────┘
           │
           ▼
┌─────────────────────────────────┐
│  Entity Mapping (EF)            │
│  - Resultado SQL → Objects      │
│  - Lazy Loading / Eager Loading │
└──────────┬──────────────────────┘
           │
           ▼
┌─────────────────────────────────┐
│  View Rendering (Razor)         │
│  - Model → HTML                 │
│  - Layout Template              │
│  - ViewData & ViewBag           │
└──────────┬──────────────────────┘
           │
           ▼
┌─────────────────────────────────┐
│  HTTP Response                  │
│  Content-Type: text/html        │
└──────────┬──────────────────────┘
           │
           ▼
Cliente (Navegador Renderiza HTML)
```

## Relacionamentos Entre Entidades

```
┌──────────────┐           ┌──────────────┐
│   Usuario    │           │   Produto    │
├──────────────┤           ├──────────────┤
│ Id (PK)      │           │ Id (PK)      │
│ Nome         │           │ Nome         │
│ Email        │           │ Descricao    │
│ SenhaHash    │           │ Preco        │
│ TipoUsuario  │           │ ImagemUrl    │
└────────┬─────┘           └──────────────┘
         │
         │ 1:N
         │
         ▼
┌──────────────┐         ┌──────────────┐
│    Pedido    │         │  ItemPedido  │
├──────────────┤         ├──────────────┤
│ Id (PK)      │         │ Id (PK)      │
│ UsuarioId(FK)├─────────│ PedidoId(FK) │
│ Data         │     │   │ ProdutoId(FK)│
│ Status       │     └───│ Quantidade   │
│ Total        │         │ Subtotal     │
└────────┬─────┘         └──────────────┘
         │                     │
         │ 1:1                 │
         │                     └──────┐
         ▼                            │
┌──────────────┐                     │ N:1
│  Pagamento   │                     │
├──────────────┤                     │
│ Id (PK)      │        ┌────────────▼──┐
│ PedidoId(FK) │        │    Produto    │
│ Metodo       │        └───────────────┘
│ Status       │
└──────────────┘
```

## Componentes Principais

### 1. Controllers

```
AccountController
├── Login (GET/POST)
├── Register (GET/POST)
└── Logout (POST)

MenuController
└── Index (GET)

CarrinhoController
├── Index (GET)
├── Adicionar (GET)
├── Remover (GET)
├── Checkout (GET)
└── Finalizar (POST)

PedidosController
├── Historico (GET)
└── Detalhes (GET)

Admin/DashboardController
└── Index (GET)

Admin/PedidosAdminController
├── Index (GET)
└── AlterarStatus (POST)

Admin/ProdutosController
├── Index (GET)
├── Create (GET/POST)
├── Edit (GET/POST)
└── Delete (POST)
```

### 2. SignalR Hub

```
PedidosHub : Hub
├── OnConnectedAsync()
│   └── Adiciona admin ao grupo "AdminGroup"
├── OnDisconnectedAsync()
│   └── Remove admin do grupo
└── Events
    ├── ReceberNovoPedido(pedidoId)
    ├── AtualizarStatusAdmin(pedidoId, status)
    └── StatusAtualizado(pedidoId, status)
```

## Padrões de Design Utilizados

### 1. **Repository Pattern** (implícito via EF Core)
```
DbContext → DbSet<T> → SQL Queries
```

### 2. **Dependency Injection** (ASP.NET Core)
```
Program.cs → AddDbContext, AddScoped, AddTransient
```

### 3. **MVC Pattern**
```
Model (Core.Models) → View (Razor) → Controller (Actions)
```

### 4. **Session Pattern**
```
Client Session → Session Store (ISession) → Serialized Data
```

### 5. **Hub Pattern** (SignalR)
```
Hub → Groups → Clients → Real-time Updates
```

## Fluxo de Autenticação

```
1. Usuário acessa Login
   │
   ▼
2. Submete credenciais (POST)
   │
   ▼
3. Controller valida
   ├─ Pesquisa no DB
   ├─ Verifica senha
   │
   ├─ Sucesso: Cria Claims
   │  ├─ NameIdentifier
   │  ├─ Name
   │  └─ TipoUsuario
   │
   ├─ Cria ClaimsIdentity
   │  └─ Esquema "CookieAuth"
   │
   ├─ Assina Cookie
   │  └─ Armazenado no navegador
   │
   └─ Redireciona baseado em TipoUsuario
      ├─ Admin → /Admin/Dashboard
      └─ Cliente → /Home

4. Requisições subsequentes
   │
   ├─ Cookie enviado automaticamente
   ├─ Validado via middleware
   ├─ Claims restaurados
   └─ User.Identity.IsAuthenticated = true
```

## Fluxo de Pedido (End-to-End)

```
1. Cliente adiciona item ao carrinho
   ├─ ItemPedido em Session
   ├─ Stored como JSON
   └─ HttpOnly cookie (segurança)

2. Checkout
   ├─ Cria Pedido em DB
   ├─ Cria ItemPedidos (N:1)
   ├─ Cria Pagamento (1:1)
   └─ Status = "Recebido"

3. SignalR Notifica Admin
   ├─ Envia ReceberNovoPedido(id)
   ├─ Admin recebe notificação
   └─ Tabela se atualiza

4. Admin Muda Status
   ├─ POST AlterarStatus
   ├─ Atualiza BD
   ├─ Notifica via SignalR
   │  ├─ AdminGroup
   │  └─ Usuario específico
   └─ Interfaces se atualizam

5. Cliente Vê Atualização
   ├─ Recebe StatusAtualizado
   ├─ JS atualiza DOM
   └─ Sem refresh de página
```

## Stack Tecnológico

```
┌─────────────────────────────────────┐
│        Frontend (UI)                 │
├─────────────────────────────────────┤
│ HTML5 | CSS3 | JavaScript            │
│ Bootstrap 5 | Bootstrap Icons        │
│ SignalR Client Library               │
└─────────────────────────────────────┘
            ↓
┌─────────────────────────────────────┐
│        Application Layer             │
├─────────────────────────────────────┤
│ ASP.NET Core 8.0 MVC                │
│ Razor Pages | SignalR                │
│ Dependency Injection                │
│ Authentication & Authorization       │
└─────────────────────────────────────┘
            ↓
┌─────────────────────────────────────┐
│        Business Logic                │
├─────────────────────────────────────┤
│ C# 12.0 | LINQ                       │
│ Entity Framework Core 9.0            │
│ Validation | Serialization           │
└─────────────────────────────────────┘
            ↓
┌─────────────────────────────────────┐
│        Data Access                   │
├─────────────────────────────────────┤
│ SQLite 3.0                           │
│ SQL Queries (EF Generated)           │
└─────────────────────────────────────┘
```

## Deployment Readiness

### Desenvolvimento ✅
- SQLite (arquivo local)
- Debug information enabled
- AllowedHosts: "*"
- CORS aberto

### Produção (Recomendado)
- SQL Server ou PostgreSQL
- Debug disabled
- AllowedHosts: especificado
- CORS restrito
- HTTPS obrigatório
- Environment variables
- Application Insights
- Azure/Heroku/AWS deployment

---

**Arquitetura modular e escalável! 🏗️**
