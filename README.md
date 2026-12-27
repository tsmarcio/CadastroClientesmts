# Cadastro de Clientes MTS

Projeto **ASP.NET MVC** para gerenciamento de clientes, com operações **CRUD** completas: listagem, cadastro, edição e exclusão com confirmação, validações de formulário e layout responsivo com Bootstrap.

## Tecnologias
C# · ASP.NET Core MVC (.NET 6) · Entity Framework · Razor · HTML5/CSS3 · Bootstrap · SQL Server/LocalDB

## Como executar
Pré-requisitos: SDK do .NET 6+ ou Visual Studio 2022+.

```bash
dotnet restore
dotnet run
```

Acesse a rota de clientes (`/Cliente`) no endereço local exibido no terminal. String de conexão e segredos ficam em configuração local, fora do Git.

## Estrutura
```text
Controllers/   Controladores MVC
Models/        Modelos de dados
Views/         Telas Razor
Program.cs     Inicialização da aplicação
docs/boas-praticas/  Documentação de boas práticas (9 documentos)
```

> Demonstração com dados fictícios: não versionar banco nem dados reais de clientes.

**Autor:** Márcio Teles — [Portfólio](https://tsmarcio.github.io/powerbi-portfolio/)
