# Segurança e privacidade

Nenhum dado real de cliente, senha ou segredo neste repositório; banco local e arquivos de configuração sensíveis estão no `.gitignore`. Proteções no código: antiforgery nos formulários, formulário restrito aos campos editáveis (sem overposting), e-mail único no banco e na aplicação, exclusão lógica com histórico, cabeçalhos de segurança básicos e HTTPS/HSTS fora de desenvolvimento. LGPD: antes de operar com clientes reais, adicionar autenticação/autorização, política de privacidade, backups e processo para direitos do titular (acesso, correção e eliminação).

## Demonstração pública

A demonstração do GitHub Pages usa somente clientes fictícios (`@exemplo.com`) e guarda os dados apenas no navegador de quem visita — nada é enviado para servidor. Continua valendo: antes de dados reais, login/autenticação, HTTPS, backups e processo LGPD são obrigatórios; o sistema, do jeito que está, é demonstração/portfólio e base de estudo.
