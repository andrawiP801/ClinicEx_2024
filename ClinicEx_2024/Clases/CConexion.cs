using MySql.Data.MySqlClient;
using System.Data;
using System.Text.Json;

namespace ClinicEx_2024.Clases
{
    /// <summary>
    /// Administra la conexión a MySQL. Los datos de conexión se leen de un archivo
    /// conexion.json (lo crea el instalador); ya no van escritos en el código.
    /// Búsqueda del archivo: %ProgramData%\ClinicEx\conexion.json y, si no existe,
    /// junto al ejecutable.
    /// </summary>
    public class CConexion
    {
        private sealed class ConfigConexion
        {
            public string Server { get; set; } = "localhost";
            public uint Port { get; set; } = 3308;
            public string User { get; set; } = "";
            public string Password { get; set; } = "";
            public string Database { get; set; } = "ClinicEx_2024";
        }

        private readonly string cadenaConexion;
        private MySqlConnection conex;

        public CConexion()
        {
            var cfg = CargarConfiguracion();

            var builder = new MySqlConnectionStringBuilder
            {
                Server = cfg.Server,
                Port = cfg.Port,
                UserID = cfg.User,
                Password = cfg.Password,
                Database = cfg.Database,
                ConnectionTimeout = 30,
            };

            cadenaConexion = builder.ConnectionString;
            conex = new MySqlConnection(cadenaConexion);
        }

        private static ConfigConexion CargarConfiguracion()
        {
            string[] rutas =
            {
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "ClinicEx",
                    "conexion.json"
                ),
                Path.Combine(AppContext.BaseDirectory, "conexion.json"),
            };

            foreach (var ruta in rutas)
            {
                if (!File.Exists(ruta))
                    continue;
                try
                {
                    var cfg = JsonSerializer.Deserialize<ConfigConexion>(
                        File.ReadAllText(ruta),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );
                    if (cfg != null)
                        return cfg;
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "El archivo de configuración de conexión no es válido:\n" + ruta
                    );
                }
            }

            MessageBox.Show(
                "No se encontró el archivo conexion.json. Reinstale el programa o cree el archivo en:\n"
                    + rutas[0]
            );
            return new ConfigConexion();
        }

        // Los nombres en minúscula se conservan porque así los llaman los formularios.
        public MySqlConnection establecerConexion()
        {
            try
            {
                if (conex.State == ConnectionState.Closed)
                {
                    conex.Open();
                }
            }
            catch (MySqlException)
            {
                // No se muestran detalles técnicos (usuario, contraseña) al usuario.
                MessageBox.Show("Error de conexión: Por favor verifique el estado del servidor.");
            }
            return conex;
        }

        public void cerrarConexion()
        {
            if (conex.State != ConnectionState.Closed)
            {
                conex.Close();
            }
        }
    }
}
