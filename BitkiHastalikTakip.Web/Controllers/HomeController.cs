using BitkiHastalikTakip.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BitkiHastalikTakip.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        private const string ApiBaseUrl = "https://localhost:7053/api/";

        public HomeController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new DashboardDto();

            try
            {
                var vakalar = await GetFromApiAsync<List<VakaDto>>("DiseaseCases");
                var bitkiler = await GetFromApiAsync<List<BitkiDto>>("Bitkiler");

                vakalar ??= new List<VakaDto>();
                bitkiler ??= new List<BitkiDto>();

                model.ToplamVakaSayisi = vakalar.Count;

                model.YuksekRiskliVakaSayisi = vakalar.Count(x =>
                    x.RiskLevel.Equals("Yüksek", StringComparison.OrdinalIgnoreCase) ||
                    x.RiskLevel.Equals("Kritik", StringComparison.OrdinalIgnoreCase));

                model.KayitliBitkiSayisi = bitkiler.Count;

                model.OrtalamaAiGuvenOrani = vakalar.Any()
                    ? Math.Round(vakalar.Average(x => x.AiConfidence), 1)
                    : 0;

                model.SonVakalar = vakalar
                    .OrderByDescending(x => x.CreatedDate)
                    .Take(5)
                    .ToList();

                var riskGruplari = vakalar
                    .GroupBy(x => string.IsNullOrWhiteSpace(x.RiskLevel) ? "Belirsiz" : x.RiskLevel)
                    .Select(g => new
                    {
                        Risk = g.Key,
                        Sayi = g.Count()
                    })
                    .ToList();

                model.RiskEtiketleri = riskGruplari.Select(x => x.Risk).ToList();
                model.RiskSayilari = riskGruplari.Select(x => x.Sayi).ToList();
            }
            catch
            {
                ViewBag.ErrorMessage = "API baðlantýsý kurulamadý. Lütfen API projesinin çalýþtýðýndan emin olun.";
            }

            return View(model);
        }

        private async Task<T?> GetFromApiAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync(ApiBaseUrl + endpoint);

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}