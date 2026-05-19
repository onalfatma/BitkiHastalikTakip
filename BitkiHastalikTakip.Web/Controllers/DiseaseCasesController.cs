using BitkiHastalikTakip.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace BitkiHastalikTakip.Web.Controllers
{
    public class DiseaseCasesController : Controller
    {
        private readonly HttpClient _httpClient;

        private const string ApiBaseUrl = "https://localhost:7053/api/";

        public DiseaseCasesController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Tüm hastalık vakalarını listeler.
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            var vakalar = new List<VakaDto>();

            try
            {
                var result = await GetFromApiAsync<List<VakaDto>>("DiseaseCases");
                vakalar = result ?? new List<VakaDto>();
            }
            catch
            {
                ViewBag.ErrorMessage = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
            }

            return View(vakalar.OrderByDescending(x => x.CreatedDate).ToList());
        }

        // Yeni vaka ekleme sayfasını açar.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Formdaki bitki dropdown'ı için API'den bitki listesi çekilir.
                var bitkiler = await GetFromApiAsync<List<BitkiDto>>("Bitkiler");
                ViewBag.Bitkiler = bitkiler ?? new List<BitkiDto>();
            }
            catch
            {
                ViewBag.Bitkiler = new List<BitkiDto>();
                ViewBag.ErrorMessage = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
            }

            return View(new VakaFormDto());
        }

        // Formdan gelen yeni vaka bilgisini API'ye gönderir.
        [HttpPost]
        public async Task<IActionResult> Create(VakaFormDto model)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            // Basit form doğrulaması.
            if (model.BitkiId <= 0 || model.HastalikId <= 0 ||
                string.IsNullOrWhiteSpace(model.SymptomDescription) ||
                string.IsNullOrWhiteSpace(model.RiskLevel) ||
                string.IsNullOrWhiteSpace(model.Location) ||
                string.IsNullOrWhiteSpace(model.RecommendedAction))
            {
                ViewBag.ErrorMessage = "Lütfen tüm zorunlu alanları doldurun.";
                ViewBag.Bitkiler = await GetSafeBitkilerAsync();
                return View(model);
            }

            try
            {
                var json = JsonSerializer.Serialize(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Web projesi veritabanına değil, API'ye POST isteği gönderir.
                var response = await _httpClient.PostAsync(ApiBaseUrl + "DiseaseCases", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Yeni hastalık vakası başarıyla kaydedildi.";
                    return RedirectToAction("Index");
                }

                ViewBag.ErrorMessage = "Vaka kaydedilemedi. Seçilen bitki-hastalık ilişkisini kontrol edin.";
            }
            catch
            {
                ViewBag.ErrorMessage = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
            }

            ViewBag.Bitkiler = await GetSafeBitkilerAsync();
            return View(model);
        }

        // Seçilen hastalık vakasının detayını gösterir.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Web projesi veritabanına dokunmaz, ilgili vaka detayını API'den çeker.
                var vaka = await GetFromApiAsync<VakaDto>($"DiseaseCases/{id}");

                if (vaka == null)
                {
                    TempData["ErrorMessage"] = "Detayı görüntülenecek vaka bulunamadı.";
                    return RedirectToAction("Index");
                }

                return View(vaka);
            }
            catch
            {
                TempData["ErrorMessage"] = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
                return RedirectToAction("Index");
            }
        }

        // Seçilen hastalık vakasını düzenleme sayfasına getirir.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Güncellenecek vaka API'den çekilir.
                var vaka = await GetFromApiAsync<VakaDto>($"DiseaseCases/{id}");

                if (vaka == null)
                {
                    TempData["ErrorMessage"] = "Düzenlenecek vaka bulunamadı.";
                    return RedirectToAction("Index");
                }

                // Form dropdownları için bitkiler ve mevcut bitkiye ait hastalıklar API'den çekilir.
                ViewBag.Bitkiler = await GetSafeBitkilerAsync();

                var hastaliklar = await GetFromApiAsync<List<HastalikDto>>($"Hastaliklar/bitkiye-gore/{vaka.BitkiId}");
                ViewBag.Hastaliklar = hastaliklar ?? new List<HastalikDto>();
                ViewBag.VakaId = id;

                var formModel = new VakaFormDto
                {
                    BitkiId = vaka.BitkiId,
                    HastalikId = vaka.HastalikId,
                    SymptomDescription = vaka.SymptomDescription,
                    RiskLevel = vaka.RiskLevel,
                    Location = vaka.Location,
                    RecommendedAction = vaka.RecommendedAction,
                    AiConfidence = vaka.AiConfidence
                };

                return View(formModel);
            }
            catch
            {
                TempData["ErrorMessage"] = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
                return RedirectToAction("Index");
            }
        }

        // Düzenleme formundan gelen bilgileri API'ye gönderir.
        [HttpPost]
        public async Task<IActionResult> Edit(int id, VakaFormDto model)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            // Basit form doğrulaması.
            if (model.BitkiId <= 0 || model.HastalikId <= 0 ||
                string.IsNullOrWhiteSpace(model.SymptomDescription) ||
                string.IsNullOrWhiteSpace(model.RiskLevel) ||
                string.IsNullOrWhiteSpace(model.Location) ||
                string.IsNullOrWhiteSpace(model.RecommendedAction))
            {
                ViewBag.ErrorMessage = "Lütfen tüm zorunlu alanları doldurun.";
                ViewBag.Bitkiler = await GetSafeBitkilerAsync();
                ViewBag.Hastaliklar = await GetFromApiAsync<List<HastalikDto>>($"Hastaliklar/bitkiye-gore/{model.BitkiId}") ?? new List<HastalikDto>();
                ViewBag.VakaId = id;
                return View(model);
            }

            try
            {
                var json = JsonSerializer.Serialize(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Web projesi veritabanına değil, API'ye PUT isteği gönderir.
                var response = await _httpClient.PutAsync(ApiBaseUrl + $"DiseaseCases/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Hastalık vakası başarıyla güncellendi.";
                    return RedirectToAction("Index");
                }

                ViewBag.ErrorMessage = "Vaka güncellenemedi. Seçilen bitki-hastalık ilişkisini kontrol edin.";
            }
            catch
            {
                ViewBag.ErrorMessage = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
            }

            ViewBag.Bitkiler = await GetSafeBitkilerAsync();
            ViewBag.Hastaliklar = await GetFromApiAsync<List<HastalikDto>>($"Hastaliklar/bitkiye-gore/{model.BitkiId}") ?? new List<HastalikDto>();
            ViewBag.VakaId = id;
            return View(model);
        }

        // Seçilen hastalık vakasını API üzerinden siler.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Web projesi veritabanına dokunmaz, silme işlemini API'ye DELETE isteği atarak yapar.
                var response = await _httpClient.DeleteAsync(ApiBaseUrl + $"DiseaseCases/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Hastalık vakası başarıyla silindi.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Silinecek vaka bulunamadı veya silme işlemi başarısız oldu.";
                }
            }
            catch
            {
                TempData["ErrorMessage"] = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
            }

            return RedirectToAction("Index");
        }

        // Bitki ve hastalık ilişkilerini arayüzde gösterir.
        [HttpGet]
        public async Task<IActionResult> Relations()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // İlişki haritası için bitkiler ve hastalıklar API'den çekilir.
                var bitkiler = await GetFromApiAsync<List<BitkiDto>>("Bitkiler");
                var hastaliklar = await GetFromApiAsync<List<HastalikDto>>("Hastaliklar");

                ViewBag.Bitkiler = bitkiler ?? new List<BitkiDto>();
                ViewBag.Hastaliklar = hastaliklar ?? new List<HastalikDto>();
            }
            catch
            {
                ViewBag.Bitkiler = new List<BitkiDto>();
                ViewBag.Hastaliklar = new List<HastalikDto>();
                ViewBag.ErrorMessage = "API bağlantısı kurulamadı. Lütfen API projesinin çalıştığından emin olun.";
            }

            return View();
        }

        // AJAX ile seçilen bitkiye göre hastalıkları getirir.
        // Web formunda bitki değiştiğinde bu action çağrılır.
        [HttpGet]
        public async Task<IActionResult> GetHastaliklarByBitki(int bitkiId)
        {
            try
            {
                var hastaliklar = await GetFromApiAsync<List<HastalikDto>>($"Hastaliklar/bitkiye-gore/{bitkiId}");
                return Json(hastaliklar ?? new List<HastalikDto>());
            }
            catch
            {
                return Json(new List<HastalikDto>());
            }
        }

        // API'den veri çekmek için ortak yardımcı metot.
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

        // Bitki listesini güvenli şekilde getiren yardımcı metot.
        private async Task<List<BitkiDto>> GetSafeBitkilerAsync()
        {
            try
            {
                var bitkiler = await GetFromApiAsync<List<BitkiDto>>("Bitkiler");
                return bitkiler ?? new List<BitkiDto>();
            }
            catch
            {
                return new List<BitkiDto>();
            }
        }
    }
}