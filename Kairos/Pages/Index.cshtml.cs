using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace Kairos.Pages
{

    // CORRECCIÓN: Renombrado a IndexModel
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; } = "";

        // CORRECCIÓN: Ajuste de ILogger a IndexModel
        private readonly ILogger<IndexModel> _logger;

        // CORRECCIÓN: Ajuste del constructor a IndexModel
        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }


        public void OnPost()
        {
            // ! se usa para indicar que se espera un valor no nulo
            string nombre = Request.Form["nombre"]!;
            string apellido = Request.Form["apellido"]!;
            string telefono = Request.Form["telefono"]!;
            string correo = Request.Form["correo"]!;
            string direccion = Request.Form["direccion"]!;
            string fechaString = Request.Form["fecha_registro"]!;

            DateTime fechaRegistro = DateTime.Parse(fechaString);

            // IMPORTANTE: Revisar que la contraseña y usuario sean correctos.
            string connectionString = "server=127.0.0.1; port=3306; database= Kairos; uid=root; password=1234; AllowPublicKeyRetrieval=True;";

            string query = "Insert into empleados (nombre, apellido, telefono, correo, direccion, fecha_registro)" + "values(@nombre,@apellido,@telefono,@correo,@direccion,@fecha_registro)";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", nombre);
                    command.Parameters.AddWithValue("@apellido", apellido);
                    command.Parameters.AddWithValue("@telefono", telefono);
                    command.Parameters.AddWithValue("@correo", correo);
                    command.Parameters.AddWithValue("@direccion", direccion);
                    command.Parameters.AddWithValue("@fecha_registro", fechaRegistro);

                    try
                    {
                        connection.Open();
                        int filasAfectdas = command.ExecuteNonQuery();

                        if (filasAfectdas > 0)
                        {
                            Mensaje = "Registro completado";
                        }
                        else
                        {
                            Mensaje = "No se pudo registrar";
                        }

                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error en la conexión a la base de datos.");
                        Mensaje = "Error al registrar: " + ex.Message;
                    }

                }
            }
        }

        public void OnGet()
        {
            // No se requiere código para la conexión en el método GET
        }

    }

}