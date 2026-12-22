using System.Net;
using System.Text;
using TradingJournal.Services.Ai;

namespace TradingJournal.Tests;

// Gemini istemcisi internete çıkmadan, sahte bir sunucuyla test edilir.
public class GeminiProviderTests
{
    [Fact]
    public void YedekModeller_LiteVeFlashDonusumluSiralanir()
        => Assert.Equal(
            new[] { "gemini-3.5-flash-lite", "gemini-3.8-flash", "gemini-3.1-flash-lite", "gemini-3.7-flash" },
            GeminiProvider.OrderCandidates(
            [
                "gemini-3.7-flash", "gemini-3.8-flash", "gemini-3.1-flash-lite", "gemini-3.5-flash-lite",
                "gemini-3.8-flash-lite-tts", "gemini-flash-latest", "gemini-3.1-pro"   // bunlar elenir
            ]));

    [Fact]
    public async Task FlashModelleriYogunsa_LiteModeldenCevapAlir()
    {
        using var http = new HttpClient(new BusyFlashServer());
        var provider = new GeminiProvider("test-anahtari", "gemini-3.6-flash", http);

        string answer = await provider.GenerateAsync("Kısa cevap ver.", [new ChatMessage(true, "Merhaba")]);

        Assert.Equal("Merhaba!", answer);
    }

    // Flash modelleri 503 (yoğun) döner, Flash-Lite cevap verir.
    private sealed class BusyFlashServer : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string url = request.RequestUri!.AbsoluteUri;
            (HttpStatusCode status, string json) = url.Contains("/models?")
                ? (HttpStatusCode.OK, """
                    {"models":[
                      {"name":"models/gemini-3.8-flash","supportedGenerationMethods":["generateContent"]},
                      {"name":"models/gemini-3.6-flash","supportedGenerationMethods":["generateContent"]},
                      {"name":"models/gemini-3.5-flash-lite","supportedGenerationMethods":["generateContent"]}]}
                    """)
                : url.Contains("lite")
                    ? (HttpStatusCode.OK, """{"candidates":[{"content":{"parts":[{"text":"Merhaba!"}]}}]}""")
                    : (HttpStatusCode.ServiceUnavailable, """{"error":{"message":"The model is overloaded."}}""");

            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }
    }
}
