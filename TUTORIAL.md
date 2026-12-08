# Configurar Google Cloud e ElevenLabs no TTS 4K

Escolha o provedor em **Configurações → Voz e API**. As chaves são independentes e as vozes são carregadas da API. Na tela principal, use **Gerar e falar**.

## ElevenLabs

1. Crie uma API key no painel ElevenLabs, em Developers → API Keys. Habilite acesso a Text to Speech, Voices e Models conforme as permissões disponíveis na conta.
2. Escolha **ElevenLabs** no TTS 4K e clique em **Configurar ElevenLabs...**. Cole a chave na janela do aplicativo; não a envie no chat.
   Use o valor secreto da chave, exibido ao criar ou regenerar a chave, e não o ID da chave. O erro `api_key_id_used_as_api_key` indica que foi informado o ID.
3. O aplicativo consulta as vozes e modelos. Se necessário, clique em **Atualizar vozes**.
4. Selecione uma voz e um modelo com suporte a TTS. A escolha fica salva.
5. Digite uma frase curta e clique em **Gerar e falar**. A geração pode consumir créditos. Carregar a lista não gera áudio.

Na ElevenLabs, o idioma é detectado pelo texto automaticamente. O seletor de idioma foi removido porque não controla sotaques. Escolha uma voz/modelo apropriado. Vozes privadas ou clonadas aparecem conforme o acesso da sua conta. A listagem não garante que seu plano permita gerar com todas elas. Se a chave for recusada, confira as permissões; se a cota acabar, consulte o painel ElevenLabs.

## Google Cloud

Após importar o JSON, escolha o idioma, atualize as vozes e selecione uma voz retornada pela API antes de clicar em **Gerar e falar**. A voz é salva por idioma. Não há voz Wavenet fixa.


Você precisará de uma conta Google e de um projeto próprio no Google Cloud. Este aplicativo usa uma **chave JSON de conta de serviço**, não uma chave de API do Google AI Studio/Gemini.

![Caminho ilustrado para obter o JSON](docs/images/google-json.svg)

## 1. Preparar o projeto

