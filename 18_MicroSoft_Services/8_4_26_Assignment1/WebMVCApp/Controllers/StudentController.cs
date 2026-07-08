using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebMVCApp.Models;
using System.Net.Http.Headers;

namespace WebMVCApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5000/gateway/student/";

        public StudentController(IHttpClientFactory httpClientFactory)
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
                var students = JsonConvert.DeserializeObject<List<Student>>(content);
                return View(students);
            }
            return View(new List<Student>());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            AddAuthHeader();
            var json = JsonConvert.SerializeObject(student);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            return View(student);
        }

        public async Task<IActionResult> Details(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(_baseUrl + id);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var student = JsonConvert.DeserializeObject<Student>(content);
                return View(student);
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
                var student = JsonConvert.DeserializeObject<Student>(content);
                return View(student);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            AddAuthHeader();
            var content = new StringContent(JsonConvert.SerializeObject(student), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(_baseUrl + id, content);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            return View(student);
        }

        public async Task<IActionResult> Delete(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync(_baseUrl + id);
            return RedirectToAction(nameof(Index));
        }
    }
}
