# Cadastro de Clientes MTS — Visão geral

Sistema ASP.NET Core MVC (.NET 8) de cadastro de clientes com CRUD completo: busca, filtro ativo/inativo, ordenação, paginação de 12 por página, validações em português (incluindo CPF/CNPJ opcional), exclusão lógica com reativação e layout responsivo no padrão MTS. Banco SQLite por padrão via Entity Framework Core; dados de exemplo fictícios só em desenvolvimento.

## Documentos desta pasta
- [Requisitos](01-Requisitos.md)
- [Arquitetura](02-Arquitetura.md)
- [Instalação e configuração](03-Instalacao-e-Configuracao.md)
- [Manual do usuário](04-Manual-do-Usuario.md)
- [Testes e qualidade](05-Testes-e-Qualidade.md)
- [Segurança e privacidade](06-Seguranca-e-Privacidade.md)
- [Changelog](07-Changelog.md)
- [Operação e suporte](08-Operacao-e-Suporte.md)

## Estado conferido em 27/12/2026

Sistema compilado e rodado de verdade (SDK .NET 8.0.428): build sem erros nem avisos, 9 de 9 testes passando e fluxo completo conferido (listar, cadastrar, buscar, editar, detalhes, inativar e reativar), somente com dados fictícios. Demonstração clicável: https://raw.githack.com/tsmarcio/CadastroClientesmts/main/docs/index.html (dados fictícios salvos no navegador; o sistema completo é o .NET deste repositório). Telas reais em `imagens/` na raiz do repositório.
