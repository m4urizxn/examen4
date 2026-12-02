using System.Net.Http.Json;
namespace MvcCampeonato.Services;
public class CampeonatoApiClient(IHttpClientFactory factory) { public async Task<T?> ObtenerAsync<T>(string ruta) => await factory.CreateClient("ApiCampeonato").GetFromJsonAsync<T>(ruta); }
