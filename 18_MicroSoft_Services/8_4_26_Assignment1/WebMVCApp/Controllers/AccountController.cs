using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebMVCApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebMVCApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5000/gateway/auth/";

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl + "register", content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Account created! Please Login.";
                    return RedirectToAction("Login");
                }
                ViewBag.Error = "Registration error. Check if username is unique.";
            }
            catch { ViewBag.Error = "Auth Service is currently offline."; }
            return View(user);
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(Login login)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl + "login", content);

                if (response.IsSuccessStatusCode)
                {
                    var resultContent = await response.Content.ReadAsStringAsync();
                    var loginResponse = JsonConvert.DeserializeObject<dynamic>(resultContent);
                    if (loginResponse != null && loginResponse.token != null)
                    {
                        string token = loginResponse.token;
                        var handler = new JwtSecurityTokenHandler();
                        var jwtToken = handler.ReadJwtToken(token);
                        var role = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;
                        var username = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "unique_name")?.Value;

                        HttpContext.Session.SetString("JWToken", token);
                        HttpContext.Session.SetString("UserRole", role ?? "User");
                        HttpContext.Session.SetString("Username", username ?? login.Username);
                        return RedirectToAction("Index", "Home");
                    }
                }
                ViewBag.Error = "Invalid username or password.";
            }
            catch { ViewBag.Error = "Service is offline. Make sure APIGateway is running."; }
            return View(login);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
