# Operação e suporte

Operação local/demo: `dotnet run`; o banco `clientes.db` fica ao lado da aplicação e pode ser copiado para backup (com o sistema parado). Problemas comuns: e-mail duplicado (mensagem na tela), porta ocupada (fechar a outra execução) e banco antigo incompatível após mudança de modelo (apagar o `clientes.db` local de demonstração e rodar de novo; nunca fazer isso com dados reais sem backup). Suporte: MTS Informática e Consultoria, pelo portfólio do autor. Roadmap: login, exportação CSV, migrations versionadas e histórico de alterações.

## Endereços

- Demonstração clicável (dados fictícios): https://raw.githack.com/tsmarcio/CadastroClientesmts/main/docs/index.html — servida direto do arquivo `docs/index.html` deste repositório; habilitar o GitHub Pages (Settings → Pages → `main` + `/docs`) cria também o endereço `https://tsmarcio.github.io/CadastroClientesmts/`.
- Sistema completo: `dotnet run` na raiz do projeto (SDK .NET 8).

Pendências honestas antes de uso real: login/autenticação com perfis, migrations versionadas, backup programado do banco e processo LGPD.
