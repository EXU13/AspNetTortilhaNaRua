# 🌮 SISTEMA TORTILHA NA RUA - DOCUMENTAÇÃO TÉCNICA

## 📋 Resumo Executivo

O projeto **"Tortilha na Rua"** é um sistema completo de gerenciamento de vendas para um food truck mexicano, desenvolvido em **ASP.NET Core 8.0 MVC** com arquitetura em camadas. O sistema fornece uma experiência integrada para clientes (cardápio digital, carrinho de compras) e proprietários (painel administrativo com controle de pedidos em tempo real).

---

## 🏗️ Arquitetura do Projeto

### Estrutura em Camadas

```
TortilhaNaRua/
├── TortilhaNaRua.Core/          # Camada de Domínio
│   ├── Enums/                   # Enumerações (TipoUsuario, StatusPedido)
│   ├── Models/                  # Modelos de Negócio (Usuario, Produto, Pedido, etc)
│   └── ViewModels/              # ViewModels (ProdutoViewModel)
│
├── TortilhaNaRua.Data/          # Camada de Dados
│   └── Data/
│       └── TortilhaNaRuaDbContext.cs  # DbContext do EF Core
│
└── TortilhaNaRua.Web/           # Camada de Apresentação
    ├── Controllers/             # Controllers (Account, Menu, Carrinho, Pedidos)
    ├── Areas/Admin/             # Área Admin (Dashboard, Pedidos, Produtos)
    ├── Hubs/                    # SignalR Hub para tempo real
    ├── Views/                   # Views Razor (HTML)
    └── Extensions/              # Extensões (SessionExtensions)
```

---

## 🔧 Tecnologias Utilizadas

| Componente | Tecnologia | Versão |
|---|---|---|
| Framework | ASP.NET Core | 8.0 |
| ORM | Entity Framework Core | 9.0.10 |
| Banco de Dados | SQLite | 3.0 |
| Front-end | Bootstrap | 5.0 |
| Autenticação | Cookie-based Auth | - |
| Tempo Real | SignalR | 9.0.10 |
| Linguagem | C# | 12.0 |

---

## 📦 Entidades Principais

### 1. **Usuario**
```csharp
- Id: int
- Nome: string
- Email: string
- SenhaHash: string
- TipoUsuario: Enum (Cliente, Admin)
- Pedidos: Collection<Pedido>
```

### 2. **Produto**
```csharp
- Id: int
- Nome: string
- Descricao: string
- Preco: decimal
- ImagemUrl: string
```

### 3. **Pedido**
```csharp
- Id: int
- UsuarioId: int
- Data: DateTime
- Status: Enum (Recebido, EmPreparo, Pronto, Entregue)
- Total: decimal
- Itens: Collection<ItemPedido>
- Pagamento: Pagamento
```

### 4. **ItemPedido**
```csharp
- Id: int
- PedidoId: int
- ProdutoId: int
- Quantidade: int
- Subtotal: decimal
```

### 5. **Pagamento**
```csharp
- Id: int
- PedidoId: int
- MetodoPagamento: string (PIX, Cartão, Dinheiro)
- StatusPagamento: string (Aprovado, Pendente)
```

---

## 🎯 Funcionalidades Principais

### 👥 Área do Cliente

1. **Autenticação**
   - Login e Cadastro
   - Proteção por Cookie Auth
   - Recuperação de Sessão

2. **Cardápio (Menu)**
   - Visualização de Produtos
   - Exibição de Preços
   - Imagens dos Produtos

3. **Carrinho de Compras**
   - Adicionar/Remover Itens
   - Atualização de Quantidade
   - Armazenamento em Session
   - Cálculo Automático de Total

4. **Checkout**
   - Seleção de Método de Pagamento (PIX, Cartão, Dinheiro)
   - Confirmação de Pedido
   - Redirecionamento para Detalhes

5. **Histórico de Pedidos**
   - Visualização de Pedidos Anteriores
   - Detalhes Completos de Cada Pedido
   - Status em Tempo Real

### 🔐 Área Admin

