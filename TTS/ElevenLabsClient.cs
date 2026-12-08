using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace TTS
{
    internal sealed class SpeechApiException : Exception
    {
        internal SpeechApiException(string message) : base(message) { }
    }

    internal sealed class ElevenLabsClient : IDisposable
    {
        private readonly HttpClient http;
        internal ElevenLabsClient() : this(new HttpClientHandler { AllowAutoRedirect = false }) { }
        internal ElevenLabsClient(HttpMessageHandler handler)
        {
            http = new HttpClient(handler) { BaseAddress = new Uri("https://api.elevenlabs.io/"), Timeout = TimeSpan.FromSeconds(60) };
            http.MaxResponseContentBufferSize = 32 * 1024 * 1024;
        }
        private async Task<byte[]> SendAsync(string path, string key, JObject body, CancellationToken token)
        {
            using (var request = new HttpRequestMessage(body == null ? HttpMethod.Get : HttpMethod.Post, path))
            {
                request.Headers.Add("xi-api-key", key);
                if (body != null) request.Content = new StringContent(body.ToString(), Encoding.UTF8, "application/json");
                using (var response = await http.SendAsync(request, token).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string error = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        throw new SpeechApiException(DescribeError((int)response.StatusCode, path, error, key, (string)body?["text"]));
                    }
                    return await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                }
            }
        }
        internal static string DescribeError(int code, string path, string raw, string key, string submittedText = null)
        {
            string stage = path.StartsWith("v2/voices", StringComparison.Ordinal) ? L.T("carregar vozes")
                : path.StartsWith("v1/models", StringComparison.Ordinal) ? L.T("carregar modelos") : L.T("gerar áudio");
            string status = null, detail = null;
            try {
                if (raw != null && raw.Length <= 16384) {
                    var root = JObject.Parse(raw);
                    var obj = root["detail"] as JObject;
                    if (obj != null) { status = (string)obj["status"] ?? (string)obj["code"]; detail = (string)obj["message"]; }
                    var validation = root["detail"] as JArray;
                    if (validation != null && validation.Count > 0) {
                        status = "validation_error";
                        var first = validation[0] as JObject;
                        if (first != null) {
                            // Include only the field and message, never the rejected input value.
                            var loc = first["loc"] as JArray;
                            detail = (loc == null ? "" : string.Join(" / ", loc.ToObject<string[]>()) + ": ") + (string)first["msg"];
                        }
                    }
                }
            } catch (Exception) { status = null; detail = null; }
            string advice;
            switch (status) {
                case "invalid_api_key": case "missing_api_key": advice = L.T("A chave foi recusada. Confira se copiou a API key completa."); break;
                case "missing_permissions": case "insufficient_permissions": advice = L.T("A chave não permite esta consulta. Confira as permissões de Voices e Models no painel ElevenLabs."); break;
                case "quota_exceeded": case "insufficient_credits": advice = L.T("A conta não tem créditos suficientes para esta operação."); break;
                case "voice_not_found": case "invalid_voice_id": advice = L.T("A voz não foi encontrada ou não está disponível para esta chave."); break;
                case "model_not_found": case "unsupported_model": advice = L.T("O modelo não está disponível para esta operação."); break;
                case "invalid_output_format": advice = L.T("A ElevenLabs recusou o formato de áudio solicitado."); break;
                case "max_character_limit_exceeded": case "text_too_long": advice = L.T("O texto ultrapassa o limite do modelo selecionado."); break;
                default:
                    advice = code == 401 || code == 403 ? L.T("Confira a chave e as permissões da conta.")
                        : code == 429 ? L.T("Limite de requisições atingido; tente novamente mais tarde.")
                        : code == 402 ? L.T("Confira os créditos e o plano da conta.")
                        : code == 400 || code == 422 ? L.T("A API recusou um parâmetro desta consulta.")
                        : L.T("Não foi possível concluir a consulta à ElevenLabs.");
                    break;
            }
            string reason = SanitizeDetail(detail, key, submittedText);
            string safeStatus = status != null && Regex.IsMatch(status, "^[a-z][a-z0-9_]{0,79}$") && (string.IsNullOrEmpty(key) || !status.Contains(key)) ? " · " + status : "";
            return L.T("ElevenLabs: falha ao ") + stage + " (HTTP " + code + safeStatus + "). " + advice + (string.IsNullOrWhiteSpace(reason) ? "" : L.T("\nDetalhe: ") + reason);
        }
        private static string SanitizeDetail(string text, string key, string submittedText)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            // Remove the known credential before truncation, plus token-shaped values.
            if (!string.IsNullOrEmpty(key)) { text = text.Replace(key, L.T("[chave ocultada]")).Replace(Uri.EscapeDataString(key), L.T("[chave ocultada]")); }
            if (!string.IsNullOrEmpty(submittedText)) text = text.Replace(submittedText, L.T("[texto omitido]"));
            text = Regex.Replace(text, @"[A-Za-z0-9_\-]{24,}", L.T("[identificador omitido]"));
            text = Regex.Replace(text, @"[\x00-\x1f\x7f]+", " ");
            return text.Length <= 400 ? text : text.Substring(0, 400) + "…";
        }
        internal async Task<List<SpeechChoice>> VoicesAsync(string key, CancellationToken token)
        {
            var result = new List<SpeechChoice>();
            var seen = new HashSet<string>();
            var pages = new HashSet<string>();
            string next = null;
            do {
                string path = "v2/voices?page_size=100" + (next == null ? "" : "&next_page_token=" + Uri.EscapeDataString(next));
                var data = JObject.Parse(Encoding.UTF8.GetString(await SendAsync(path, key, null, token).ConfigureAwait(false)));
                foreach (var voice in (JArray)data["voices"])
                {
                    string id = (string)voice["voice_id"];
                    if (!String.IsNullOrWhiteSpace(id) && seen.Add(id))
                        result.Add(new SpeechChoice { Id = id, Name = ((string)voice["name"] ?? L.T("Voz sem nome")) });
                }
                if ((bool?)data["has_more"] != true) break;
                next = (string)data["next_page_token"];
                if (String.IsNullOrEmpty(next) || !pages.Add(next)) throw new SpeechApiException(L.T("Não foi possível carregar todas as vozes. Tente atualizar a lista."));
            } while (true);
            return result;
        }
        internal async Task<List<SpeechChoice>> ModelsAsync(string key, CancellationToken token)
        {
            var data = JArray.Parse(Encoding.UTF8.GetString(await SendAsync("v1/models", key, null, token).ConfigureAwait(false)));
            var result = new List<SpeechChoice>();
            foreach (var model in data)
                if ((bool?)model["can_do_text_to_speech"] == true && !String.IsNullOrWhiteSpace((string)model["model_id"]))
                    result.Add(new SpeechChoice { Id = (string)model["model_id"], Name = (string)model["name"] ?? (string)model["model_id"] });
            return result;
        }
        internal async Task<byte[]> SpeakAsync(string key, string voice, string model, string text, int volume, CancellationToken token)
        {
            var body = new JObject { ["text"] = text, ["model_id"] = model };
            var pcm = await SendAsync("v1/text-to-speech/" + Uri.EscapeDataString(voice) + "?output_format=pcm_24000", key, body, token).ConfigureAwait(false);
            return PcmToWave(pcm, volume);
        }
        internal static byte[] PcmToWave(byte[] pcm, int volume)
        {
            if (pcm.Length == 0 || pcm.Length % 2 != 0) throw new InvalidDataException(L.T("Áudio PCM inválido."));
            double gain = Math.Pow(10, Math.Max(-20, Math.Min(0, volume)) / 20.0);
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + pcm.Length);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16);
                writer.Write((short)1); writer.Write((short)1); writer.Write(24000); writer.Write(48000);
                writer.Write((short)2); writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(pcm.Length);
                for (int i = 0; i < pcm.Length; i += 2) writer.Write((short)Math.Round(BitConverter.ToInt16(pcm, i) * gain));
                return stream.ToArray();
            }
        }
        public void Dispose() { http.Dispose(); }
    }
}
