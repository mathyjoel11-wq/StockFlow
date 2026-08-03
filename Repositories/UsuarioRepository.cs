using Npgsql;
using StockFlow.Data;
using StockFlow.Models;

namespace StockFlow.Repositories;

public class UsuarioRepository
{
    public Usuario? Login(string correo, string contraseña)
    {
        using var connection = DatabaseConnection.GetConnection();
        connection.Open();

        string sql = @"
            SELECT
                id_usuario,
                id_negocio,
                nombre,
                correo,
                pass_hash,
                rol,
                activo
            FROM usuarios
            WHERE correo = @correo
              AND activo = TRUE;
        ";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@correo", correo);

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        string hashGuardado = reader.GetString(4);

        bool contraseñaCorrecta =
            BCrypt.Net.BCrypt.Verify(contraseña, hashGuardado);

        if (!contraseñaCorrecta)
            return null;

        return new Usuario
        {
            IdUsuario = reader.GetInt32(0),
            IdNegocio = reader.GetInt32(1),
            Nombre = reader.GetString(2),
            Correo = reader.GetString(3),
            Rol = reader.GetString(5),
            Activo = reader.GetBoolean(6)
        };
    }
}