1. **Dashboard**
   - Total de Pedidos
   - Total Vendido
   - Pedidos Pendentes
   - Notificações em Tempo Real

2. **Gerenciamento de Pedidos**
   - Lista de Pedidos Ativos
   - Atualização de Status (Recebido → EmPreparo → Pronto → Entregue)
   - Detalhes de Cada Pedido
   - Atualização em Tempo Real via SignalR

3. **CRUD de Produtos**
   - Criar Novo Produto
   - Editar Produtos Existentes
   - Upload de Imagens
   - Deletar Produtos

---

## 🔄 Fluxo de Dados

### Fluxo de Compra

```
1. Cliente Acessa Home
   ↓
2. Navegação para Cardápio (Requer Login)
   ↓
3. Adiciona Itens ao Carrinho (Session)
   ↓
4. Checkout e Seleção de Pagamento
   ↓
5. Confirmação do Pedido
   ↓
6. Notificação Admin via SignalR
   ↓
7. Admin Vê Novo Pedido em Dashboard
   ↓
8. Admin Atualiza Status do Pedido
   ↓
9. Cliente Recebe Atualização em Tempo Real
```

---

## 🔐 Autenticação e Autorização

### Claims-Based Authorization
```csharp
// Exemplo de Login
var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
    new Claim(ClaimTypes.Name, usuario.Nome),
    new Claim("TipoUsuario", usuario.TipoUsuario.ToString())
};

// Acesso ao Admin requer
[Authorize(Policy = "AdminPolicy")]
```

### Credenciais de Teste
- **Email Admin**: admin@tortilha.com
- **Senha Admin**: admin123

---

## 🚀 Instruções de Execução

### Pré-requisitos
- .NET SDK 9.0 ou superior
- Visual Studio Code ou Visual Studio 2022

### Passos para Executar

```bash
# 1. Navegar para a pasta do projeto
cd c:\Users\thiag\Documents\TCC SYNAPSE DEV\AspNetTortilhaNaRua

# 2. Restaurar dependências
dotnet restore

# 3. Compilar o projeto
dotnet build

# 4. Executar migrations (já realizado)
# dotnet-ef database update --startup-project TortilhaNaRua.Web --project TortilhaNaRua.Data

# 5. Rodar o projeto
cd TortilhaNaRua.Web
dotnet run

# 6. Acessar em
# http://localhost:5175 (HTTP)
# https://localhost:5176 (HTTPS)
```

---

## 📊 Banco de Dados

### Configuração SQLite
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=tortilhanaruadb.db"
  }
}
```

### Arquivo do Banco
```
tortilhanaruadb.db (criado automaticamente no root de TortilhaNaRua.Web)
```

### Tabelas Criadas
- `Usuarios` - Usuários do Sistema
- `Produtos` - Catálogo de Produtos
- `Pedidos` - Registro de Pedidos
- `ItensPedido` - Itens de Cada Pedido
- `Pagamentos` - Informações de Pagamento

---

## 🎨 Interface do Usuário

### Cores Padrão
- **Vermelho Principal**: #C8102E (Navbars, Botões Primários)
- **Verde Secundário**: #006847 (Banners, Headers)
- **Amarelo Destaque**: #FFC107 (Botões de Ação)

### Responsividade
- **Bootstrap 5** garantindo layout responsivo
- Compatível com Desktop, Tablet e Mobile
- Ícones Bootstrap Icons integrados

---

## 🔌 Integração SignalR

### Conexões em Tempo Real
```javascript
// No Admin Dashboard
var connection = new signalR.HubConnectionBuilder()
    .withUrl("/pedidosHub")
    .withAutomaticReconnect()
    .build();

connection.on("ReceberNovoPedido", function (pedidoId) {
    console.log("Novo pedido: " + pedidoId);
    location.reload();
});

