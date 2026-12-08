# TTS 4K

[Português](README.md) · [English](README.en.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [हिन्दी](README.hi.md)

Texto a voz para Windows y mensajes de directos con tu propia cuenta de **Google Cloud o ElevenLabs**.

**1.5.0** · [Descargas](https://github.com/Brayman4k/TTS/releases/tag/v1.5.0)

## Primeros pasos

Requiere Windows 10/11 de 64 bits, .NET Framework 4.7.2 o superior e internet. Usa el instalador o extrae todo el ZIP portátil.

1. En **Configuración → Voz y API**, elige el proveedor y pulsa el botón de configuración situado debajo.
2. Google necesita un JSON de cuenta de servicio, API Text-to-Speech habilitada, permisos y facturación. ElevenLabs necesita la API key completa, no su identificador, con permisos para consultar voces/modelos y generar audio.
3. Actualiza las voces y elige voz y modelo de ElevenLabs. Las listas vienen de la API; siguen vigentes los límites del plan.
4. Escribe y pulsa **Generar y hablar**. Generar puede consumir créditos; repetir, cambiar volumen y guardar WAV no generan de nuevo.

## Idiomas e inicio

La interfaz detecta el idioma de Windows: portugués, inglés, español, francés, alemán, chino simplificado, japonés e hindi. Otros idiomas usan inglés. Puedes cambiarlo en Configuración → Aplicación; se aplica al volver a abrir.

Google filtra las voces por el idioma seleccionado. ElevenLabs detecta automáticamente el idioma del texto y no tiene selector de idioma. Esta configuración no traduce mensajes ni fuerza un acento extranjero. El idioma de la interfaz es independiente.

**Iniciar minimizado** abre en la barra de tareas. Combinado con **Minimizar a la bandeja del sistema**, inicia directamente en la bandeja. Doble clic para abrir y Salir para cerrar. Las llamadas por línea de comandos conservan su ventana normal. No inicia automáticamente los canjes de Twitch.

## Twitch, historial y actualizaciones

Conecta la cuenta del canal en Configuración → Twitch mediante el navegador, elige una recompensa con texto e inicia los canjes. La sesión se restaura al abrir, pero la recepción comienza manualmente. La cola admite 30 mensajes y se pausa ante errores. No se recuperan eventos perdidos ni se devuelven puntos. Kick y YouTube aún no tienen integración nativa.

El historial permite selección múltiple, reproducción, guardado y eliminación. Los recientes se conservan por defecto 7 días y hasta 250 MB. Los guardados no se eliminan automáticamente. WAV y texto se guardan localmente; los WAV exportados quedan fuera de la limpieza.

La búsqueda de actualizaciones es opcional. La descarga necesita confirmación y verifica tamaño y SHA-256 de GitHub. La versión instalada se cierra para instalar; la portátil descarga un ZIP que debes extraer en una carpeta nueva. Cierra la anterior antes de abrir la nueva. Reactiva Iniciar con Windows si mueves la carpeta. Ambas variantes comparten `%LOCALAPPDATA%\TTS4K` para el mismo usuario. Las credenciales se cifran con DPAPI; el texto se envía al proveedor elegido. El instalador no está firmado.

## Desarrollo y validación

Abre `TTS.sln` en Visual Studio con el targeting pack de .NET Framework 4.7.2, restaura NuGet y compila Release. `installer/build.ps1` crea los paquetes. Las traducciones están en `TTS/Locales`; el portugués es la fuente. Nombres e identificadores de API no se traducen. Los diálogos nativos siguen Windows; los detalles de errores pueden venir en el idioma del proveedor.

Compilación y comprobación estática no sustituyen las pruebas manuales: quedan por verificar la interfaz, el inicio y la generación real de audio.
