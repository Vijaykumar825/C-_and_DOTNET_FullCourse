using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebMVCApp.Models;
using System.Net.Http.Headers;

namespace WebMVCApp.Controllers
{
    public class PaymentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5000/gateway/payment/";

        public PaymentController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        private void AddAuthHeader()
        {
            var token = HttpContext.Session.GetString("JWToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<IActionResult> Index()
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(_baseUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var payments = JsonConvert.DeserializeObject<List<Payment>>(content);
                return View(payments);
            }
            return View(new List<Payment>());
        }

        public IActionResult Create(int enrollmentId)
        {
            var payment = new Payment 
            { 
                EnrollmentId = enrollmentId, 
                Amount = 250, // Default fee
                PaymentDate = DateTime.Now 
            };
            return View(payment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Payment payment)
        {
            try {
                AddAuthHeader();
                payment.PaymentDate = DateTime.Now;
                payment.Status = "Completed";

                var json = JsonConvert.SerializeObject(payment);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Payment Processed Successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Payment Failed: {response.StatusCode}. {error}");
            } catch (Exception ex) {
                ModelState.AddModelError("", $"Service Connection Error: {ex.Message}");
            }
            return View(payment);
        }
    }
}