connection.start();
```

### Eventos SignalR
- `ReceberNovoPedido` - Notifica admin sobre novo pedido
- `AtualizarStatusAdmin` - Atualiza status para admin
- `StatusAtualizado` - Notifica cliente sobre mudança

---

## 📁 Estrutura de Arquivos Importantes

```
TortilhaNaRua.Web/
├── Program.cs                   # Configuração de Startup
├── appsettings.json            # Configurações (DB, Logging)
├── Controllers/
│   ├── AccountController.cs    # Login/Registro
│   ├── MenuController.cs       # Cardápio
│   ├── CarrinhoController.cs   # Carrinho
│   └── PedidosController.cs    # Pedidos do Cliente
├── Areas/Admin/
│   └── Controllers/
│       ├── DashboardController.cs    # Dashboard Admin
│       ├── PedidosAdminController.cs # Gerenciamento de Pedidos
│       └── ProdutosController.cs     # CRUD de Produtos
├── Hubs/
│   └── PedidosHub.cs           # SignalR Hub
├── Views/
│   ├── Account/               # Views de Autenticação
│   ├── Menu/                  # Views do Cardápio
│   ├── Carrinho/              # Views do Carrinho
│   ├── Pedidos/               # Views de Pedidos
│   └── Shared/
│       └── _Layout.cshtml     # Layout Principal
└── Areas/Admin/Views/         # Views do Admin
    ├── Dashboard/
    ├── PedidosAdmin/
    └── Produtos/
```

---

## 💡 Recursos Destacados

### 1. **Autenticação Segura**
- Senha armazenada como Hash
- Claims-based Authorization
- Cookie Session Management

### 2. **Tempo Real com SignalR**
- Admin recebe notificação ao novo pedido
- Cliente vê atualização de status em tempo real
- Reconexão automática em caso de desconexão

### 3. **Upload de Imagens**
- Produtos com imagens customizadas
- Armazenamento em `/wwwroot/images/produtos/`
- Validação de tipo de arquivo

### 4. **Session Management**
- Carrinho armazenado em Session
- Serialização JSON para Objects complexos
- Timeout configurável (30 minutos padrão)

### 5. **Responsividade Total**
- Bootstrap 5 Grid System
- Componentes Mobile-First
- Ícones Bootstrap Icons

---

## 🐛 Possíveis Melhorias Futuras

### Curto Prazo
1. Implementar hashing real de senhas (BCrypt)
2. Adicionar validação de email
3. Implementar recuperação de senha
4. Adicionar confirmação de email

### Médio Prazo
1. Integração com Gateway de Pagamento Real (Mercado Pago, PagSeguro)
2. Sistema de Estoque com Alertas
3. Relatórios de Vendas Avançados
4. Gráficos de Desempenho com Chart.js

### Longo Prazo
1. App Mobile (React Native ou Flutter)
2. Sistema de Delivery com Rastreamento GPS
3. Integração com Redes Sociais (Facebook, WhatsApp)
4. Machine Learning para Recomendações
5. Sistema de Avaliação e Comentários

---

## 📝 Notas Importantes

### Dados Iniciais
O banco de dados é populado automaticamente com:
- **1 Usuário Admin**: admin@tortilha.com (senha: admin123)
- **3 Produtos de Exemplo**: 
  - Taco de Carnitas (R$ 12.50)
  - Burrito Supremo (R$ 32.00)
  - Margarita Limão (R$ 18.00)

### Ambiente de Desenvolvimento
- Logging habilitado em Development
- CORS configurado para localhost
- HTTPS Redirection ativo
- Static Files servidos do wwwroot

### Produção
Para deploy em produção, considerar:
1. Mudar de SQLite para SQL Server
2. Implementar HTTPS com certificados válidos
3. Configurar variáveis de ambiente
4. Implementar rate limiting
5. Adicionar logging remoto (Application Insights)

---

## 👨‍💻 Autor

**Projeto TCC**: Sistema "Tortilha na Rua"
**Disciplina**: Desenvolvimento Web Full-Stack
**Instituição**: [Sua Instituição]
**Data**: Novembro de 2025

---

## 📞 Suporte

Para dúvidas ou problemas:
1. Verifique os logs em Console
2. Consulte a documentação do ASP.NET Core
3. Revise o arquivo appsettings.json
4. Verifique a conexão com o banco de dados

---

**Status**: ✅ Projeto em Execução
**Última Atualização**: 10/11/2025
