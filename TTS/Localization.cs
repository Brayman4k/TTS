using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace TTS
{
    internal static class L
    {
        internal static readonly Dictionary<string, string> SupportedLanguages = new Dictionary<string, string> {
            { "pt-BR", "Português (Brasil)" }, { "en", "English" }, { "es", "Español" },
            { "fr", "Français" }, { "de", "Deutsch" }, { "zh-CN", "中文（简体）" }, { "ja", "日本語" }, { "hi", "हिन्दी" }
        };
        private static Dictionary<string, string> strings = new Dictionary<string, string>();
        private static Dictionary<string, string> originals = new Dictionary<string, string>();
        internal static CultureInfo Culture { get; private set; } = CultureInfo.GetCultureInfo("pt-BR");
        internal static string Resolve(string preference, string systemLanguage)
        {
            string requested = string.IsNullOrEmpty(preference) || preference == "auto" ? systemLanguage : preference;
            if (string.IsNullOrEmpty(requested)) return "en";
            if (SupportedLanguages.ContainsKey(requested)) return requested;
            string code = requested.Split('-')[0].ToLowerInvariant();
            return code == "pt" ? "pt-BR" : code == "zh" ? "zh-CN" : SupportedLanguages.ContainsKey(code) ? code : "en";
        }
        internal static void Initialize(string preference)
        {
            string language = Resolve(preference, CultureInfo.CurrentUICulture.Name);
            Culture = CultureInfo.GetCultureInfo(language);
            strings = new Dictionary<string, string>(); originals = new Dictionary<string, string>();
            if (language == "pt-BR") return;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("TTS.Locales." + language + ".locale")) {
                if (stream == null) return;
                using (var reader = new StreamReader(stream)) strings = JsonConvert.DeserializeObject<Dictionary<string, string>>(reader.ReadToEnd());
            }
            foreach (var pair in strings) if (!originals.ContainsKey(pair.Value)) originals.Add(pair.Value, pair.Key);
        }
        internal static string T(string text) { string result; return strings.TryGetValue(text, out result) ? result : text; }
        // Icons are semantic; their original action remains stable across translations.
        internal static string Original(string text) { string result; return originals.TryGetValue(text, out result) ? result : text; }
    }
}
