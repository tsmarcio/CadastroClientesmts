# Instalação e configuração

Pré-requisito: SDK do .NET 8. Na raiz do projeto: `dotnet restore` e `dotnet run`; abrir o endereço exibido no terminal. O banco local é criado na primeira execução e, em desenvolvimento, recebe três clientes fictícios de exemplo. Configuração: `ConnectionStrings:DefaultConnection` no `appsettings.json`; segredos, quando existirem, vão em variáveis de ambiente ou User Secrets, nunca no Git. Para produção, publicar atrás de HTTPS e trocar o banco conforme a necessidade (migrations versionadas estão no roadmap).
