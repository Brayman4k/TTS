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

## TTS 4K 1.2.0 — revisão local, sem publicação

- Google Cloud: consulta ListVoices por idioma; síntese recebe o ID escolhido na interface.
- ElevenLabs: consulta paginada de /v2/voices, modelos TTS de /v1/models e síntese PCM 24 kHz com voz/modelo selecionado.
- Preferências separadas por provedor e por idioma Google; chave ElevenLabs protegida com DPAPI.
- Timeout, cancelamento, mensagens de erro sem ecoar respostas contendo segredos e bloqueio de redirecionamentos HTTP.
- Compilação Release passou. 27 verificações automatizadas passaram com HTTP simulado: paginação, autenticação, seleção de voz/modelo, áudio WAV/volume, erros, cancelamento, criptografia e persistência. Executar tests/run.ps1 após compilar.
- Nenhuma chamada de síntese real foi feita. Listagem e áudio autenticados em Google Cloud e ElevenLabs ainda precisam ser validados com as contas do usuário. Estes testes simulados não comprovam permissões, saldo, compatibilidade de cada voz/modelo nem qualidade do áudio real.
- A versão 1.2 alterou o nome visível; a padronização dos caminhos e executável foi concluída na 1.4.1.

- Interface aberta e conferida em Google Cloud e ElevenLabs; seletores exibidos corretamente e mensagem de credencial ausente confirmada.
- Instalador 1.2.0 gerado após corrigir a chamada ao IExpress. Extração sem instalar retornou código 0; SHA-256 do payload extraído corresponde ao original. A instalação 1.1.0 existente não foi substituída e a atualização completa instalada ainda não foi exercitada.

## TTS 4K 1.3.0 — revisão local

- Interface renovada; configurações separadas e idioma Google condicional.
- Volume dedicado ao aplicativo, mudo, pausa, repetição e exportação WAV.
- 53 verificações de API, áudio e integração passaram com HTTP simulado; o teste do dispositivo de reprodução usou silêncio. Mais 9 verificações de janela passaram usando preferências temporárias isoladas: alternância de provedor, configurações, minimizar/fechar/restaurar pela bandeja, saída explícita e encerramento Windows.
- OAuth Twitch com PKCE, sessão DPAPI, validação de token, seleção de recompensa, EventSub e fila implementados. O Client ID público fornecido foi incluído na configuração da distribuição.
- O login real, recebimento ao vivo, renovação real de token e reconexão real do EventSub NÃO foram validados. A síntese real Google/ElevenLabs também continua pendente. Os testes simulados não comprovam esses fluxos externos.
- A compilação e o empacotamento finais são feitos sem abrir o aplicativo. Os testes manuais desta entrega ficam com o usuário. A instalação existente não é atualizada automaticamente.

## TTS 4K 1.4.1 — histórico

Histórico persistente com metadados, reprodução, seleção múltipla, exclusão confirmada e salvamento permanente em subpasta Salvos. Retenção de recentes por prazo e espaço; arquivos salvos e exportações manuais são preservados pela limpeza automática. As operações são serializadas entre instâncias por mutex, usam IDs GUID e rejeitam links/junctions. Falha de gravação não impede a reprodução do áudio gerado.

Verificação desta entrega: compilação Release e revisão do código. Conforme solicitado, o aplicativo não foi aberto e os fluxos de histórico/limpeza/exclusão não foram executados no perfil do usuário. A validação funcional desta versão fica para teste manual; resultados das versões anteriores não comprovam o histórico novo.

## Padronização de nome — 1.4.1

Nome do produto, projeto Visual Studio, janelas, atalhos, instalador e executável padronizados como TTS 4K. Dados e instalação usam TTS4K. Os identificadores antigos restam somente na lógica de migração e identificação da instalação anterior. A migração de dados é feita na primeira abertura, somente quando a pasta de destino ainda não existe. Compilação verificada; migração e instalação não executadas no perfil do usuário, conforme preferência por testes manuais.

## Diagnóstico ElevenLabs — 1.4.2

A falha reportada ocorreu ao inserir a chave, na consulta de vozes/modelos, sem síntese. A mensagem anterior de HTTP 400/422 citava texto/voz/modelo indevidamente para qualquer endpoint. A versão nova identifica a etapa, o HTTP, o status e o detalhe estruturado da API, removendo a chave conhecida e valores com aparência de token. Não grava resposta bruta ou credenciais em logs. Na configuração, o detalhe aparece em uma janela copiável com Ctrl+C.

As consultas GET /v2/voices?page_size=100 e GET /v1/models foram conferidas na documentação oficial. A causa concreta da recusa na conta ainda depende da resposta detalhada obtida pelo usuário. Nenhuma chamada com sua chave nem teste da interface foi realizado nesta revisão. Compilação Release verificada; não afirmar que a falha externa foi resolvida apenas por melhorar o diagnóstico.

## Publicação 1.4.3

O usuário confirmou que a ElevenLabs passou a funcionar após o diagnóstico de ID da chave usado como segredo. Tema alterado para preto, cinza e vermelho; rótulos das vozes sem IDs. Compilação Release concluída. Não foram executados testes de interface, instalação ou chamadas reais nesta entrega, conforme solicitado. Os testes anteriores não comprovam estes novos fluxos.
