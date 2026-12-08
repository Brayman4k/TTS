# Validação 1.4.4

- Compilação Release concluída.
- Inicialização implementada em HKCU Run, com caminho entre aspas; a desinstalação remove apenas a entrada correspondente à instalação.
- Verificação assíncrona da release estável, comparação numérica de versões, timeout e cancelamento ao encerrar.
- Download sob escolha explícita, limitado ao instalador da release do repositório, com tamanho e SHA-256 obrigatórios. Instalação aguardando o encerramento do processo; limpeza do arquivo temporário após o instalador terminar.
- Ignorar fecha o aviso da sessão. Não notificar desativa a opção persistida. Consulta manual permanece disponível.
- Nenhum teste de interface, alteração real da inicialização do Windows, download ou execução do instalador foi realizado, conforme solicitado. Esses fluxos aguardam teste do usuário.
- Versão preparada localmente, ainda não publicada.

## Modo portátil

Detecção pelo caminho da instalação registrado no Windows. Fora dele, seleciona somente o asset Portable.zip da release, com tamanho e SHA-256; sem fallback para EXE. Salva o ZIP verificado no local escolhido usando arquivo intermediário e substituição atômica. Não extrai nem encerra o TTS. Compilação verificada; download, gravação e interface não executados, conforme solicitado.
