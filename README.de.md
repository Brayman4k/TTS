# TTS 4K

[Português](README.md) · [English](README.en.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [हिन्दी](README.hi.md)

Sprachausgabe für Windows, Texte und Livestream-Nachrichten mit Ihrem eigenen **Google-Cloud- oder ElevenLabs-Konto**.

**1.5.0** · [Downloads](https://github.com/Brayman4k/TTS/releases/tag/v1.5.0)

## Einstieg

Erforderlich sind Windows 10/11 mit 64 Bit, .NET Framework 4.7.2 oder neuer und Internet. Installer verwenden oder das gesamte portable ZIP entpacken.

1. Unter **Einstellungen → Stimme und API** den Anbieter auswählen und anschließend den Konfigurationsknopf darunter verwenden.
2. Google benötigt einen JSON-Dienstkontoschlüssel, aktivierte Text-to-Speech-API, Berechtigungen und Abrechnung. ElevenLabs benötigt den vollständigen API-Schlüssel, nicht dessen Kennung, mit Rechten für Stimmen, Modelle und Spracherzeugung.
3. Stimmen aktualisieren, Stimme und bei ElevenLabs ein Modell auswählen. Die Listen stammen aus der API; Kontolimits gelten weiterhin.
4. Text eingeben und **Erzeugen und sprechen** wählen. Erzeugung kann Guthaben verbrauchen. Wiedergeben, Lautstärkeänderungen und WAV-Export erzeugen nichts erneut.

## Sprachen und Startverhalten

Die Oberfläche folgt standardmäßig Windows: Portugiesisch, Englisch, Spanisch, Französisch, Deutsch, vereinfachtes Chinesisch, Japanisch und Hindi. Andere Systemsprachen verwenden Englisch. Einstellungen → Anwendung erlaubt eine Änderung, wirksam beim nächsten Start.

Google filtert Stimmen nach der ausgewählten Sprache. ElevenLabs erkennt die Sprache automatisch anhand des Textes und hat keine Sprachauswahl. Diese Einstellung übersetzt keine Nachrichten und erzwingt keinen fremden Akzent. Die Oberflächensprache ist unabhängig.

**Minimiert starten** startet in der Taskleiste. Zusammen mit **In den Infobereich minimieren** startet TTS direkt im Infobereich. Doppelklick öffnet das Fenster; Beenden schließt die Anwendung. Befehlszeilenaufrufe behalten ihr normales Fenster. Twitch-Einlösungen starten dadurch nicht automatisch.

## Twitch, Verlauf und Updates

Unter Einstellungen → Twitch das Kanalkonto im Browser verbinden, eine Belohnung mit Texteingabe wählen und Einlösungen starten. Die gespeicherte Sitzung wird wiederhergestellt; der Empfang startet manuell. Die Warteschlange fasst 30 Nachrichten und pausiert bei Fehlern. Verlorene Ereignisse werden nicht nachgeladen, Punkte nicht erstattet. Kick und YouTube haben noch keine native Integration.

Der Verlauf bietet Mehrfachauswahl, Wiedergabe, Speichern und Löschen. Letzte Audios bleiben standardmäßig 7 Tage bis maximal 250 MB. Gespeicherte Einträge werden nicht automatisch gelöscht. WAV-Dateien und Texte liegen lokal; WAV-Exporte sind von der Bereinigung ausgenommen.

Updateprüfungen sind optional. Downloads benötigen Bestätigung; Größe und SHA-256 werden mit GitHub abgeglichen. Installierte Kopien schließen vor der Installation. Portable Kopien laden ein ZIP: in einen neuen Ordner entpacken, alte Version schließen, neue öffnen. Nach Ordnerwechsel den Windows-Autostart erneut aktivieren. Beide Varianten teilen `%LOCALAPPDATA%\TTS4K` unter demselben Windows-Konto. Zugangsdaten werden mit DPAPI verschlüsselt. Texte gehen an den gewählten Anbieter. Der Installer ist nicht signiert.

## Entwicklung und Prüfung

`TTS.sln` in Visual Studio mit dem .NET-Framework-4.7.2-Targeting-Pack öffnen, NuGet wiederherstellen und Release erstellen. `installer/build.ps1` erstellt die Pakete. Übersetzungen liegen in `TTS/Locales`; Portugiesisch dient als Quelle. API-Kennungen werden nicht übersetzt. Windows-Dialoge folgen dem System; API-Fehlerdetails können in der Anbietersprache erscheinen.

Kompilierung und statische Prüfungen ersetzen keine manuellen Tests. Oberfläche, Startverhalten und echte Spracherzeugung müssen noch vom Nutzer getestet werden.
