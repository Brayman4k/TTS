# TTS do Braya

**Transforme mensagens da live em voz, usando sua própria conta Google Cloud.**

[Baixar para Windows](https://github.com/Brayman4k/TTS/releases/latest) · [Tutorial completo](TUTORIAL.md) · [Relatar um problema](https://github.com/Brayman4k/TTS/issues)

![Como o TTS do Braya funciona](docs/images/como-funciona.svg)

## 1. O que o projeto faz

O TTS do Braya é um aplicativo para Windows que converte texto em áudio com o **Google Cloud Text-to-Speech**. Você pode digitar uma frase na janela ou chamar o programa a partir do seu bot de live.

- Vozes em português brasileiro, português de Portugal, espanhol e inglês.
- Controles de volume e reprodução.
- Importação, troca e remoção da sua própria chave JSON.
- Credencial protegida pelo Windows, separada dos arquivos do programa.
- Nenhuma chave do autor incluída no instalador ou no código.

**O programa não se conecta sozinho ao chat da Twitch.** Para ler mensagens automaticamente, configure seu bot para executar o aplicativo com os argumentos descritos abaixo.

## 2. O que você precisa

| Requisito | Detalhe |
| --- | --- |
| Windows | Windows 10 ou 11 de 64 bits, com interface gráfica |
| .NET Framework | Versão 4.7.2 ou superior; [download oficial Microsoft](https://dotnet.microsoft.com/download/dotnet-framework/net472) |
| Internet | Necessária para gerar o áudio |
| Google Cloud | Projeto próprio, faturamento ativo e Cloud Text-to-Speech API habilitada |
| Credencial | Arquivo JSON de uma conta de serviço do seu projeto |
| Integração com a live | Bot capaz de executar um programa com argumentos; OBS para capturar o áudio |

A API pode gerar **cobranças na sua conta Google Cloud**. Consulte os [preços oficiais](https://cloud.google.com/text-to-speech/pricing) e acompanhe as cotas. O projeto não oferece uso gratuito ilimitado. Alertas de orçamento não interrompem automaticamente o consumo.

## 3. Baixar e instalar

1. Abra [Releases](https://github.com/Brayman4k/TTS/releases/latest).
2. Baixe **TTS-do-Braya-1.1.0-Setup.exe**.
3. Execute o instalador no usuário do Windows que utilizará o TTS.
4. Abra **TTS do Braya** pelo menu Iniciar.
5. Configure sua chave conforme as próximas seções.

A instalação é feita em `%LOCALAPPDATA%\Programs\BrayaTTS`, sem exigir administrador. Para desinstalar, use **Configurações do Windows → Aplicativos → TTS do Braya**. A credencial local é preservada; se quiser removê-la, clique em **Remover chave** antes de desinstalar.

O instalador não possui assinatura digital. Confira a origem do download e o SHA-256 publicado no Release. Há também uma versão portátil: extraia todo o ZIP, mantendo o executável e as DLLs juntos.

## 4. Criar o projeto Google e obter o JSON

![Guia ilustrado para obter o JSON](docs/images/google-json.svg)

### 4.1 Preparar o projeto

1. Entre no [Console do Google Cloud](https://console.cloud.google.com/).
2. No seletor de projetos, crie um projeto ou escolha um projeto seu.
3. Em **Faturamento**, vincule uma conta de faturamento ao projeto.
4. Vá a **APIs e serviços → Biblioteca**.
5. Pesquise **Cloud Text-to-Speech API**, abra o resultado correspondente e clique em **Ativar**.

### 4.2 Criar a conta de serviço

1. No mesmo projeto, abra **IAM e administrador → Contas de serviço**.
2. Clique em **Criar conta de serviço**.
3. Use um nome fácil de reconhecer, como `tts-live`, e conclua a criação.
4. Não conceda Proprietário, Editor ou permissões de Storage por conveniência. O aplicativo apenas sintetiza áudio. Se a organização exigir permissões adicionais para consumir APIs, peça ao administrador somente as necessárias.

### 4.3 Baixar a chave JSON

1. Abra a conta de serviço que você acabou de criar.
2. Entre na aba **Chaves**.
3. Clique em **Adicionar chave → Criar nova chave**.
4. Escolha **JSON** e clique em **Criar**.
5. Guarde o arquivo baixado em uma pasta privada no computador.

**Esse arquivo contém uma chave privada. Não envie ao autor, não compartilhe na live e não publique no GitHub.** Não é uma API key do AI Studio/Gemini. Caso sua organização bloqueie a criação de chaves, consulte o administrador.

## 5. Inserir a chave e testar

![Guia ilustrado de configuração do aplicativo](docs/images/configurar-app.svg)

1. Abra o aplicativo sem argumentos.
2. Clique em **Configurar Google Cloud...**.
3. Selecione o JSON baixado do Google Cloud.
4. Aguarde a confirmação de que a chave foi salva.
5. Digite uma frase curta, escolha **Portugues-BR** e clique em **Falar**.
6. Confira a mensagem **Conexão confirmada** e se ouviu o áudio no dispositivo correto.

A confirmação de importação valida o arquivo; o teste de conexão só acontece ao gerar áudio. Em outra conta do Windows ou outro computador, importe a chave novamente.

## 6. Integrar com seu bot de live

Configure a ação do bot para executar o aplicativo com texto, usuário e idioma:

```text
TTS.exe "Olá, pessoal!" "Visitante" "Portugues-BR"
```

No instalador, o executável fica em `%LOCALAPPDATA%\Programs\BrayaTTS\TTS.exe`. Use o caminho completo na configuração do bot. Os idiomas aceitos são `Portugues-BR`, `Portugues-PT`, `Espanhol` e `Ingles`. Usuário e idioma são opcionais.

Configure a chave primeiro e execute o bot no mesmo usuário do Windows. Cada execução abre uma janela; não existe fila compartilhada entre processos. Serialize os acionamentos no bot para evitar falas simultâneas. Passe mensagens como argumentos, sem concatenar conteúdo do chat em comandos de PowerShell/cmd.

No OBS, capture a saída do aplicativo ou o dispositivo de áudio usado pelo Windows, conforme sua configuração.

## 7. Privacidade e credenciais

O JSON importado é armazenado com **DPAPI do Windows para o usuário atual** em `%LOCALAPPDATA%\BrayaTTS\google-credential.dat`. Não é preciso configurar variáveis de ambiente. A proteção em disco não impede acesso por programas executados na mesma conta do Windows.

O JSON original não é apagado. **Remover chave** apaga a configuração local do TTS, sem revogar a chave no Google Cloud. Para revogar, exclua a chave na aba **Chaves** da conta de serviço. O texto de síntese é enviado ao Google Cloud; o áudio fica em memória.

## 8. Problemas comuns

| Problema | O que verificar |
| --- | --- |
| Chave não importada | Use o JSON original de uma conta de serviço e confira a permissão de leitura |
| Acesso negado | Projeto, API habilitada, faturamento e permissões da conta de serviço |
| Chave recusada | Chave/conta ativa e relógio do Windows correto |
| Cota esgotada | Limites e faturamento no Console do Google Cloud |
| Áudio gerado sem som | Volume do TTS, mixer do Windows e dispositivo de saída |
| Aplicativo não abre | Runtime .NET Framework e arquivos completos da instalação |

Consulte o [tutorial completo](TUTORIAL.md) para troca de chave e diagnóstico.

## 9. Compilar o projeto

Use Visual Studio 2022 ou Build Tools com desenvolvimento desktop .NET e targeting pack do .NET Framework 4.7.2:

```powershell
nuget restore TTS.sln
msbuild TTS.sln /p:Configuration=Release /p:SignManifests=false
powershell -NoProfile -File installer/build.ps1
```

O instalador é empacotado com o IExpress do Windows. Os scripts estão em [installer](installer). Não distribua arquivos JSON de credenciais nem o instalador antigo de 2022.

## 10. Estado desta versão

Versão **1.1.0**, com configuração individual de credenciais. Compilação, testes locais de armazenamento e interface foram verificados. A síntese autenticada com uma conta Google real ainda precisa ser validada pelo usuário; o botão **Falar** permite fazer esse teste após configurar o projeto. As bibliotecas Google/gRPC são herdadas do projeto original e ainda não passaram por uma modernização completa.

## Referências oficiais

- [Primeiros passos do Google Cloud Text-to-Speech](https://docs.cloud.google.com/text-to-speech/docs/get-started)
- [Criar e excluir chaves de contas de serviço](https://docs.cloud.google.com/iam/docs/keys-create-delete)
- [Autenticação do Text-to-Speech](https://docs.cloud.google.com/text-to-speech/docs/authentication)

Os guias visuais são ilustrações do fluxo, não capturas do Console do Google. A posição e o idioma dos menus podem variar.
