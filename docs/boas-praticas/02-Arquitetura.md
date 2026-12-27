# Arquitetura

ASP.NET Core MVC (.NET 8 LTS) em camadas simples: `Controllers` (regras de tela e fluxo), `Models` (entidade Cliente e validação de documento), `ViewModels` (formulário só com campos editáveis e modelo da listagem), `Data` (AppDbContext do EF Core e seed fictício de desenvolvimento) e `Views` Razor com layout próprio em CSS/JS puros (sem framework de front-end). Persistência em SQLite por padrão (`clientes.db`, criado com EnsureCreated), com índice único de e-mail; a string de conexão fica em `appsettings.json`, sem segredo. Testes xUnit em projeto separado, com SQLite em memória.

## Demonstração pública

`docs/index.html` é uma demonstração estática (HTML/CSS/JavaScript puros, dados fictícios no `localStorage` do navegador) publicada a partir do próprio repositório pelo GitHub Pages, habilitado em Settings → Pages com branch `main` e pasta `/docs`, no endereço oficial `https://tsmarcio.github.io/CadastroClientesmts/`. Ela espelha as telas e a identidade amarelo/preto do sistema, mas **não** substitui o sistema completo: regras, validações no servidor e banco são do ASP.NET Core/EF Core/SQLite. Correção feita ao compilar pela primeira vez: o projeto principal passou a excluir a pasta `mts_create.Tests` da própria compilação (os testes têm projeto próprio), sem mudar nenhuma tela ou regra.
