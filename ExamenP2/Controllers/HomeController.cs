using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using ExamenP2.Models;

namespace ExamenP2.Controllers
{
    public class HomeController : Controller
    {
        private static readonly HttpClient client = new HttpClient();
        private const string BASE_URL = "https://digi-api.com/api/v1";

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Buscar(string buscar)
        {
            if (string.IsNullOrEmpty(buscar))
            {
                ViewBag.Error = "Ingresa un nombre o ID.";
                return View("Index");
            }

            try
            {
                string url = $"{BASE_URL}/digimon/{buscar}";

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                var digimon = JsonConvert.DeserializeObject<DigimonDetail>(json);

                return View("Index", digimon);
            }
            catch (Exception)
            {
                ViewBag.Error = "No se encontró ningún Digimon con ese nombre o ID.";
                return View("Index");
            }
        }
    }
}