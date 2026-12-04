# Sistema Gerenciador de Papelaria

Sistema desktop para gerenciar as operações de uma papelaria: cadastros, controle de estoque, vendas e relatórios.
Projeto da **Atividade Final** da disciplina **Programação Visual** (Uni9), desenvolvido em **C# Windows Forms** com banco de dados **MySQL**.

## Integrantes

| Nome | RA |
|---|---|
| Nicolas de Andrade da Silva | 924205464 |
| Camila da Silva Centello | 924108133 |
| João Pedro Souza | 924113116 |
| Henrique Stamckzak Gonçalves | 924101537 |
| Gabriel Tavares Costa Chaves | 924118680 |
| Ana Lúcia Soares de Oliveira | 324101704 |
| Viviane dos Santos Souza | 924105503 |

## Descrição e objetivo

A papelaria vende materiais escolares, de escritório, itens de informática, livros, cadernos, canetas, impressoras, cartuchos e produtos relacionados.
O objetivo do sistema é permitir o gerenciamento completo da operação: cadastro de clientes, produtos, fornecedores, categorias e usuários, controle de estoque com entradas e saídas, registro de vendas com baixa automática no estoque e consulta de histórico e relatórios de vendas.

## Tecnologias utilizadas

- **C# / Windows Forms** (.NET 9)
- **MySQL 8** (banco de dados) e **MySQL Workbench** (modelagem e consultas)
- **MySql.Data** (conector do MySQL, via NuGet) e **System.Configuration.ConfigurationManager** (via NuGet)
- **Visual Studio 2022** (17.12 ou superior, por causa do .NET 9)
- **Git e GitHub** (versionamento)

## Funcionalidades

- Login de usuário (senha gravada como hash SHA-256) com perfis **ADMIN**, **VENDEDOR** e **ESTOQUISTA**
- **Tela principal com dashboard:** vendas e faturamento do dia, faturamento do mês, quantidade de produtos com estoque baixo, clientes ativos, gráfico do faturamento dos últimos 7 dias e lista dos produtos com estoque baixo
- CRUD de **categorias**, **produtos**, **clientes**, **fornecedores** e **usuários**
- Pesquisa de clientes e de produtos, e filtro de produtos por categoria
- **Controle de estoque:** saldo por produto, consulta de **produtos com estoque baixo** e **movimentação de entrada e saída** com histórico
- **Venda:** escolha de cliente (ou consumidor final), carrinho de produtos, **cálculo automático do total** e **baixa automática no estoque** em uma única **transação**
- **Histórico de vendas** com filtro por período e cliente e detalhe dos itens
- **Relatório de vendas:** quantidade, faturamento, ticket médio, vendas por forma de pagamento e produtos mais vendidos

### Diferenciais implementados

- Dashboard com indicadores e gráfico de vendas na tela principal
- Controle de permissões por perfil de usuário (tabela abaixo)
- Sistema de promoções: o desconto da promoção ativa é aplicado automaticamente na venda
- Exportação do histórico e do relatório de vendas para CSV (abre no Excel)

### Permissões por perfil

O menu mostra apenas as telas que o perfil do usuário pode acessar.

| Tela | ADMIN | VENDEDOR | ESTOQUISTA |
|---|:-:|:-:|:-:|
| Categorias, Produtos, Fornecedores | ✓ | | ✓ |
| Controle de estoque | ✓ | | ✓ |
| Clientes | ✓ | ✓ | |
| Nova venda, Histórico de vendas | ✓ | ✓ | |
| Relatório de vendas | ✓ | | |
| Usuários | ✓ | | |

## Modelo do banco de dados

O banco `papelaria` possui **14 tabelas**, 2 views e **4 relacionamentos muitos-para-muitos (N:N)**.

| Tabela | Função |
|---|---|
| `usuarios` | Usuários do sistema e perfis de acesso |
| `clientes` | Clientes da papelaria |
| `categorias` | Categorias de produtos |
| `produtos` | Produtos à venda (N:1 com categorias) |
| `estoque` | Saldo atual e estoque mínimo (1:1 com produtos) |
| `fornecedores` | Fornecedores |
| `vendas` | Cabeçalho das vendas |
| `itens_venda` | **N:N** Venda x Produto |
| `pedidos_compra` | Pedidos de compra a fornecedores |
| `itens_pedido_compra` | **N:N** Pedido de compra x Produto |
| `produto_fornecedor` | **N:N** Fornecedor x Produto |
| `promocoes` | Promoções com período e percentual de desconto |
| `promocao_produto` | **N:N** Promoção x Produto |
| `movimentacoes_estoque` | Histórico de entradas e saídas de estoque |
| `vw_estoque_baixo` (view) | Produtos com estoque no mínimo ou abaixo |
| `vw_historico_vendas` (view) | Histórico de vendas com cliente e vendedor |

**Modelo conceitual (MER):**

![MER](docs/mer.png)

**Modelo físico:**

![Modelo físico](docs/modelo-fisico.png)

O PDF com o MER, as cardinalidades, as decisões de modelagem e o modelo físico está em [`docs/Modelagens_Papelaria.pdf`](docs/Modelagens_Papelaria.pdf).

### Decisões de modelagem

- Modelo normalizado até a 3FN.
- O preço e o desconto são gravados no item da venda, para o histórico não mudar se o preço do produto for alterado.
- A venda aceita cliente vazio (consumidor final).
- Exclusão lógica (campo `ativo`) para registros que já têm histórico.
- Operações críticas (venda, cadastro de produto com estoque inicial e movimentação de estoque) usam **transação**.
- Todos os comandos SQL da aplicação são **parametrizados**.

