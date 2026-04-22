using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsuarioController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7126/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Index(Usuario usuario)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Usuario/login", usuario);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result != null && !string.IsNullOrEmpty(result.token))
                {
                    HttpContext.Session.SetString("Token", result.token);
                    return RedirectToAction("Index", "Categoria"); // Redirect to dashboard
                }
            }
            
            ViewBag.Error = "Credenciales Incorrectas";
            return View(usuario);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Token");
            return RedirectToAction("Index", "Tienda");
        }
    }
}
