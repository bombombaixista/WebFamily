using Microsoft.AspNetCore.Mvc;

namespace Kanban.Controllers
{
    public class RedirectController : Controller
    {
        public IActionResult Index()
        {
            // 👉 Redireciona para a tela da API WebFamilyHome
            return Redirect("https://webfamilyhome-production.up.railway.app/api/validate");
        }
    }
}
