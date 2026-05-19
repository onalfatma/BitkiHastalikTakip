using Microsoft.AspNetCore.Mvc;

namespace BitkiHastalikTakip.Web.Controllers
{
    // Kullanıcı giriş ve çıkış işlemlerini yönetir.
    public class AccountController : Controller
    {
        // Login sayfasını açar.
        [HttpGet]
        public IActionResult Login()
        {
            // Kullanıcı zaten giriş yaptıysa ana panele yönlendirilir.
            if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // Login formundan gelen kullanıcı bilgilerini kontrol eder.
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Demo admin girişi. Projede Session mantığını göstermek için kullanılır.
            if (username == "admin" && password == "1234")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("Username", username);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        // Kullanıcı oturumunu kapatır.
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}