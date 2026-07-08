using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace AuthClient.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("AuthAPI");
        }

        public async Task<IActionResult> Index()
        {
            var token = User.FindFirst("JWToken")?.Value;
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/data/admin");
            if (response.IsSuccessStatusCode)
            {
                ViewBag.AdminData = await response.Content.ReadAsStringAsync();
            }
            else
            {
                ViewBag.AdminData = "Failed to fetch admin data from API (Access Denied or API error).";
            }

            return View();
        }
    }
}
