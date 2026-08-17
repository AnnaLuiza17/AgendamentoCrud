# 🛒 TelaLoginCrud

Sistema desenvolvido em **ASP.NET Core MVC** utilizando a linguagem **C#** e o padrão arquitetural **Model-View-Controller (MVC)**.

O projeto tem como objetivo demonstrar a implementação de um sistema web completo com **autenticação de usuários** e gerenciamento de **vendas** (Create, Read, Update e Delete), utilizando boas práticas de desenvolvimento, persistência de dados com Entity Framework Core e interface responsiva com Bootstrap 5.

---

## 📋 Tecnologias Utilizadas

- C#
- .NET
- ASP.NET Core MVC
- ASP.NET Core Identity (Autenticação e Autorização)
- SQL Server
- Entity Framework Core
- Bootstrap 5
- Bootstrap Icons
- jQuery

---

## 📦 Pacotes Utilizados

O projeto utiliza os seguintes pacotes do Entity Framework Core e Identity:

- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.EntityFrameworkCore.Design
- Microsoft.VisualStudio.Web.CodeGeneration.Design

---

## 🗄 Banco de Dados

O banco de dados foi desenvolvido utilizando o **SQL Server**.

A criação da estrutura do banco de dados (incluindo as tabelas do Identity para usuários e a tabela de Vendas) foi realizada através da abordagem **Code First**, utilizando **Migrations** do Entity Framework Core.

---

## 🚀 Funcionalidades

- Autenticação e Controle de Acesso (Login, Registro e Logout via Identity)
- Customização da entidade de Usuário (Campos personalizados como Nome e Sobrenome)
- Proteção de rotas do sistema utilizando a anotação `[Authorize]`
- Cadastro e registro de Vendas (Data, Valor Total, Observação e Usuário)
- Alteração e exclusão de registros de vendas
- Consulta detalhada dos dados e histórico de vendas
- Interface moderna, responsiva e navegação integrada via Navbar

---

## 🎨 Interface

A interface foi desenvolvida utilizando:

- Bootstrap 5
- Bootstrap Icons
- Razor Views (`.cshtml`)
- jQuery

---

## 📷 Telas do Sistema

## Tela Inicial

![Tela Inicial](TelaLoginCrud/imagens/tela-inicio.png.png)

---

## Tela de Autenticação / Login

![Tela de Login](TelaLoginCrud/imagens/login.png.png)

---

## Gerenciamento de Vendas

![Gerenciamento de Vendas](TelaLoginCrud/imagens/vendas-index.png.png)

---

# ▶️ Como Executar o Projeto
Clone o repositório
```bash
git clone https://github.com/AnnaLuiza17/TelaLoginCrud.git
```

Abra a solução
Abra o arquivo .sln do projeto utilizando o Visual Studio 2022.

Configure a conexão
Edite o arquivo:

```
appsettings.json
```

Configurando a string de conexão TelaLoginContextConnection com as credenciais do seu SQL Server.

Execute as Migrations
No Console do Gerenciador de Pacotes do Visual Studio, execute:

```PowerShell
Update-Database
```
Ou utilize o .NET CLI no terminal:
dotnet ef database update

```Bash
dotnet ef database update
```
Execute o projeto
Pressione F5 ou clique no botão Iniciar no Visual Studio.

---

## 📂 Estrutura do Projeto
```
TelaLoginCrud
│
├── Properties
│   ├── launchSettings.json
│   └── serviceDependencies.json
│
├── wwwroot
│   ├── css
│   ├── js
│   ├── lib
│   │   ├── bootstrap
│   │   ├── jquery
│   │   ├── jquery-validation
│   │   └── jquery-validation-unobtrusive
│   └── favicon.ico
│
├── Areas
│   └── Identity
│       ├── Data
│       │   ├── TelaLoginContext.cs
│       │   └── Usuario.cs
│       └── Pages
│           └── Account
│               ├── _ValidationScriptsPartial.cshtml
│               ├── _ViewImports.cshtml
│               └── _ViewStart.cshtml
│
├── Controllers
│   ├── HomeController.cs
│   └── VendaController.cs
│
├── Migrations
│   ├── 20260812114858_CriandoDatabase.cs
│   ├── 20260812125331_AdicionandoTabelaVendas.cs
│   └── TelaLoginContextModelSnapshot.cs
│
├── Models
│   ├── ErrorViewModel.cs
│   └── Venda.cs
│
├── Views
│   ├── Home
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Shared
│   │   ├── _Layout.cshtml
│   │   ├── _LoginPartial.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   └── Venda
│       ├── Create.cshtml
│       ├── Delete.cshtml
│       ├── Details.cshtml
│       ├── Edit.cshtml
│       └── Index.cshtml
│
├── appsettings.json
└── Program.cs
```

---

## 💻 Desenvolvido com
ASP.NET Core MVC & Identity
C#
SQL Server
Entity Framework Core
Bootstrap 5
jQuery

---

## 👨‍💻 Autores
Desenvolvedor
Anna Luíza Watanabe
