# TTS 4K

[Português](README.md) · [English](README.en.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [हिन्दी](README.hi.md)

Synthèse vocale sous Windows pour vos textes et messages de live, avec votre propre compte **Google Cloud ou ElevenLabs**.

**1.5.0** · [Téléchargements](https://github.com/Brayman4k/TTS/releases/tag/v1.5.0)

## Démarrage

Windows 10/11 64 bits, .NET Framework 4.7.2 ou ultérieur et Internet sont requis. Utilisez l’installateur ou extrayez tout le ZIP portable.

1. Dans **Paramètres → Voix et API**, choisissez le fournisseur puis le bouton de configuration situé en dessous.
2. Google demande une clé JSON de compte de service, l’API Text-to-Speech activée, les droits et la facturation. ElevenLabs demande la clé API complète, pas son identifiant, autorisée à consulter les voix/modèles et à générer la voix.
3. Actualisez les voix, choisissez une voix et un modèle ElevenLabs. Les listes viennent de l’API ; les limites de votre abonnement s’appliquent.
4. Saisissez un texte et cliquez sur **Générer et parler**. La génération peut consommer des crédits. Réécouter, changer le volume et exporter un WAV ne relancent pas la génération.

## Langues et démarrage réduit

L’interface reprend la langue de Windows : portugais, anglais, espagnol, français, allemand, chinois simplifié, japonais ou hindi. Les autres langues utilisent l’anglais. Modifiez ce choix dans Paramètres → Application ; il sera appliqué au prochain démarrage.

Google filtre les voix selon la langue choisie. ElevenLabs détecte automatiquement la langue du texte et ne propose pas de sélecteur de langue. Ce réglage ne traduit pas les messages et ne force pas un accent étranger. La langue de l’interface est indépendante.

**Démarrer réduit** ouvre dans la barre des tâches. Avec **Réduire dans la zone de notification**, l’application démarre directement dans cette zone. Double-cliquez sur l’icône pour ouvrir ; utilisez Quitter pour fermer. Les appels en ligne de commande gardent leur fenêtre normale. Cela ne démarre pas automatiquement la réception Twitch.

## Twitch, historique et mises à jour

Dans Paramètres → Twitch, connectez le compte de la chaîne via le navigateur, choisissez une récompense avec message puis activez la réception. La session enregistrée est restaurée, mais la réception se lance manuellement. La file contient jusqu’à 30 messages ; les erreurs la suspendent. Aucun événement perdu n’est récupéré et aucun point n’est remboursé. Kick et YouTube n’ont pas encore d’intégration native.

L’historique permet sélection multiple, lecture, conservation et suppression. Les récents sont conservés par défaut 7 jours, avec une limite de 250 Mo. Les éléments conservés ne sont jamais supprimés automatiquement. WAV et textes restent sur votre ordinateur ; les WAV exportés sont hors nettoyage.

La recherche de mises à jour est facultative. Le téléchargement demande confirmation et vérifie taille et SHA-256 GitHub. La version installée se ferme avant l’installation. La version portable télécharge un ZIP à extraire dans un nouveau dossier : fermez l’ancienne avant d’ouvrir la nouvelle. Réactivez le démarrage Windows après un déplacement. Les deux versions partagent `%LOCALAPPDATA%\TTS4K` pour le même utilisateur. Les clés sont chiffrées avec DPAPI. Le texte est envoyé au fournisseur choisi. L’installateur n’est pas signé.

## Développement et validation

Ouvrez `TTS.sln` dans Visual Studio avec le targeting pack .NET Framework 4.7.2, restaurez NuGet puis compilez en Release. `installer/build.ps1` crée les paquets. Les traductions se trouvent dans `TTS/Locales`, avec le portugais comme source. Les identifiants API restent inchangés. Les dialogues Windows suivent le système ; les détails d’erreur peuvent rester dans la langue du fournisseur.

Compilation et contrôles statiques ne remplacent pas les tests manuels : présentation, démarrage et génération réelle restent à vérifier par l’utilisateur.
