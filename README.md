# 📅 AgendamentoCrud

Sistema desenvolvido em **ASP.NET Core MVC** utilizando a linguagem **C#** e o padrão arquitetural **Model-View-Controller (MVC)**.

O projeto tem como objetivo demonstrar a implementação de um sistema completo de agendamento de serviços com **autenticação de usuários** (Identity) e gerenciamento de **Clientes**, **Serviços** e **Agendamentos** (Create, Read, Update e Delete), utilizando boas práticas de desenvolvimento, persistência de dados com Entity Framework Core e interface responsiva com Bootstrap.

---

## 📋 Tecnologias Utilizadas

* C#
* .NET
* ASP.NET Core MVC
* ASP.NET Core Identity (Autenticação e Autorização)
* SQL Server
* Entity Framework Core
* Bootstrap 5
* Bootstrap Icons
* jQuery

---

## 📦 Pacotes Utilizados

O projeto utiliza os seguintes pacotes do Entity Framework Core e Identity:

* Microsoft.AspNetCore.Identity.EntityFrameworkCore
* Microsoft.EntityFrameworkCore
* Microsoft.EntityFrameworkCore.SqlServer
* Microsoft.EntityFrameworkCore.Tools
* Microsoft.EntityFrameworkCore.Design
* Microsoft.VisualStudio.Web.CodeGeneration.Design

---

## 🗄 Banco de Dados

O banco de dados foi desenvolvido utilizando o **SQL Server**.

A criação da estrutura do banco de dados (incluindo as tabelas do Identity para autenticação de usuários e as entidades do sistema: `Clientes`, `Servicos`, `Agendamentos` e `AgendamentoItens`) foi realizada através da abordagem **Code First**, utilizando **Migrations** do Entity Framework Core via `AppDbContext`.

---

## 🚀 Funcionalidades

* Autenticação e Controle de Acesso (Login, Registro e Logout via ASP.NET Core Identity)
* Proteção de rotas do sistema utilizando a anotação `[Authorize]`
* Gerenciamento de Clientes (Cadastro, edição, listagem e remoção)
* Gerenciamento de Serviços (Cadastro de catálogo de serviços e preços)
* Agendamento de Serviços (Seleção de cliente, escolha de data/hora e múltiplos serviços vinculados)
* Interface moderna, responsiva e navegação integrada via Navbar com `_LoginPartial.cshtml`

---

## 🎨 Interface

A interface foi desenvolvida utilizando:

* Bootstrap 5
* Bootstrap Icons
* Razor Views (`.cshtml`)
* jQuery

---

## 📷 Telas do Sistema

## Tela Inicial e Agendamentos

---

## Tela de Autenticação / Login

---

## Cadastro de Serviços e Clientes

---

# ▶️ Como Executar o Projeto

Clone o repositório

```bash
git clone https://github.com/AnnaLuiza17/AgendamentoCrud.git

```

Abra a solução

Abra o arquivo `.sln` do projeto utilizando o Visual Studio 2022.

Configure a conexão

Edite o arquivo:

```json
appsettings.json

```

Configurando a string de conexão `conexao` com as credenciais do seu SQL Server.

Execute as Migrations

No Console do Gerenciador de Pacotes do Visual Studio, execute:

```PowerShell
Update-Database

```

Ou utilize o .NET CLI no terminal:

```Bash
dotnet ef database update

```

Execute o projeto

Pressione **F5** ou clique no botão Iniciar no Visual Studio.

---

## 📂 Estrutura do Projeto

```
AgendamentoCrud
│
├── Properties
│   └── launchSettings.json
│
├── wwwroot
│   ├── css
│   ├── js
│   └── lib
│       ├── bootstrap
│       ├── jquery
│       ├── jquery-validation
│       └── jquery-validation-unobtrusive
│
├── Areas
│   └── Identity
│       └── Pages
│           └── Account
│               ├── Login.cshtml
│               ├── Register.cshtml
│               └── Logout.cshtml
│
├── Controllers
│   ├── AgendamentosController.cs
│   ├── AgendamentoItensController.cs
│   ├── ClientesController.cs
│   ├── HomeController.cs
│   └── ServicosController.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Migrations
│   ├── 20260817185423_InicialCreate.cs
│   ├── 20260817191208_AdicionandoServicos.cs
│   ├── 20260817193000_AdicionandoIdentity.cs
│   └── AppDbContextModelSnapshot.cs
│
├── Models
│   ├── Agendamento.cs
│   ├── AgendamentoItem.cs
│   ├── Cliente.cs
│   ├── ErrorViewModel.cs
│   └── Servico.cs
│
├── Views
│   ├── Agendamentos
│   │   ├── Create.cshtml
│   │   ├── Delete.cshtml
│   │   ├── Details.cshtml
│   │   ├── Edit.cshtml
│   │   └── Index.cshtml
│   ├── AgendamentoItens
│   ├── Clientes
│   ├── Home
│   ├── Servicos
│   └── Shared
│       ├── _Layout.cshtml
│       ├── _LoginPartial.cshtml
│       └── _ValidationScriptsPartial.cshtml
│
├── appsettings.json
└── Program.cs

```

---

## 💻 Desenvolvido com

* ASP.NET Core MVC & Identity
* C#
* SQL Server
* Entity Framework Core
* Bootstrap 5
* jQuery

## 👨‍💻 Autores

Desenvolvedor

Anna Luíza Watanabe

Professor 

Wallace Oliveira dos Santos 

