using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
namespace TTS
{
    internal static class CredentialStore { internal static string DirectoryPath = Path.Combine(Path.GetTempPath(), "tts4k-tests-" + Guid.NewGuid().ToString("N")); }
    sealed class FakeHandler : HttpMessageHandler
    {
        internal Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Respond;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) { return Respond(request, token); }
    }
    static class ApiTests
    {
        static int checks;
        static void Assert(bool value, string label) { if (!value) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
        static HttpResponseMessage Json(string text, HttpStatusCode status = HttpStatusCode.OK) { return new HttpResponseMessage(status) { Content = new StringContent(text) }; }
        static void Main() { Run().GetAwaiter().GetResult(); }
        static async Task Run()
        {
            int page = 0;
            using (var client = new ElevenLabsClient(new FakeHandler { Respond = (request, token) => {
                Assert(request.RequestUri.Host == "api.elevenlabs.io", "fixed API host");
                Assert(String.Join("", request.Headers.GetValues("xi-api-key")) == "test-key", "API key header");
                page++;
                Assert(request.RequestUri.AbsolutePath == "/v2/voices", "voices endpoint");
                if (page == 2) Assert(request.RequestUri.Query.Contains("next_page_token=a%2Bb"), "escaped page token");
                return Task.FromResult(Json(page == 1 ? "{\"voices\":[{\"voice_id\":\"id1\",\"name\":\"Ana\"}],\"has_more\":true,\"next_page_token\":\"a+b\"}" : "{\"voices\":[{\"voice_id\":\"id1\",\"name\":\"Ana\"},{\"voice_id\":\"id2\",\"name\":\"Beto\"}],\"has_more\":false}"));
            } })) {
                var voices = await client.VoicesAsync("test-key", CancellationToken.None);
                Assert(page == 2 && voices.Count == 2 && voices[1].Id == "id2", "pagination and duplicate removal");
            }
            using (var client = new ElevenLabsClient(new FakeHandler { Respond = (r,t) => Task.FromResult(Json("[{\"model_id\":\"tts\",\"name\":\"Voice model\",\"can_do_text_to_speech\":true},{\"model_id\":\"music\",\"can_do_text_to_speech\":false}]")) })) {
                var models = await client.ModelsAsync("test-key", CancellationToken.None);
                Assert(models.Count == 1 && models[0].Id == "tts", "only TTS models listed");
            }
            using (var client = new ElevenLabsClient(new FakeHandler { Respond = async (r,t) => {
                Assert(r.RequestUri.AbsolutePath.EndsWith("/selected-voice"), "selected voice sent");
                Assert(r.RequestUri.Query == "?output_format=pcm_24000", "PCM format requested");
                var body = JObject.Parse(await r.Content.ReadAsStringAsync());
                Assert((string)body["model_id"] == "selected-model" && (string)body["text"] == "Olá!", "selected model and Unicode text sent");
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(new byte[] { 0x10,0x27,0xf0,0xd8 }) };
            } })) {
                byte[] wav = await client.SpeakAsync("test-key", "selected-voice", "selected-model", "Olá!", -20, CancellationToken.None);
                Assert(Encoding.ASCII.GetString(wav,0,4) == "RIFF" && wav.Length == 48 && BitConverter.ToInt32(wav,24) == 24000, "valid WAV header and rate");
                Assert(BitConverter.ToInt16(wav,44) == 1000 && BitConverter.ToInt16(wav,46) == -1000, "volume gain applied to signed PCM");
            }
            foreach (int code in new[] { 401, 403, 404, 429, 500 }) {
                using (var client = new ElevenLabsClient(new FakeHandler { Respond = (r,t) => Task.FromResult(Json("secret-api-key", (HttpStatusCode)code)) })) {
                    try { await client.VoicesAsync("test-key", CancellationToken.None); throw new Exception("expected error"); }
                    catch (SpeechApiException ex) { Assert(!ex.Message.Contains("secret-api-key"), "safe HTTP error " + code); }
                }
            }
            using (var cts = new CancellationTokenSource())
            using (var client = new ElevenLabsClient(new FakeHandler { Respond = async (r,t) => { await Task.Delay(10000,t); return Json("{}"); } })) {
                cts.CancelAfter(20);
                try { await client.ModelsAsync("test-key", cts.Token); throw new Exception("expected cancellation"); }
                catch (OperationCanceledException) { Assert(true, "pending request cancellation"); }
            }
            using (var client = new ElevenLabsClient(new FakeHandler { Respond = (r,t) => Task.FromResult(Json("{\"voices\":[],\"has_more\":true,\"next_page_token\":\"same\"}")) })) {
                try { await client.VoicesAsync("test-key", CancellationToken.None); throw new Exception("expected pagination error"); }
                catch (SpeechApiException) { Assert(true, "repeated token rejected instead of infinite loop"); }
            }
            try { ElevenLabsClient.PcmToWave(new byte[] { 1 }, 0); throw new Exception("expected PCM error"); }
            catch (InvalidDataException) { Assert(true, "truncated PCM rejected"); }
            ElevenCredentialStore.Save("test-secret-12345");
            Assert(ElevenCredentialStore.Load() == "test-secret-12345", "DPAPI credential round trip");
            Assert(!Encoding.UTF8.GetString(File.ReadAllBytes(ElevenCredentialStore.FilePath)).Contains("test-secret"), "key encrypted on disk");
            try { ElevenCredentialStore.Save("bad\r\nkey"); throw new Exception("expected validation error"); }
            catch (ArgumentException) { Assert(ElevenCredentialStore.Load() == "test-secret-12345", "invalid replacement preserves key"); }
            var options = new SpeechOptions { Provider = "ElevenLabs", ElevenModel = "model" };
            options.Voices["Google Cloud/pt-BR"] = "google-voice";
            options.Voices["ElevenLabs"] = "eleven-voice"; options.Save();
            var read = SpeechOptions.Load();
            Assert(read.Provider == "ElevenLabs" && read.Voices["Google Cloud/pt-BR"] == "google-voice" && read.Voices["ElevenLabs"] == "eleven-voice", "separate provider selections persist");
            await StudioTests.Run();
            ElevenCredentialStore.Remove(); Assert(!ElevenCredentialStore.Exists, "credential removal");
            foreach (var file in Directory.GetFiles(CredentialStore.DirectoryPath)) File.Delete(file);
            Directory.Delete(CredentialStore.DirectoryPath);
            Console.WriteLine("All " + checks + " checks passed. No real API calls.");
        }
    }
}
