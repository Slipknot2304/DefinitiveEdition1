using DefinitiveEdition1.Models;
using DefinitiveEdition1.Services;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Configuration;
using BCrypt.Net;

namespace DefinitiveEdition1.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;

        public AccountController(IConfiguration config)
        {
            _config = config;
        }

        // Este método maneja la solicitud GET para el inicio de sesión
        public IActionResult Login()
        {
            return View();
        }



        // Este método maneja la solicitud GET para el registro
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterRequest request)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");
            long lastId = 0;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Valida el formato del correo electrónico antes de intentar insertar en la base de datos
                if (!request.IsValidEmail())
                {
                    // Usamos TempData para pasar el correo a la siguiente acción
                    TempData["NewUserEmail"] = request.Email;
                    return RedirectToAction("Register");
                }

                if(!request.IsValidPassword()) {

                    // Usamos TempData para pasar la contraseña a la siguiente acción
                    TempData["NewUserPassword"] = request.Password;
                    return RedirectToAction("Register");
                }

                // Prepara la consulta SQL para insertar un nuevo usuario y obtener el ID generado
                string query = "INSERT INTO users (name, email, password, nickname) VALUES (@name, @email, @password, @nickname); SELECT LAST_INSERT_ID();";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", request.Name);
                    cmd.Parameters.AddWithValue("@email", request.Email);
                    cmd.Parameters.AddWithValue("@nickname", request.Nickname);

                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password); // Hashea la contraseña antes de almacenarla en la base de datos
                    cmd.Parameters.AddWithValue("@password", hashedPassword);

                    // ExecuteScalar devuelve la primera columna de la primera fila (nuestro ID)
                    lastId = Convert.ToInt64(cmd.ExecuteScalar());
                }
            }

            // Usamos TempData para pasar el ID a la siguiente acción (Login)
            TempData["NewUserId"] = lastId.ToString();
            return RedirectToAction("Login");
        }
    }
}
