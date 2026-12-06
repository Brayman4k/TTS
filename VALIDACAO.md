# Verificação da alteração — 6/12/2026

Base: branch `master` do repositório Brayman4k/TTS, commit `8ab56751ea98d237e7e8ebd88a286053c4c3043f`.

## Alterações

- Interface para importar e substituir o JSON de conta de serviço, com remoção da configuração local.
- Persistência criptografada com DPAPI no perfil do usuário; a credencial é fornecida explicitamente ao cliente Google.
- Validação do tipo de credencial, campos obrigatórios e endpoint antes de salvar; um JSON inválido não substitui a configuração anterior.
- Removidos o caminho pessoal de Downloads, o ID do projeto antigo e a chamada a Google Storage.
- Removido o arquivo obsoleto `AutenticacaoGoogle.cs`, que não participava da compilação.
- Mensagens de erro sem conteúdo da chave ou detalhes brutos das exceções.
- Geração de áudio fora da thread da interface, prazo de 30 segundos por chamada e reprodução em memória. Parar impede reprodução de uma resposta pendente, sem cancelar uma cobrança já efetuada pela API.
- Corrigido o tratamento de argumentos opcionais. Eliminado o caminho antigo que podia chamar a síntese duas vezes ou acessar argumentos inexistentes. Cada execução tem sua janela, sem fila entre processos.
- Newtonsoft.Json atualizado de 12.0.3 para 13.0.3 após alerta de vulnerabilidade no restore. As demais dependências permanecem nas versões antigas; não houve modernização completa do aplicativo.
- Tutorial em português e exclusões de credenciais no `.gitignore`.

## Testes realizados

- Compilação Release com MSBuild 2022 e assemblies de referência .NET Framework 4.7.2: passou.
- Dez verificações locais com chave RSA sintética, sem conta Google real: importação, criptografia em disco, leitura, rejeição de endpoint externo, preservação da configuração anterior, rejeição de JSON malformado, rejeição de outro tipo de credencial, substituição, rejeição de armazenamento corrompido e remoção: passaram.
- Aplicativo aberto no Windows: layout, idioma padrão, controles de credencial e orientação ao tentar falar sem configuração conferidos.
- Não foi realizada uma síntese autenticada usando uma conta Google real. Importar uma chave válida e clicar em Falar é o teste final de integração, incluindo API, faturamento, permissões e reprodução de áudio.

## Histórico do GitHub

Foram examinados os arquivos dos quatro snapshots listados na branch master: `8ab5675`, `947b1bc`, `e370e4b` e `b178d88`. Nenhum continha arquivos JSON/PFX/PEM/KEY ou padrões de chave privada, JSON de conta de serviço e API key Google pesquisados. Os caminhos pessoais aparecem no histórico antigo, mas não na versão alterada.

Essa verificação cobre os arquivos desses commits, não conteúdos fora da branch, comentários, caches ou credenciais que possam ter sido compartilhadas por outros meios. Não houve alteração ou reescrita de histórico remoto.

## Instalador Windows 1.1.0

Instalador EXE gerado com IExpress do Windows. Instalação e desinstalação silenciosas testadas, incluindo presença do executável, registro em Aplicativos e remoção dos arquivos listados no manifesto. A instalação não exige administrador. O instalador não possui assinatura digital.

## Entrega

Código alterado, instalador e pacote portátil preparados para publicação. O ZIP para Windows contém o executável e suas dependências Windows; não inclui JSON de credenciais, símbolos de depuração ou bibliotecas nativas Linux/macOS. Nenhum instalador antigo foi reaproveitado. A publicação no GitHub é realizada separadamente após estas verificações.
