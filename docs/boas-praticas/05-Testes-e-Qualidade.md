# Testes e qualidade

Projeto `mts_create.Tests` (xUnit) cobrindo: validação de CPF/CNPJ pelos dígitos verificadores, nome/e-mail obrigatórios e formato, recusa de e-mail duplicado, busca com filtro de ativos e inativação lógica sem apagar o registro, usando SQLite em memória. Executar com `dotnet test mts_create.Tests/mts_create.Tests.csproj`. Verificação manual recomendada: fluxo completo cadastrar → buscar → editar → inativar → reativar, em tela de celular e computador.

## Resultado real de 27/12/2026

Primeira compilação de verdade do projeto (SDK .NET 8.0.428): build **sem erros e sem avisos**, após a correção mínima de excluir a pasta de testes da compilação do projeto principal. Os **9 testes** (5 casos de CPF/CNPJ + nome/e-mail obrigatórios + e-mail duplicado + busca/filtro + inativação lógica) foram executados e **todos passaram (9/9)**. Registro honesto: neste ambiente de preparação o executor padrão `dotnet test` abortou por falha de conexão com o processo de testes (limitação do ambiente, não dos testes); os mesmos testes foram então executados diretamente, um a um, com o resultado acima. Além disso, o fluxo manual completo foi conferido no sistema rodando: listar, cadastrar, buscar, editar, detalhes, inativar e reativar, em tela de computador e de celular (telas em `imagens/`).
