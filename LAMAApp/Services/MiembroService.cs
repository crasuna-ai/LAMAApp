using System.Net.Http.Json;
using LAMAApp.Shared;

namespace LAMAApp.Services
{
    public class MiembroService
    {
        private readonly HttpClient _http;

        public MiembroService(HttpClient http)
        {
            _http = http;
        }

        // Obtener todos los miembros
        public async Task<List<Miembro>> GetMiembros()
        {
            var response = await _http.GetAsync("api/Miembros");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Error al obtener miembros: {response.StatusCode} - {error}");
                return new List<Miembro>();
            }

            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return await response.Content.ReadFromJsonAsync<List<Miembro>>(options) ?? new List<Miembro>();
        }

        // Crear nuevo miembro
        public async Task CrearMiembro(Miembro miembro)
        {
            var response = await _http.PostAsJsonAsync("api/Miembros", miembro);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Error al crear miembro: {response.StatusCode} - {error}");
            }
            else
            {
                Console.WriteLine("✅ Miembro creado correctamente.");
            }
        }

        // Eliminar miembro
        public async Task EliminarMiembro(int id)
        {
            var response = await _http.DeleteAsync($"api/Miembros/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Error al eliminar miembro: {response.StatusCode} - {error}");
            }
        }
    }
}
