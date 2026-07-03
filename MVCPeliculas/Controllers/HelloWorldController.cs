using Microsoft.AspNetCore.Mvc;
using MVCPeliculas.Models;
using System.Diagnostics;
using System.Text.Encodings.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MVCPeliculas.Controllers
{
    public class HelloWorldController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Welcome(string nombre, string apellido, int numVeces = 1)
        {
            // Construir nombre completo y pasar datos a la vista
            ViewData["nombreCompleto"] = $"{nombre} {apellido}";
            ViewData["numVeces"] = numVeces;
            return View();
        }
        public string Greeting(string nombre, int id=1)
        {

            return HtmlEncoder.Default.Encode($"Hola {nombre},ID: {id} ");
        }
    }

}