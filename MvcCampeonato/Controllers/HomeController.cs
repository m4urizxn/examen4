using System.Diagnostics;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;

namespace MvcCampeonato.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public HomeController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<IActionResult> Index(int campeonatoId = 1, int? fecha = null)
    {
        var ruta = fecha.HasValue ? $"api/posiciones/{campeonatoId}/{fecha}" : $"api/posiciones/{campeonatoId}";
        try
        {
            var client = _httpClientFactory.CreateClient("ApiCampeonato");
            return View(await client.GetFromJsonAsync<List<Posicion>>(ruta) ?? []);
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "No se pudo conectar con la API. Compruebe que ApiCampeonato esté ejecutándose en http://localhost:5071.";
            return View(new List<Posicion>());
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
