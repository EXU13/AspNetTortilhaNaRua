# 🌮 Tortilha na Rua - Sistema Web

Um sistema completo de gerenciamento e vendas para food truck mexicano, desenvolvido em ASP.NET Core 8.0 MVC com arquitetura em camadas.

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK ou superior
- VS Code ou Visual Studio 2022

### Executar o Projeto

```bash
cd c:\Users\thiag\Documents\TCC SYNAPSE DEV\AspNetTortilhaNaRua\TortilhaNaRua.Web
dotnet run
```

O aplicativo estará disponível em:
- **HTTP**: http://localhost:5175
- **HTTPS**: https://localhost:5176
# 1) Copiar a imagem (substitua o caminho de origem pelo seu)
Copy-Item -Path "C:\Users\SEU_USUARIO\Downloads\tortilla-logo.png" -Destination "c:\Users\thiag\Documents\TCC SYNAPSE DEV\AspNetTortilhaNaRua\TortilhaNaRua.Web\wwwroot\images\tortilla-logo.png"

# 2) Rodar a aplicação (na pasta do projeto web)
cd "c:\Users\thiag\Documents\TCC SYNAPSE DEV\AspNetTortilhaNaRua\TortilhaNaRua.Web"
dotnet run

# 3) Abrir no navegador
# http://localhost:5175 (ou a porta exibida no terminal)
## 🔐 Credenciais de Teste

### Admin (Painel Administrativo)
- **Email**: admin@tortilha.com
- **Senha**: admin123

### Cliente (Cardápio)
- Crie uma nova conta na página de Cadastro

## 📁 Estrutura do Projeto

```
TortilhaNaRua/
├── TortilhaNaRua.Core/     # Modelos e Regras de Negócio
├── TortilhaNaRua.Data/     # Camada de Dados (EF Core)
├── TortilhaNaRua.Web/      # Aplicação Web (Controllers, Views)
└── tortilhanaruadb.db      # Banco de Dados SQLite
```

## 🎯 Funcionalidades

### Para Clientes
✅ Visualizar Cardápio
✅ Adicionar ao Carrinho
✅ Checkout e Pagamento
✅ Histórico de Pedidos
✅ Rastreamento em Tempo Real

### Para Admin
✅ Dashboard com Estatísticas
✅ Gerenciar Pedidos em Tempo Real
✅ CRUD de Produtos
✅ Upload de Imagens
✅ Notificações via SignalR

## 🔧 Tecnologias

- **ASP.NET Core 8.0 MVC**
- **Entity Framework Core 9.0**
- **SQLite 3.0**
- **Bootstrap 5.0**
- **SignalR (Tempo Real)**
- **C# 12.0**

## 📊 Banco de Dados

O banco de dados é criado automaticamente ao executar o projeto com migrations incluídas:

```bash
# Se precisar recriar as migrations
cd TortilhaNaRua.Web
dotnet-ef database drop --project ../TortilhaNaRua.Data
dotnet-ef database update --project ../TortilhaNaRua.Data
```

## 🎨 Interface

- Cor Primária: #C8102E (Vermelho Mexicano)
- Cor Secundária: #006847 (Verde)
- Framework CSS: Bootstrap 5
- Ícones: Bootstrap Icons

## 📝 Notas

- Sistema de carrinho armazenado em Session (não persistente)
- Autenticação via Cookie-based Auth
- Notificações em tempo real com SignalR
- Uploads de imagens salvos em `/wwwroot/images/produtos/`

## �️ Adicionar a Logo do Projeto

Para usar a logo (arquivo fornecido como anexo) na barra de navegação do site, copie o arquivo de imagem para:

```
TortilhaNaRua.Web\wwwroot\images\tortilla-logo.png
```

Depois, reinicie a aplicação (`dotnet run`) e abra `http://localhost:5175`. A imagem será carregada automaticamente no canto esquerdo da barra de navegação. Caso o arquivo não exista, o texto "Tortilha na Rua" continuará sendo exibido como fallback.

Se quiser testar via PowerShell (substitua o caminho de origem pelo local do seu arquivo):

```powershell
# Exemplo: copiar da pasta Downloads
Copy-Item -Path "C:\Users\SEU_USUARIO\Downloads\tortilla-logo.png" -Destination "..\TortilhaNaRua.Web\wwwroot\images\tortilla-logo.png"
```

## �🐛 Troubleshooting

Se enfrentar erros:

1. **"Database not found"**
   - Execute: `dotnet-ef database update --project TortilhaNaRua.Data`

2. **"Port 5175 already in use"**
   - Mude em `launchSettings.json` ou use: `dotnet run -- --urls="http://localhost:5555"`

3. **"SignalR connection failed"**
   - Verifique se o servidor está rodando em `http://localhost:5175`

## 📚 Documentação Completa

Veja `DOCUMENTACAO_TCC.md` para documentação técnica completa do projeto.

## 📞 Contato

Para dúvidas ou sugestões, entre em contato através dos logs do console ou revise a documentação técnica.

---

**Status**: ✅ Projeto Ativo e Funcionando
**Última Atualização**: 10/11/2025