## Estrutura do projeto

```
├── Database/
│   ├── Conexao.cs               # classe de conexão com o MySQL
│   └── papelaria_banco.sql      # script completo do banco (estrutura + dados de teste)
├── docs/                        # PDF das modelagens, imagens do MER/modelo físico e prints
├── Models/                      # classes de domínio (Produto, Venda, Cliente...)
├── DAO/                         # acesso a dados (CRUDs, vendas, relatórios, dashboard)
├── Forms/                       # telas Windows Forms
├── Util/                        # validações, mensagens e exportação CSV
├── Program.cs                   # ponto de entrada (login e tela principal)
├── App.config.example           # modelo do arquivo de configuração
└── PapelariaApp.csproj
```

A aplicação segue a separação em camadas **Model**, **DAO**, **Forms** e **classe de conexão**: as telas não executam SQL, que fica concentrado nos DAOs.

## Passo a passo de instalação

### Pré-requisitos

- Windows 10 ou superior
- [Visual Studio 2022](https://visualstudio.microsoft.com/) com a carga de trabalho **Desenvolvimento para desktop com .NET**
- [MySQL Server 8](https://dev.mysql.com/downloads/mysql/) e [MySQL Workbench](https://dev.mysql.com/downloads/workbench/)
- [Git](https://git-scm.com/)

### 1. Baixar o projeto

```
git clone https://github.com/NickSilva007/PapelariaApp.git
```

### 2. Criar o banco de dados

Com o MySQL em execução:

1. Abra o **MySQL Workbench** e conecte na sua instância local.
2. Vá em **File > Open SQL Script** e escolha `Database/papelaria_banco.sql`.
3. Execute o script inteiro (ícone do raio, ou `Ctrl+Shift+Enter`).

O script recria o banco `papelaria` do zero, cria as tabelas e views e insere os dados de teste, incluindo vendas dos últimos 7 dias (as datas são calculadas a partir do dia em que o script é executado).

Alternativa pelo terminal:

```
mysql -u root -p < Database/papelaria_banco.sql
```

Para conferir, rode no Workbench:

```sql
USE papelaria;
SELECT * FROM vw_estoque_baixo;
```

### 3. Configurar a conexão

O arquivo `App.config` com a senha **não** é versionado. Para criá-lo:

1. Copie `App.config.example` e renomeie a cópia para `App.config` (na mesma pasta).
2. Abra o `App.config` e troque `SUA_SENHA` pela senha do seu usuário do MySQL. Se necessário, ajuste também `Server`, `Port` e `Uid`.

```xml
<connectionStrings>
  <add name="Papelaria"
       connectionString="Server=localhost;Port=3306;Database=papelaria;Uid=root;Pwd=SUA_SENHA;" />
</connectionStrings>
```

## Passo a passo para execução

1. Abra o arquivo `PapelariaApp.csproj` no Visual Studio (em versões mais recentes também é possível abrir a solução `PapelariaApp.slnx`).
2. Aguarde a restauração automática dos pacotes NuGet (`MySql.Data` e `System.Configuration.ConfigurationManager`).
3. Pressione **F5** para compilar e executar.
4. Entre com um dos usuários de teste:

| Usuário | Senha | Perfil |
|---|---|---|
| `admin` | `admin123` | ADMIN (acesso total, inclusive cadastro de usuários) |
| `maria` | `venda123` | VENDEDOR |
| `joao` | `estoque123` | ESTOQUISTA |

> Usuários e senhas acima existem apenas para demonstração, na massa de teste do banco.

O menu muda conforme o perfil: entre com `maria` ou `joao` para ver o controle de permissões.

### Roteiro de demonstração

Use o usuário `admin`.

1. **Tela principal:** confira os indicadores, o gráfico dos últimos 7 dias e a lista de estoque baixo.
2. **Estoque > Controle de estoque:** marque "Somente estoque baixo" (impressora e cartucho aparecem).
3. **Vendas > Nova venda:** escolha um cliente, adicione 2 *Mouse Óptico USB* (a promoção "Semana da Informática", de 15%, vale de 01/12 a 31/12/2026 e é aplicada automaticamente) e finalize.
4. **Estoque > Controle de estoque:** o saldo do mouse foi reduzido e o histórico mostra a saída da venda.
5. **Vendas > Histórico de vendas** e **Relatório de vendas:** a venda aparece e entra nos totais. Ao fechar as telas, o dashboard é atualizado.

## Screenshots

| | |
|---|---|
| ![Login](docs/screenshots/01-login.png) | ![Menu principal](docs/screenshots/02-menu-principal.png) |
| ![Categorias](docs/screenshots/03-categorias.png) | ![Produtos](docs/screenshots/04-produtos.png) |
| ![Clientes](docs/screenshots/05-clientes.png) | ![Fornecedores](docs/screenshots/06-fornecedores.png) |
| ![Usuários](docs/screenshots/07-usuarios.png) | ![Controle de estoque](docs/screenshots/08-estoque.png) |
| ![Nova venda](docs/screenshots/09-venda.png) | ![Histórico de vendas](docs/screenshots/10-historico.png) |
| ![Relatório de vendas](docs/screenshots/11-relatorio.png) | |

## Entregáveis da atividade

- PDF das modelagens (MER + modelo físico): [`docs/Modelagens_Papelaria.pdf`](docs/Modelagens_Papelaria.pdf)
- Projeto completo neste repositório
- Script SQL do banco: [`Database/papelaria_banco.sql`](Database/papelaria_banco.sql)
