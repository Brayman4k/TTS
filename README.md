# TTS 4K

Transforme texto e mensagens da live em voz usando **Google Cloud ou ElevenLabs**, com sua própria conta.

[Baixar instalador](https://github.com/Brayman4k/TTS/releases/download/v1.4.8/TTS-4K-1.4.8-Setup.exe) · [Versão portátil](https://github.com/Brayman4k/TTS/releases/download/v1.4.8/TTS-4K-1.4.8-Portable.zip) · [Tutorial](TUTORIAL.md)

## Versão 1.4.8

Botões do histórico dimensionados para texto e ícone em uma linha; quando necessário, a barra organiza os botões em mais de uma fileira. Botões da janela de chave ElevenLabs ampliados. A sessão Twitch salva é restaurada e validada na abertura normal, sem abrir o navegador automaticamente. Isso não inicia a leitura de resgates: clique em **Iniciar resgates** quando estiver pronto. Sessões expiradas ou revogadas podem exigir nova autorização.

Navegação de configurações com painéis próprios, sem a moldura branca do controle de abas do Windows. Em espaços menores, os botões de seção ocupam mais de uma linha. Ctrl+Tab e Ctrl+Shift+Tab alternam as seções.

Escolha **Escuro** ou **Claro** em **Configurações → Aplicativo → Tema**. A mudança é imediata na tela principal, configurações e histórico, e fica salva para as próximas aberturas. O menu da bandeja acompanha o tema. O escuro continua sendo o padrão; o claro usa fundos claros, texto escuro e destaques vermelhos. Diálogos nativos do Windows seguem o sistema.

Ícones vetoriais nos botões e abas para identificar configurações, histórico, voz, reprodução, volume, salvamento, exclusão e atualizações. Os textos foram mantidos e os ícones de pausa e mudo acompanham o estado da reprodução. Sem dependências de fontes de emoji ou imagens externas.

### Inicialização e atualizações (incluídas desde a 1.4.4)

Em **Configurações → Aplicativo**:
- **Iniciar com o Windows** registra o executável atual apenas para o usuário do Windows, sem exigir administrador. Na versão portátil, mantenha a pasta no mesmo local; se movê-la, reative a opção. O Gerenciador de Tarefas do Windows também pode desabilitar programas de inicialização.
- **Verificar atualizações automaticamente ao abrir** consulta a última release estável pública do GitHub ao abrir a interface, sem bloquear a consulta de vozes. Começa desmarcada. Chamadas com argumentos de bots não fazem essa consulta automática.
- **Verificar atualizações agora** permite consultar manualmente, inclusive com a opção automática desmarcada.
- O aviso oferece **Baixar e instalar**, **Ignorar** (fecha o aviso nesta sessão) e **Não me notificar novamente** (desativa a verificação automática até ser reativada nas configurações).

O pacote é baixado somente após a escolha do usuário. O aplicativo confere tamanho e SHA-256 informado pelo GitHub; sem essas informações, não utiliza o arquivo. Na versão instalada, fecha o TTS e inicia o instalador, interrompendo áudio e descartando a fila de resgates. Na versão portátil, o botão muda para **Baixar versão portátil** e salva o ZIP no local escolhido, mantendo o TTS aberto. Extraia o ZIP em uma pasta nova e feche a versão atual antes de abrir a nova. Configurações, chaves e histórico permanecem no perfil do mesmo usuário do Windows. Ao mudar de pasta, reative Iniciar com o Windows no novo executável. Se a consulta ou download falhar, o TTS permanece aberto. A atualização não é instalada silenciosamente.

O modo instalado é reconhecido pelo caminho registrado na desinstalação do Windows. Uma cópia executada fora desse caminho usa o modo portátil; ambos os modos são identificados nas configurações.

Compilação verificada; testes manuais de inicialização, aviso, download e instalação pendentes.

## Versão 1.4.3

- Tema preto, cinza e vermelho, com texto claro nos controles e configurações em janela separada.
- Lista da ElevenLabs mostra os nomes das vozes, sem os IDs técnicos.
- Histórico com reprodução, seleção múltipla, exclusão e salvamento permanente; limpeza automática dos áudios recentes.
- Minimizar ou fechar para a bandeja, com opções independentes, e janela sempre visível.
- Volume de 0 a 100%, mudo, pausar/continuar, repetir e salvar o último áudio em WAV.
- Login Twitch pelo navegador, escolha de recompensa com mensagem e fila de resgates.
- Campo de idioma visível somente no Google; modelo visível somente na ElevenLabs.

- Seletor de provedor: Google Cloud ou ElevenLabs.
- Vozes carregadas da API do provedor, sem lista fixa no programa.
- Google: vozes filtradas pelo idioma selecionado; escolha salva por idioma.
- ElevenLabs: todas as páginas de vozes da conta e modelos que oferecem Text to Speech.
- Voz e modelo escolhidos ficam salvos para as próximas execuções e chamadas pelo bot.
- Chaves separadas e protegidas com DPAPI para o usuário atual do Windows.
- Parar cancela a requisição pendente e impede a reprodução tardia. Uma geração já aceita pelo provedor pode consumir créditos.
- Alterar o volume afeta a reprodução atual, sem nova chamada à API e sem mudar o volume dos outros aplicativos.

A lista retornada pela API não garante acesso a todas as vozes ou modelos: permissões, plano e limites do provedor continuam valendo. Não há troca automática de provedor nem repetição automática de gerações pagas.

## Baixar e configurar

Windows 10/11 de 64 bits, .NET Framework 4.7.2 ou superior e internet.

1. Instale `TTS-4K-1.4.8-Setup.exe` ou extraia todo o pacote portátil.
2. Abra **TTS 4K → Configurações → Voz e API** e escolha o provedor.
3. Clique em **Configurar Google Cloud...** para importar o JSON de conta de serviço, ou **Configurar ElevenLabs...** para colar sua API key.
4. O aplicativo consulta as vozes da API. Use **Atualizar vozes** para atualizar a lista.
5. Escolha uma voz e, no ElevenLabs, um modelo. Na primeira utilização, a seleção é manual.
6. Volte à tela principal, digite uma frase e clique em **Gerar e falar**. A geração consome a cota/créditos da sua conta.

No Google, escolha o idioma antes da voz. No ElevenLabs, o idioma é inferido pelo modelo a partir do texto; o seletor de idioma do Google fica oculto. Escolha uma voz/modelo adequado ao idioma desejado.

O instalador não tem assinatura digital. Os hashes SHA-256 acompanham os pacotes.

## Integração com bots de live

A integração nativa está em **Configurações → Twitch**. Clique em **Conectar com Twitch**, autorize a conta do canal no navegador, escolha uma recompensa que exija texto e clique em **Iniciar resgates**. O usuário não precisa copiar tokens ou cadastrar um aplicativo.

O login usa OAuth com PKCE e permissão `channel:read:redemptions`. A sessão fica criptografada com DPAPI. EventSub WebSocket recebe os resgates e tenta reconectar após uma queda; eventos perdidos durante a desconexão não são recuperados automaticamente. O TTS não cria recompensas, conclui resgates nem devolve pontos: revise falhas e descartes no painel da Twitch.

A fila guarda até 30 mensagens em memória. Mensagens vazias, duplicadas ou acima do limite configurado são ignoradas (padrão: 300 caracteres). Falha na geração pausa a fila. **Parar** também pausa a fila; **Retomar fila** continua as pendentes. **Pausar fila** deixa o áudio atual terminar. **Limpar fila** remove apenas as pendentes. Encerrar o aplicativo descarta a fila. Não há repetição automática de uma geração paga que falhou.

Para bots externos capazes de executar um programa com argumentos:

```text
"TTS 4K.exe" "Olá, pessoal!" "Visitante" "Portugues-BR"
```

Configure o provedor e a voz pela interface primeiro, no mesmo usuário do Windows do bot. O programa usa o provedor salvo e consulta a API para restaurar a voz selecionada. Uma voz removida ou indisponível exige nova escolha; outra voz não é escolhida silenciosamente.

O terceiro argumento controla o idioma no Google: `Portugues-BR`, `Portugues-PT`, `Espanhol` ou `Ingles`. No ElevenLabs vale a voz/modelo salva. Cada chamada abre sua própria janela; serialize os acionamentos no bot para evitar falas sobrepostas. Passe argumentos sem concatenar conteúdo do chat em comandos de shell. Capture a saída de áudio no OBS.

## Instalação, atualização e privacidade

A instalação usa `%LOCALAPPDATA%\Programs\TTS4K`, o executável é `TTS 4K.exe` e o menu Iniciar mostra **TTS 4K**. Atualize os caminhos em bots externos para o novo executável. Na primeira abertura, o programa migra a pasta de dados da versão anterior para `%LOCALAPPDATA%\TTS4K`, preservando chaves, preferências e histórico. Se a pasta nova já existir, ela não é sobrescrita nem mesclada automaticamente. Feche versões antigas antes de atualizar. Os arquivos da instalação anterior não são apagados automaticamente.

Configurações em `%LOCALAPPDATA%\TTS4K`:

- `google-credential.dat`: JSON Google criptografado.
- `elevenlabs-credential.dat`: API key ElevenLabs criptografada.
- `speech-options.json`: vozes, janela, volume e recompensa; não contém chaves.
- `twitch-session.dat`: tokens Twitch criptografados.

DPAPI protege os arquivos em disco, mas programas na mesma conta do Windows podem acessá-los. **Remover chave** remove somente a chave local do provedor selecionado; revogue-a no painel do provedor se necessário. A desinstalação preserva as credenciais e preferências. Nenhuma chave é incluída nos pacotes.

O texto e o nome do espectador, quando informado, são enviados ao provedor selecionado. Com o histórico ativado (padrão), o áudio e o texto lido também são armazenados em `%LOCALAPPDATA%\TTS4K\AudioHistory`. Com ele desativado, novas gerações ficam somente na memória, salvo exportação manual. O WAV exportado mantém o volume original da geração. Não há garantia de retenção zero no provedor. No ElevenLabs, o áudio PCM de 24 kHz é convertido para WAV em memória.

## Janela e bandeja

Em **Configurações → Aplicativo**, escolha minimizar para a bandeja, manter aberto ao fechar ou manter a janela sempre visível. As opções de bandeja começam desativadas. Dê dois cliques no ícone para restaurar; use **Sair** no menu do ícone para encerrar.

Atalhos na tela principal: **Ctrl+Enter** gera e fala, **Esc** interrompe, **Ctrl+,** abre configurações. Repetir e salvar o último áudio não geram chamadas à API.

## Twitch: configuração do distribuidor

O Client ID público é configurado uma vez em `TTS/App.config`, chave `TwitchClientId`, e acompanha o pacote. Não é um segredo. Nunca distribua Client Secret. No console Twitch, o aplicativo deve ser **Public**, com retorno exato `http://localhost:43871/`. O callback escuta somente o loopback durante a autorização, por no máximo cinco minutos. O usuário final apenas faz login no navegador.

Kick e YouTube ainda não estão integrados nesta versão.

## Compilar e verificar

Visual Studio 2022/Build Tools, desenvolvimento desktop .NET e targeting pack 4.7.2:

```powershell
nuget restore TTS.sln
msbuild TTS.sln /p:Configuration=Release /p:SignManifests=false
powershell -NoProfile -File tests/run.ps1
powershell -NoProfile -File installer/build.ps1
```

A versão 1.4.3 foi compilada em Release. A nova interface, instalação, migração, histórico e integração Twitch ainda precisam de validação manual completa. Consulte [VALIDACAO.md](VALIDACAO.md) para o histórico e [validação 1.4.3](VALIDACAO-1.4.3.md) para o escopo desta entrega.

## Referências

- [Google: listar vozes](https://docs.cloud.google.com/text-to-speech/docs/reference/rest/v1/voices/list)
- [ElevenLabs: listar vozes](https://elevenlabs.io/docs/api-reference/voices/search)
- [ElevenLabs: gerar áudio](https://elevenlabs.io/docs/api-reference/text-to-speech/convert)

## Histórico de áudios

Abra **Histórico** na tela principal. Selecione um item para ouvir (ou dê dois cliques). Use Ctrl/Shift para selecionar vários; **Excluir selecionados** pede confirmação e remove os WAVs e suas descrições. Reproduzir não chama a API. Ao ouvir pelo histórico, a fila Twitch é pausada para evitar sobreposição.

**Salvar selecionados** guarda os itens na subpasta `AudioHistory/Salvos`, com estado **Salvo** na lista. Eles ficam fora da limpeza automática; o espaço deles aparece separado. A exclusão manual pode remover recentes e salvos. Arquivos exportados com **Salvar WAV** não são afetados.

Em **Configurações → Histórico**, ajuste o salvamento de novas gerações, a retenção (padrão 7 dias) e o limite dos recentes (padrão 250 MB). **Aplicar e limpar recentes** salva os limites e os aplica imediatamente. A manutenção também roda ao abrir o aplicativo, após gerar áudio e a cada hora. Os mais antigos são removidos primeiro. Salvos podem ultrapassar o limite e precisam ser excluídos manualmente. Desativar o salvamento não apaga o histórico existente nem desativa a retenção dos recentes.

Até a versão 1.3.0, os áudios ficavam apenas em memória, exceto exportações; não havia um cache de áudio em `%TEMP%`. A versão 1.4.3 usa a pasta própria acima. Desinstalar preserva o histórico, assim como as credenciais. Para removê-lo, selecione os itens na tela de histórico antes de desinstalar.

O campo **Nome antes da mensagem (opcional)** acrescenta “Nome falou:” à mensagem manual. Nos resgates, o nome vem da Twitch, conforme a opção de leitura do nome.
