using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_pag40.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public string? visitante { get; set; }
        public string? fecha { get; set; }

        public DateTime fechaCreacion { get; set; } = new DateTime(2026, 5, 19);

        public int cantidadDias { get; set; }

        public List<string> visitantes = new List<string>();


        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            visitante = "Dan";
            fecha = DateTime.Now.ToString("dd-MM-yyyy");
            DateTime fechaActual = DateTime.Now;
            TimeSpan diferencia = fechaActual - fechaCreacion;
            cantidadDias = diferencia.Days;

            visitantes.Add("Matias");
            visitantes.Add("Micaela");
            visitantes.Add("Andres");
            visitantes.Add("Marta");
        }
    }
}
