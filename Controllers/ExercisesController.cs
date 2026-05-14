using Microsoft.AspNetCore.Mvc;
using DefinitiveEdition1.Models;

namespace DefinitiveEdition1.Controllers
{
    public class ExercisesController : Controller
    {
        // GET: Exercises
        public IActionResult Exercises()
        {
            return View();
        }

        // Exercises/Exercise1
        [HttpGet]
        public IActionResult Exercise1()
        {
            return View();
        }

        [HttpPost]
        public IActionResult MultplosPost()
        {
            var lista = ExerciseModel.ObtenerMultiplos();
            var model = new ExerciseModel
            {
                ResultObtenido = string.Join(", ", lista)
            };


            return View("Exercise1", model);
        }

        // Exercises/Exercise2
        [HttpGet]
        public IActionResult Exercise2()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Exercise2(int numero)
        {
            var resultado = ExerciseModel.CalcularFactorial(numero);
            var model = new ExerciseModel
            {
                ResultObtenido = $"El factorial de {numero} es: {resultado}"
            };
            return View("Exercise2", model);
        }

        // Exercises/Exercise3
        [HttpGet]
        public IActionResult Exercise3()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Exercise3(int cantidad)
        {
            var resultado = ExerciseModel.ObtenerIntegral(cantidad);
            var model = new ExerciseModel
            {
                ResultObtenido = string.Join(", ", resultado)
            };
            return View("Exercise3", model);
        }

    }
}
