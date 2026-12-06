# Configurar sua conta Google Cloud no TTS do Braya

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

1. Baixe o instalador em [Releases](https://github.com/Brayman4k/TTS/releases/latest), execute-o e abra TTS do Braya no menu Iniciar. Como alternativa, extraia todo o pacote portátil, mantendo o executável e suas dependências juntos.
2. Abra `TTS.exe` sem argumentos.
3. Clique em **Configurar Google Cloud...**.
4. Selecione o JSON baixado do Google Cloud.
5. Aguarde a confirmação de que a chave foi salva. Isso confirma a leitura do arquivo; a conexão com o Google será testada ao gerar áudio.
6. Escreva uma frase curta, como `Olá! Meu TTS está configurado.`, escolha o idioma e clique em **Falar**.
7. A mensagem **Conexão confirmada** indica que a API gerou o áudio. Confira também se ouviu a frase no dispositivo correto.

O programa guarda uma cópia criptografada no seu perfil do Windows. Você não precisa selecionar a chave novamente a cada abertura. Em outro computador ou outro usuário do Windows, importe a chave novamente. O aplicativo não altera a variável `GOOGLE_APPLICATION_CREDENTIALS` e não usa configurações antigas dessa variável.

## 4. Usar nas mensagens da live

Configure o bot da sua preferência para executar `TTS.exe` com a mensagem e o nome do espectador:

```text
TTS.exe "Mensagem de teste" "Espectador" "Portugues-BR"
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
