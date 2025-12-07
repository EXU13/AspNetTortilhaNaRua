# 📖 GUIA DE UTILIZAÇÃO - TORTILHA NA RUA

## 🏠 Página Inicial (Home)

Ao acessar http://localhost:5175, você verá:
- Apresentação do Food Truck
- 3 diferenciais (Rápido & Fresco, Sabor Autêntico, Seguro & Confiável)
- Botões de Login/Cadastro (se não autenticado)
- Botão direto para Cardápio (se autenticado)

## 🔐 Autenticação

### Login
1. Clique em "Login" no canto superior direito
2. Insira email e senha
3. Clique em "Entrar"

**Caminhos após Login:**
- **Cliente**: Redirecionado para Home
- **Admin**: Redirecionado para Dashboard Admin

### Cadastro
1. Clique em "Cadastrar"
2. Preencha: Nome, Email, Senha
3. Clique em "Cadastrar"
4. Será redirecionado para Login

**Teste Admin:**
- Email: admin@tortilha.com
- Senha: admin123

## 👥 Área do Cliente

### 1. Cardápio (Menu)

**Acesso**: Clique em "Cardápio" na barra de navegação

**Funcionalidades**:
- Visualizar todos os produtos disponíveis
- Ver descrição de cada item
- Ver preço em Real (R$)
- Adicionar ao carrinho com 1 clique

**Produtos Pré-carregados**:
1. Taco de Carnitas - R$ 12,50
2. Burrito Supremo - R$ 32,00
3. Margarita Limão - R$ 18,00

### 2. Carrinho

**Acesso**: Clique em "Carrinho" na barra de navegação

**O que você vê**:
- Tabela com itens do carrinho
- Quantidade de cada item
- Preço unitário e subtotal
- Botão de remover item

**Ações Disponíveis**:
- Remover item com ❌
- Voltar ao cardápio
- Ver resumo com total
- **Ir para Checkout**

### 3. Checkout

**Acesso**: Clique em "Ir para Checkout" no resumo do carrinho

**Resumo do Pedido**:
- Lista de itens com preços
- Total a pagar

**Seleção de Pagamento**:
- ☑️ PIX (Instantâneo)
- ☑️ Cartão de Crédito
- ☑️ Dinheiro (Na retirada)

**Ação Final**:
- Clique em "Confirmar Pedido"
- Será redirecionado para detalhes do pedido

### 4. Detalhes do Pedido

**Informações Exibidas**:
- ✅ Confirmação de pedido aprovado
- 📋 Número do pedido
- 📅 Data e hora do pedido
- 💰 Valor total
- 📦 Itens do pedido
- 💳 Método de pagamento

**Ações**:
- "Ver Histórico de Pedidos"
- "Voltar ao Cardápio"

### 5. Histórico de Pedidos

**Acesso**: Clique em "Meus Pedidos" na barra de navegação

**Tabela de Pedidos**:
- ID do Pedido
- Data e hora
- Valor total
- Status atual (cores diferentes)
- Botão "Detalhes" para visualizar completo

**Cores de Status**:
- 🔴 **Recebido** - Vermelho
- 🟠 **Em Preparo** - Laranja
- 🔵 **Pronto** - Azul
- 🟢 **Entregue** - Verde

## 🔐 Área Admin (Painel Administrativo)

### Acesso
1. Faça login com email: admin@tortilha.com
2. Senha: admin123
3. Será redirecionado para Dashboard Admin
4. Ou clique em "Admin" na barra de navegação

### 1. Dashboard

**Estatísticas Exibidas**:
- 📊 Total de Pedidos
- 💵 Total Vendido (em R$)
- ⏳ Pedidos Pendentes

**Atalhos Rápidos**:
- "Ver Pedidos Ativos"
- "Gerenciar Produtos"
- "Novo Produto"

**Tempo Real**:
- Dashboard se atualiza automaticamente
- Notificação quando novo pedido chega

### 2. Gerenciar Pedidos

**Acesso**: "Ver Pedidos Ativos" no Dashboard

