using MySql.Data.MySqlClient;
using System.Data;

namespace ClinicEx_2024.Clases
{
    public class CConexion // Cambiado de CConexion a Conexion
    {
        private readonly string cadenaConexion;
        private MySqlConnection conex;

        public Conexion()
        {
            // Nota: En un entorno profesional, estos datos vendrían de un 
            // archivo de configuración (App.config) o variables de entorno.
            var builder = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                Port = 3308,
                UserID = "root",
                Password = "tu_password_aqui", 
                Database = "ClinicEx_2024",
                ConnectionTimeout = 30,
                // Pooling = true // Recomendado para optimizar conexiones
            };

            cadenaConexion = builder.ConnectionString;
            conex = new MySqlConnection(cadenaConexion);
        }

        public MySqlConnection EstablecerConexion()
        {
            try
            {
                if (conex.State == ConnectionState.Closed)
                {
                    conex.Open();
                }
            }
            catch (MySqlException ex)
            {
                // Evita mostrar detalles técnicos como contraseñas en el MessageBox
                MessageBox.Show("Error de conexión: Por favor verifique el estado del servidor.");
                // Loguea el error real de forma interna (ex.Message)
            }
            return conex;
        }

        public void CerrarConexion()
        {
            if (conex.State != ConnectionState.Closed)
            {
                conex.Close();
            }
        }
    }
}