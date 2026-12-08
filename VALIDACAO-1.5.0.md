# Validação 1.5.0 — preparação local, 08/12/2026

Implementado:

- Iniciar minimizado independentemente de Iniciar com o Windows. Com Minimizar para a bandeja, a primeira janela usa estado minimizado sem botão na barra e é ocultada no evento Shown. A inicialização assíncrona continua. CLI mantém janela normal.
- Consulta automática de atualização continua, mas não mostra diálogo se a janela estiver oculta/minimizada; o aviso fica acessível na tela principal.
- Interface em pt-BR (fonte), en, es, fr, de, zh-CN, ja e hi. Detecção por CurrentUICulture, escolha manual persistida, inglês para idiomas não suportados. Aplicação na próxima abertura. Datas/números do histórico seguem o idioma escolhido sem mudar a cultura usada pelos protocolos.
- 268 chaves nos sete catálogos de tradução, incorporados como recursos no executável. Ícones preservados independentemente do texto traduzido. Nomes e IDs das APIs permanecem intactos.
- Idiomas de fala Google: pt-BR, pt-PT, en-US, es-ES, fr-FR, de-DE, cmn-CN, ja-JP, hi-IN. Perfis/argumentos antigos continuam reconhecidos.
- ElevenLabs: seletor removido, sem envio de `language_code`. A antiga preferência é ignorada ao carregar; as demais configurações são preservadas.
- O prefixo do nome no Google acompanha seu idioma; na ElevenLabs usa apenas nome e dois-pontos para não induzir a detecção ao português.
- Oito READMEs com navegação entre idiomas; empacotador inclui README*.md.

Verificações feitas sem abrir o aplicativo:

- MSBuild Release, .NET Framework 4.7.2: compilação concluída.
- `python tests/check_locales.py`: 268 chaves em todos os catálogos; nenhuma chave usada ausente, duplicada ou vazia; filtros de arquivo e links dos oito READMEs preservados; declaração de recursos e inclusão dos READMEs conferidas.
- Revisão estática de persistência, migração dos nomes antigos dos idiomas, corpo da requisição ElevenLabs e condições de visibilidade inicial.

Pendente para o usuário:

- Testar as quatro combinações de Iniciar minimizado / Minimizar para bandeja, restaurar pelo ícone e verificar fechamento.
- Testar os oito idiomas, fonte CJK/Hindi, abas, botões e escalas de DPI; confirmar persistência após reabrir e comportamento do modo Automático.
- Google: escolher idioma e voz; ElevenLabs: confirmar detecção automática e ausência do seletor. Confirmar fala real e restauração da seleção de voz/modelo.
- Confirmar Twitch, reprodução/histórico, atualização e ausência de regressões nas configurações existentes.

Não foram executados aplicativo, instalador, testes de janelas, reprodução nem requisições de síntese. Publicação autorizada pelo usuário após a revisão 2.


Revisão 2: remoção do seletor ElevenLabs, conferência estática (268 chaves) e recompilação concluídas, sem executar a interface.