**Funcionalidades**:
- Tabela com pedidos não entregues
- Filtro automático por status
- Cada pedido mostra:
  - ID
  - Nome do Cliente
  - Data/Hora
  - Valor total
  - Status atual
  - Botões de ação

**Ações por Status**:
- **Recebido** → Botão "Iniciar" (muda para Em Preparo)
- **Em Preparo** → Botão "Pronto" (muda para Pronto)
- **Pronto** → Botão "Entregue" (muda para Entregue)

**Modal de Detalhes**:
- Clique em "Detalhes" para ver:
  - Itens do pedido com preços
  - Data do pedido
  - Total

**Atualizações em Tempo Real**:
- Status muda sem recarregar página
- Cores da linha se atualizam

### 3. Gerenciar Produtos

**Acesso**: "Gerenciar Produtos" no Dashboard

**Funcionalidades**:
- Tabela com todos os produtos
- ID, Nome, Descrição (resumida), Preço
- Botões "Editar" e "Deletar"

**Adicionar Novo Produto**:
1. Clique em "Novo Produto"
2. Preencha:
   - Nome (obrigatório)
   - Descrição (opcional)
   - Preço (obrigatório)
   - Imagem (opcional, formatos: JPG, PNG, GIF)
3. Clique em "Salvar Produto"

**Editar Produto**:
1. Clique em "Editar" do produto
2. Altere os dados desejados
3. Opcionalmente upload nova imagem
4. Clique em "Salvar Alterações"

**Deletar Produto**:
1. Clique em "Deletar"
2. Confirme a ação
3. Produto será removido

## 🌐 Barra de Navegação

**Sempre Visível**:
- 🌮 Logo "Tortilha na Rua" (volta para Home)

**Se NÃO Autenticado**:
- Cardápio (sem funcionalidade)
- Login
- Cadastrar

**Se Autenticado (Cliente)**:
- Cardápio ✅
- Carrinho ✅
- Meus Pedidos ✅
- Logout

**Se Autenticado (Admin)**:
- Cardápio ✅
- Carrinho ✅
- Meus Pedidos ✅
- Botão "Admin" (laranja)
- Logout

## 💡 Dicas de Uso

### Para Clientes
1. **Navegar Cardápio**: Use "Cardápio" para ver todos os produtos
2. **Organizar Compra**: Adicione itens ao carrinho sem pressa
3. **Revisar**: Antes de pagar, confira os itens no carrinho
4. **Rastrear**: Vá em "Meus Pedidos" para acompanhar em tempo real

### Para Admin
1. **Dashboard**: Verifique estatísticas ao abrir
2. **Novo Pedido**: Você verá automaticamente na tabela
3. **Gerenciar Status**: Mude status conforme prepara
4. **Produtos**: Mantenha atualizado com novos itens
5. **Tempo Real**: Mudanças são instantâneas (SignalR)

## 🎨 Esquema de Cores

- **Vermelho (#C8102E)**: Elemento principal, navbars, botões principais
- **Verde (#006847)**: Headers secundários, destaques
- **Amarelo/Gold**: Botões de ação, links
- **Cinza**: Textos neutros, fundos

## ⌨️ Atalhos de Teclado

- **Tab**: Navega entre elementos
- **Enter**: Confirma ação (submit de form)
- **Esc**: Fecha modais (se implementado)

## 🚨 Situações Especiais

### Sessão Expirada
- Você será redirecionado para Login
- Carrinho será limpo
- Precise fazer login novamente

### Produto Sem Imagem
- Será exibido um ícone padrão 🖼️
- Você pode adicionar imagem editando

### Pedido Muito Longo
- Descrição será truncada com "..."
- Clique em "Detalhes" para ver completo

### Erro de Conexão
- Página tentará reconectar automaticamente
- Se persistir, recarregue a página (F5)

## 📱 Responsividade

O sistema funciona em:
- **Desktop**: Experiência completa
- **Tablet**: Layout adaptado
- **Mobile**: Versão mobile otimizada (100% funcional)

Teste redimensionando a janela do navegador!

---

**Pronto para usar! Divirta-se testando o Tortilha na Rua! 🌮🚀**
