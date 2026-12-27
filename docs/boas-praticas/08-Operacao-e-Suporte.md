# Operação e suporte

Operação local/demo: `dotnet run`; o banco `clientes.db` fica ao lado da aplicação e pode ser copiado para backup (com o sistema parado). Problemas comuns: e-mail duplicado (mensagem na tela), porta ocupada (fechar a outra execução) e banco antigo incompatível após mudança de modelo (apagar o `clientes.db` local de demonstração e rodar de novo; nunca fazer isso com dados reais sem backup). Suporte: MTS Informática e Consultoria, pelo portfólio do autor. Roadmap: login, exportação CSV, migrations versionadas e histórico de alterações.
