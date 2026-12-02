using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;

namespace AgriSmartAI.Controllers
{
    public class LanguageController : Controller
    {
        private static readonly string[] SupportedLanguages =
        {
            "en-IN", "te-IN", "hi-IN", "ta-IN",
            "kn-IN", "ml-IN", "mr-IN", "bn-IN",
            "gu-IN", "pa-IN", "or-IN", "as-IN", "ur-IN"
        };

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(
            string culture, string returnUrl)
        {
            if (!SupportedLanguages.Contains(culture))
            {
                culture = "en-IN";
            }

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(
                    new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true
                });

            if (!Url.IsLocalUrl(returnUrl))
            {
                returnUrl = "/";
            }

            return LocalRedirect(returnUrl);
        }
    }
}