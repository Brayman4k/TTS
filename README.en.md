# TTS 4K

[Português](README.md) · [English](README.en.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [हिन्दी](README.hi.md)

Windows text-to-speech for messages and livestreams, using your own **Google Cloud or ElevenLabs** account.

**1.5.0** · [Downloads](https://github.com/Brayman4k/TTS/releases/tag/v1.5.0)

## Getting started

Windows 10/11, 64-bit, .NET Framework 4.7.2 or later, and internet access are required. Run the installer or extract the entire portable ZIP.

1. Open **Settings → Voice and API**, choose a provider, then use the configuration button below it.
2. Google Cloud requires a service-account JSON key with Text-to-Speech enabled, permissions and billing configured. ElevenLabs requires the actual API key, not its identifier, with voice/model reading and speech-generation permissions.
3. Refresh voices, choose a voice and, for ElevenLabs, a model. Lists come from your provider's API; account limits still apply.
4. Enter text and choose **Generate and speak**. Generation may consume credits. Replay, volume changes and WAV export do not generate again.

## Languages and startup

The interface defaults to Windows' language. Settings → Application offers Portuguese, English, Spanish, French, German, Simplified Chinese, Japanese and Hindi. Other system languages fall back to English. Changing this setting takes effect on the next launch.

Google filters voices by the selected language. ElevenLabs detects the language from the text automatically and has no language selector. Neither provider setting translates messages or forces a foreign accent. Interface language is a separate setting.

**Start minimized** alone starts on the taskbar. Combined with **Minimize to system tray**, it starts directly in the tray. Double-click the tray icon to restore; choose Exit to quit. Command-line calls keep their normal window behavior. Starting minimized does not automatically start Twitch redemptions.

## Twitch, history and updates

In Settings → Twitch, connect the channel through your browser, choose a reward requiring text, then start redemptions. The saved session is restored on launch; listening starts manually. The in-memory queue holds up to 30 messages. Errors pause it. Lost events are not recovered, and TTS does not refund points. Kick and YouTube have no native integration yet.

History supports multi-selection, replay, saving and deletion. Recent audio defaults to 7 days and 250 MB; saved items are excluded from automatic cleanup. History stores WAV files and spoken text locally. Exported WAV files are also outside cleanup.

Update checks are optional. Downloads require your confirmation and are checked against GitHub's size and SHA-256. Installed copies close before installation. Portable copies download a ZIP: extract into a new folder, close the old version and open the new one. If using Windows startup, enable it again after moving folders. Settings remain in `%LOCALAPPDATA%\TTS4K`, shared by installed and portable copies under the same Windows account. Credentials use Windows DPAPI encryption. Text is sent to the chosen speech provider; the installer is unsigned.

## Development and validation

Open `TTS.sln` in Visual Studio with the .NET Framework 4.7.2 targeting pack, restore NuGet packages and build Release. `installer/build.ps1` packages the release. Translations are embedded under `TTS/Locales`; Portuguese strings are the source keys. Provider names, voice identifiers and credentials are not translated. Native Windows dialogs follow the system language; provider error details may use the provider's language.

Compilation and static translation checks are separate from manual tests. UI layout, startup behavior and real speech generation in this version still require user testing.