1. Acesse o [Console do Google Cloud](https://console.cloud.google.com/).
2. No seletor de projetos, crie um projeto ou selecione um projeto seu destinado ao TTS.
3. Vincule uma conta de faturamento ao projeto.
4. Em **APIs e serviços → Biblioteca**, procure **Cloud Text-to-Speech API** e clique em **Ativar**.

A geração de áudio pode gerar cobranças na sua conta. Consulte os [preços oficiais](https://cloud.google.com/text-to-speech/pricing) antes de usar em uma live. Configure alertas de orçamento e acompanhe as cotas; um alerta de orçamento não é um bloqueio automático de gastos. Não há promessa de uso gratuito ilimitado.

Referência: [primeiros passos do Text-to-Speech](https://docs.cloud.google.com/text-to-speech/docs/get-started).

## 2. Criar a conta de serviço e baixar a chave

1. No projeto escolhido, entre em **IAM e administrador → Contas de serviço**.
2. Clique em **Criar conta de serviço** e dê um nome, por exemplo `tts-live`.
3. Conclua a criação. Não conceda Proprietário, Editor ou permissões de Storage por conveniência: o aplicativo não lista buckets nem administra o projeto. Caso sua organização exija permissões adicionais para consumo de APIs, peça ao administrador apenas o acesso necessário ao Text-to-Speech.
4. Abra a conta de serviço criada e vá à aba **Chaves**.
5. Selecione **Adicionar chave → Criar nova chave → JSON → Criar**.
6. Guarde o arquivo baixado em uma pasta privada no seu computador.

Se a criação de chaves estiver bloqueada por uma política da organização, procure o administrador. Não desative políticas de segurança para contornar o bloqueio.

Nunca envie esse JSON ao autor do programa, ao chat da live ou ao GitHub. Quem possuir a chave poderá agir como a conta de serviço dentro das permissões concedidas.

Referências: [criar e excluir chaves de contas de serviço](https://docs.cloud.google.com/iam/docs/keys-create-delete) e [autenticação do Text-to-Speech](https://docs.cloud.google.com/text-to-speech/docs/authentication).

## 3. Instalar e inserir sua chave no programa

![Configuração no aplicativo](docs/images/configurar-app.svg)

1. Baixe o instalador em [Releases](https://github.com/Brayman4k/TTS/releases/latest), execute-o e abra TTS 4K no menu Iniciar. Como alternativa, extraia todo o pacote portátil, mantendo o executável e suas dependências juntos.
2. Abra `TTS 4K.exe` sem argumentos.
3. Abra **Configurações → Voz e API**, selecione **Google Cloud** e clique em **Configurar Google Cloud...**.
4. Selecione o JSON baixado do Google Cloud.
5. Escolha o idioma e uma voz carregada da API.
6. Escreva uma frase curta, como `Olá! Meu TTS está configurado.`, escolha o idioma e clique em **Gerar e falar**.
7. Confira se o áudio foi gerado e se ouviu a frase no dispositivo correto.

O programa guarda uma cópia criptografada no seu perfil do Windows. Você não precisa selecionar a chave novamente a cada abertura. Em outro computador ou outro usuário do Windows, importe a chave novamente. O aplicativo não altera a variável `GOOGLE_APPLICATION_CREDENTIALS` e não usa configurações antigas dessa variável.

## 4. Usar nas mensagens da live

Configure o bot da sua preferência para executar `TTS 4K.exe` com a mensagem e o nome do espectador:

```text
"TTS 4K.exe" "Mensagem de teste" "Espectador" "Portugues-BR"
```

Configure a chave antes de habilitar o acionamento pelo chat. Execute o bot na mesma conta do Windows utilizada na configuração do TTS. O envio de mensagens ao aplicativo depende da integração do seu bot; este tutorial não pressupõe um plugin específico.

## 5. Trocar ou remover a chave

- **Trocar:** clique novamente em **Configurar Google Cloud...** e selecione o novo JSON. Um arquivo inválido não substitui a configuração existente.
- **Remover deste computador:** clique em **Remover chave**. Isso remove somente a cópia protegida usada pelo aplicativo, sem apagar seu JSON original.
- **Revogar no Google:** na aba **Chaves** da conta de serviço, exclua a chave correspondente quando não precisar mais dela ou se tiver sido exposta. Remover a configuração do programa não revoga a chave no Google.

## Resolver problemas

| Mensagem ou sintoma | O que conferir |
| --- | --- |
| Chave não importada | Escolha o JSON de conta de serviço baixado do Google Cloud. Uma API key simples, JSON editado, arquivo sem permissão de leitura ou credencial de outro tipo não será aceito. |
| Acesso negado | Confira se selecionou o projeto correto, se a Cloud Text-to-Speech API está ativa, se há faturamento habilitado e se a conta de serviço tem as permissões exigidas pela sua organização. |
| Chave recusada | Verifique se a chave ou conta de serviço foi excluída/desativada e se a data e hora do Windows estão corretas. Importe uma chave válida. |
| Cota esgotada | Consulte as cotas e o faturamento no Console do Google Cloud. |
| Erro de conexão | Verifique internet, firewall e disponibilidade do serviço. |
| Texto ou voz não aceitos | Use uma mensagem menor ou outro idioma. |
| Áudio gerado, mas sem som | Confira volume do TTS, mixer do Windows e dispositivo de saída. |
| Não abre | Extraia todas as DLLs junto do executável e instale o runtime .NET Framework 4.7.2 ou superior. |

Documentação consultada em 6 de dezembro de 2026. Os nomes dos menus do Google podem variar conforme o idioma da conta.

## Twitch: resgates com mensagem

1. Configure uma voz em **Configurações → Voz e API**.
2. Em **Twitch**, clique em **Conectar com Twitch** e autorize a conta do canal no navegador.
3. Escolha uma recompensa que peça texto ao espectador. Se não existir, crie-a no painel da Twitch e atualize a lista.
4. Escolha se deseja ler o nome e o limite de caracteres; clique em **Iniciar resgates**.
5. Use a fila na tela principal para pausar ou limpar mensagens pendentes. Um erro de síntese pausa a fila.

O aplicativo lê os eventos, mas não administra pontos. Resgates descartados, interrompidos ou que falharem devem ser revisados manualmente na Twitch. Não é necessário colar tokens no TTS.

Em **Configurações → Aplicativo**, ative as opções de minimizar ou fechar para a bandeja. Dê dois cliques no ícone para restaurar. **Sair**, no menu do ícone, encerra o aplicativo e as conexões.

## Histórico e espaço em disco

- Abra **Histórico** para selecionar e ouvir áudios já gerados.
- Use Ctrl/Shift, ou **Selecionar todos**, para escolher vários.
- **Salvar selecionados** guarda os WAVs na subpasta Salvos, fora da limpeza automática.
- **Excluir selecionados** remove definitivamente os selecionados após confirmação, inclusive os salvos.
- Em **Configurações → Histórico**, ajuste os dias e MB dos recentes, depois clique em **Aplicar e limpar recentes**. Padrão: 7 dias e 250 MB.
- Os salvos podem ocupar espaço além desse limite. A lista informa o consumo separado dos recentes e salvos.

## Inicialização e atualizações (1.4.4)

Em **Configurações → Aplicativo**, marque **Iniciar com o Windows** para abrir o TTS no login da sua conta. Para desfazer, desmarque. A opção registra o caminho do executável atual, então uma pasta portátil não deve ser movida sem reconfigurar a opção.

Marque **Verificar atualizações automaticamente ao abrir** para consultar o GitHub em cada abertura normal. Ou use **Verificar atualizações agora**. Quando houver uma versão estável mais recente:

- **Baixar e instalar:** baixa e confere o instalador; encerra o TTS e inicia a instalação. O áudio e a fila de resgates serão interrompidos.
- **Baixar versão portátil:** aparece no lugar de Baixar e instalar quando executado fora da instalação registrada. Escolha onde salvar o ZIP, aguarde a conferência e extraia em uma pasta nova. O TTS atual permanece aberto; feche-o antes de abrir o novo. As configurações e o histórico continuam no mesmo perfil do Windows. Reative Iniciar com o Windows na pasta nova, se necessário.
- **Ignorar:** fecha o aviso; a próxima abertura pode avisar novamente.
- **Não me notificar novamente:** desmarca a verificação automática. Você pode reativá-la ou consultar manualmente quando quiser.

As duas opções começam desmarcadas. Sem internet, a falha da consulta aparece nas configurações e não impede o uso do aplicativo.

## Tema (1.4.7)

Em **Configurações → Aplicativo → Tema**, escolha **Escuro** ou **Claro**. A mudança é imediata e persistida. Use os botões no topo das configurações para alternar as seções; Ctrl+Tab também avança entre elas.

## Sessão Twitch (1.4.8)

Ao abrir normalmente, o TTS tenta restaurar e validar a sessão salva, sem abrir o navegador. Falhas de rede preservam a sessão local para uma nova tentativa. Autorizações expiradas ou revogadas podem exigir clicar em Conectar com Twitch novamente. A leitura dos resgates continua sendo iniciada manualmente.


## Idiomas e inicialização minimizada (1.5.0)

Em **Configurações → Aplicativo**, escolha o idioma da interface ou mantenha **Automático (idioma do Windows)**. A troca vale na próxima abertura e não altera o idioma do áudio. Os oito READMEs estão ligados no topo do README principal.

Marque **Iniciar minimizado** para abrir na barra de tarefas. Marque também **Minimizar para a bandeja do Windows** para abrir direto na bandeja. Dê dois cliques no ícone para abrir e escolha **Sair** no menu para encerrar. A opção é independente de Iniciar com o Windows e não começa a receber resgates automaticamente.
