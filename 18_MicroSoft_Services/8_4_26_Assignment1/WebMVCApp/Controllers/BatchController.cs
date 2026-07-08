using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebMVCApp.Models;
using System.Net.Http.Headers;

namespace WebMVCApp.Controllers
{
    public class BatchController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5000/gateway/batch/";

        public BatchController(IHttpClientFactory httpClientFactory)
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
                var batches = JsonConvert.DeserializeObject<List<Batch>>(content);
                return View(batches);
            }
            return View(new List<Batch>());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Batch batch)
        {
            AddAuthHeader();
            var json = JsonConvert.SerializeObject(batch);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", "Error: " + error);
            return View(batch);
        }

        public async Task<IActionResult> Details(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(_baseUrl + id);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var batch = JsonConvert.DeserializeObject<Batch>(content);
                return View(batch);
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
                var batch = JsonConvert.DeserializeObject<Batch>(content);
                return View(batch);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Batch batch)
        {
            AddAuthHeader();
            var content = new StringContent(JsonConvert.SerializeObject(batch), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(_baseUrl + id, content);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            return View(batch);
        }

        public async Task<IActionResult> Delete(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync(_baseUrl + id);
            return RedirectToAction(nameof(Index));
        }
    }
}
