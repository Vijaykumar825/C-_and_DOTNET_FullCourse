using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebMVCApp.Models;
using System.Net.Http.Headers;

namespace WebMVCApp.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5000/gateway/enrollment/";

        public EnrollmentController(IHttpClientFactory httpClientFactory)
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
                var enrollments = JsonConvert.DeserializeObject<List<Enrollment>>(content);
                return View(enrollments);
            }
            return View(new List<Enrollment>());
        }

        public async Task<IActionResult> Create(int? batchId)
        {
            AddAuthHeader();
            
            // Fetch Batches for the dropdown
            var batchResponse = await _httpClient.GetAsync("http://localhost:5000/gateway/batch/");
            if (batchResponse.IsSuccessStatusCode)
            {
                var batchContent = await batchResponse.Content.ReadAsStringAsync();
                var batches = JsonConvert.DeserializeObject<List<Batch>>(batchContent);
                ViewBag.Batches = batches;
            }

            var model = new Enrollment();
            if (batchId.HasValue) model.BatchId = batchId.Value;
            
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            AddAuthHeader();
            var json = JsonConvert.SerializeObject(enrollment);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Applied Successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Failed to Enroll: {response.StatusCode}. {error}";
            
            // Re-fetch batches if failed
            var batchResponse = await _httpClient.GetAsync("http://localhost:5000/gateway/batch/");
            if (batchResponse.IsSuccessStatusCode)
            {
                var batchContent = await batchResponse.Content.ReadAsStringAsync();
                var batches = JsonConvert.DeserializeObject<List<Batch>>(batchContent);
                ViewBag.Batches = batches;
            }

            return View(enrollment);
        }

        public async Task<IActionResult> Details(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(_baseUrl + id);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var enrollment = JsonConvert.DeserializeObject<Enrollment>(content);
                return View(enrollment);
            }
            return NotFound();
        }

        public async Task<IActionResult> Edit(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(_baseUrl + id);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var enrollment = JsonConvert.DeserializeObject<Enrollment>(content);
                return View(enrollment);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Enrollment enrollment)
        {
            AddAuthHeader();
            var content = new StringContent(JsonConvert.SerializeObject(enrollment), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(_baseUrl + id, content);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            return View(enrollment);
        }

        public async Task<IActionResult> Delete(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync(_baseUrl + id);
            return RedirectToAction(nameof(Index));
        }
    }
}
