# Cadastro de Clientes MTS

Sistema web de **cadastro e gestão de clientes** em **ASP.NET Core MVC (.NET 8)**, com CRUD completo, busca, filtros, paginação, validações em português e layout responsivo no padrão visual MTS (amarelo/preto). Projeto da MTS Informática e Consultoria, usado como produto de estudo/portfólio e base para cadastros reais com os cuidados de segurança descritos abaixo.

> ## ▶ [Abrir a demonstração clicável](https://tsmarcio.github.io/CadastroClientesmts/)
> Lista, cadastro, edição, busca e inativar/reativar funcionando no navegador, com **dados fictícios** salvos só no seu aparelho. O sistema completo é o ASP.NET Core deste repositório (veja "Como rodar").

> ⚠️ Demonstração: os dados de exemplo são **fictícios** (`@exemplo.com`) e só são criados em ambiente de desenvolvimento. Nunca versione banco de dados nem dados reais de clientes.

## 🛠️ Ferramentas
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8
- SQLite
- Razor
- xUnit

## 💻 Linguagens usadas
- C#
- HTML
- CSS
- JavaScript
- SQL

## Telas do sistema rodando

| Lista de clientes | Novo cliente | Detalhes do cliente |
|---|---|---|
| <img src="imagens/01-lista-clientes.svg" width="300" alt="Lista de clientes"> | <img src="imagens/02-novo-cliente.svg" width="300" alt="Novo cliente"> | <img src="imagens/03-detalhes-cliente.svg" width="300" alt="Detalhes do cliente"> |

<p align="center">
  <img src="imagens/04-lista-celular.svg" width="240" alt="Lista de clientes no celular"><br>
  <em>No celular (layout responsivo)</em>
</p>

*Telas reais do sistema .NET rodando localmente, somente com clientes fictícios de exemplo.*

## Funcionalidades

- **Listagem** com busca por nome, e-mail ou telefone; filtro por ativos/inativos/todos; ordenação por nome, e-mail ou data de cadastro; **12 clientes por página**.
- **Cadastro e edição** com validação no navegador e no servidor: nome obrigatório, e-mail válido e **único**, telefone, **CPF/CNPJ opcional com validação dos dígitos verificadores**, endereço, cidade, UF, CEP e observações.
- **Detalhes** completos do cliente, com datas de cadastro e última atualização.
- **Exclusão lógica**: “inativar” tira o cliente da lista de ativos sem apagar o histórico; é possível **reativar** depois.
- Máscaras de telefone, CEP e CPF/CNPJ em JavaScript puro; mensagens de sucesso/erro; confirmação antes de inativar; estado vazio amigável.
- Proteção contra envio duplicado/forjado (antiforgery), formulário só com campos editáveis (sem overposting), tratamento de e-mail duplicado e de edição simultânea (concorrência).
- Cabeçalhos de segurança básicos, HTTPS/HSTS fora de desenvolvimento e página de erro amigável.

## Tecnologias

C# · ASP.NET Core MVC (.NET 8 LTS) · Entity Framework Core 8 · SQLite (padrão, sem instalar servidor de banco) · Razor · HTML5/CSS3 · JavaScript puro · xUnit (testes)

## Como rodar

Pré-requisito: SDK do .NET 8.

```bash
dotnet restore
dotnet run
```

Abra o endereço exibido no terminal (por padrão `https://localhost:5001`). Na primeira execução o banco local `clientes.db` é criado automaticamente; em desenvolvimento, três clientes fictícios de exemplo são inseridos. Para trocar o banco, ajuste `ConnectionStrings:DefaultConnection` no `appsettings.json` (sem segredos no Git; use variáveis de ambiente/User Secrets para dados sensíveis).

## Testes

```bash
dotnet test mts_create.Tests/mts_create.Tests.csproj
```

Os testes cobrem validação de CPF/CNPJ, campos obrigatórios, e-mail duplicado, busca/filtro e inativação lógica, usando SQLite em memória. Em 27/12/2026 o sistema foi compilado e rodado de verdade (SDK .NET 8.0.428): build sem erros nem avisos, **9 de 9 testes passando** e fluxo completo conferido na tela (listar, cadastrar, buscar, editar, detalhes, inativar e reativar).

## Estrutura

```text
Controllers/          ClienteController (CRUD) e HomeController (erro)
Models/               Cliente + validação de CPF/CNPJ
ViewModels/           Formulário seguro e modelo da listagem/paginação
Data/                 AppDbContext (EF Core) e dados fictícios de desenvolvimento
Views/Cliente/        Index, Create, Edit, Details, Delete e formulário parcial
Views/Shared/         Layout MTS, validação e página de erro
wwwroot/              CSS e JavaScript (máscaras e confirmação)
mts_create.Tests/     Testes xUnit
docs/boas-praticas/   Documentação de boas práticas (9 documentos)
docs/index.html       Demonstração clicável (link no topo deste README)
imagens/              Telas reais do sistema rodando
```

## Segurança e LGPD

- Nenhum dado real de cliente nem segredo neste repositório; banco local ignorado pelo Git.
- E-mail único no banco e na aplicação; exclusão lógica preserva histórico para auditoria.
- Antes de usar com clientes reais: publicar atrás de HTTPS, adicionar autenticação/autorização (login), backups do banco, política de privacidade e rotina de atendimento aos direitos do titular (LGPD).

## Roadmap

- Login de usuários com perfis (administrador/operador).
- Exportação CSV e importação de clientes.
- Migrations versionadas do EF Core e opção SQL Server/PostgreSQL.
- Histórico de alterações por cliente.

**Autor:** Márcio Teles — [Portfólio](https://tsmarcio.github.io/powerbi-portfolio/)
