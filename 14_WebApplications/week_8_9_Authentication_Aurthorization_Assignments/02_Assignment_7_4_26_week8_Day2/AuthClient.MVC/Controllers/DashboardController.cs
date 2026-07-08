using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace AuthClient.MVC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly HttpClient _httpClient;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("AuthAPI");
        }

        public async Task<IActionResult> Index()
        {
            // Set JWT token in header for API call
            var token = User.FindFirst("JWToken")?.Value;
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/data/common");
            if (response.IsSuccessStatusCode)
            {
                ViewBag.ApiData = await response.Content.ReadAsStringAsync();
            }
            else
            {
                ViewBag.ApiData = "Failed to fetch data from API.";
            }

            return View();
        }
    }
}
