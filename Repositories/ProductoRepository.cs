using Npgsql;
using StockFlow.Data;
using StockFlow.Models;

namespace StockFlow.Repositories;

public class ProductoRepository
{
    // =========================
    // OBTENER TODOS
    // =========================
    public List<Producto> ObtenerTodos(int idNegocio)
    {
        var productos = new List<Producto>();

        using var connection = DatabaseConnection.GetConnection();
        connection.Open();

        string sql = @"
            SELECT
                id_producto,
                id_negocio,
                id_categoria,
                codigo,
                nombre,
                descripcion,
                precio_compra,
                precio_venta,
                cantidad,
                stock_minimo,
                activo
            FROM productos
            WHERE id_negocio = @idNegocio
              AND activo = TRUE
            ORDER BY id_producto;
        ";

        using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "@idNegocio",
            idNegocio
        );

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var producto = new Producto
            {
                IdProducto = reader.GetInt32(0),
                IdNegocio = reader.GetInt32(1),

                IdCategoria = reader.IsDBNull(2)
                    ? null
                    : reader.GetInt32(2),

                Codigo = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3),

                Nombre = reader.GetString(4),

                Descripcion = reader.IsDBNull(5)
                    ? null
                    : reader.GetString(5),

                PrecioCompra = reader.GetDecimal(6),
                PrecioVenta = reader.GetDecimal(7),
                Cantidad = reader.GetInt32(8),
                StockMinimo = reader.GetInt32(9),
                Activo = reader.GetBoolean(10)
            };

            productos.Add(producto);
        }

        return productos;
    }

// =========================
// OBTENER PRODUCTOS CON STOCK BAJO
// =========================
public List<Producto> ObtenerStockBajo(int idNegocio)
{
    var productos = new List<Producto>();

    using var connection = DatabaseConnection.GetConnection();
    connection.Open();

    string sql = @"
        SELECT
            id_producto,
            id_negocio,
            id_categoria,
            codigo,
            nombre,
            descripcion,
            precio_compra,
            precio_venta,
            cantidad,
            stock_minimo,
            activo
        FROM productos
        WHERE id_negocio = @idNegocio
          AND activo = TRUE
          AND cantidad <= stock_minimo
        ORDER BY cantidad ASC, nombre ASC;
    ";

    using var command = new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue(
        "@idNegocio",
        idNegocio
    );

    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        var producto = new Producto
        {
            IdProducto = reader.GetInt32(0),
            IdNegocio = reader.GetInt32(1),

            IdCategoria = reader.IsDBNull(2)
                ? null
                : reader.GetInt32(2),

            Codigo = reader.IsDBNull(3)
                ? null
                : reader.GetString(3),

            Nombre = reader.GetString(4),

            Descripcion = reader.IsDBNull(5)
                ? null
                : reader.GetString(5),

            PrecioCompra = reader.GetDecimal(6),
            PrecioVenta = reader.GetDecimal(7),
            Cantidad = reader.GetInt32(8),
            StockMinimo = reader.GetInt32(9),
            Activo = reader.GetBoolean(10)
        };

        productos.Add(producto);
    }

    return productos;
}

    // =========================
    // BUSCAR PRODUCTO
    // =========================
    public List<Producto> Buscar(
        int idNegocio,
        string termino
    )
    {
        var productos = new List<Producto>();

        using var connection =
            DatabaseConnection.GetConnection();

        connection.Open();

        string sql = @"
            SELECT
                id_producto,
                id_negocio,
                id_categoria,
                codigo,
                nombre,
                descripcion,
                precio_compra,
                precio_venta,
                cantidad,
                stock_minimo,
                activo
            FROM productos
            WHERE id_negocio = @idNegocio
              AND activo = TRUE
              AND (
                    nombre ILIKE @termino
                    OR codigo ILIKE @termino
                  )
            ORDER BY nombre;
        ";

        using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "@idNegocio",
            idNegocio
        );

        command.Parameters.AddWithValue(
            "@termino",
            $"%{termino}%"
        );

        using var reader =
            command.ExecuteReader();

        while (reader.Read())
        {
            var producto = new Producto
            {
                IdProducto = reader.GetInt32(0),
                IdNegocio = reader.GetInt32(1),

                IdCategoria = reader.IsDBNull(2)
                    ? null
                    : reader.GetInt32(2),

                Codigo = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3),

                Nombre = reader.GetString(4),

                Descripcion = reader.IsDBNull(5)
                    ? null
                    : reader.GetString(5),

                PrecioCompra = reader.GetDecimal(6),
                PrecioVenta = reader.GetDecimal(7),
                Cantidad = reader.GetInt32(8),
                StockMinimo = reader.GetInt32(9),
                Activo = reader.GetBoolean(10)
            };

            productos.Add(producto);
        }

        return productos;
    }
 // =========================
    // EDITAR PRODUCTO  
    // =========================
    public Producto? ObtenerPorCodigo(int idNegocio, string codigo)
{
    using var connection = DatabaseConnection.GetConnection();
    connection.Open();

    string sql = @"
        SELECT
            id_producto,
            id_negocio,
            id_categoria,
            codigo,
            nombre,
            descripcion,
            precio_compra,
            precio_venta,
            cantidad,
            stock_minimo,
            activo
        FROM productos
        WHERE id_negocio = @idNegocio
          AND codigo = @codigo
          AND activo = TRUE;
    ";

    using var command = new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue("@idNegocio", idNegocio);
    command.Parameters.AddWithValue("@codigo", codigo);

    using var reader = command.ExecuteReader();

    if (!reader.Read())
        return null;

    return new Producto
    {
        IdProducto = reader.GetInt32(0),
        IdNegocio = reader.GetInt32(1),

        IdCategoria = reader.IsDBNull(2)
            ? null
            : reader.GetInt32(2),

        Codigo = reader.IsDBNull(3)
            ? null
            : reader.GetString(3),

        Nombre = reader.GetString(4),

        Descripcion = reader.IsDBNull(5)
            ? null
            : reader.GetString(5),

        PrecioCompra = reader.GetDecimal(6),
        PrecioVenta = reader.GetDecimal(7),
        Cantidad = reader.GetInt32(8),
        StockMinimo = reader.GetInt32(9),
        Activo = reader.GetBoolean(10)
    };
}

public bool Actualizar(Producto producto)
{
    using var connection = DatabaseConnection.GetConnection();
    connection.Open();

    string sql = @"
        UPDATE productos
        SET
            id_categoria = @idCategoria,
            codigo = @codigo,
            nombre = @nombre,
            descripcion = @descripcion,
            precio_compra = @precioCompra,
            precio_venta = @precioVenta,
            cantidad = @cantidad,
            stock_minimo = @stockMinimo
        WHERE id_producto = @idProducto
          AND id_negocio = @idNegocio
          AND activo = TRUE;
    ";

    using var command = new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue(
        "@idCategoria",
        producto.IdCategoria.HasValue
            ? producto.IdCategoria.Value
            : DBNull.Value
    );

    command.Parameters.AddWithValue(
        "@codigo",
        (object?)producto.Codigo ?? DBNull.Value
    );

    command.Parameters.AddWithValue(
        "@nombre",
        producto.Nombre
    );

    command.Parameters.AddWithValue(
        "@descripcion",
        (object?)producto.Descripcion ?? DBNull.Value
    );

    command.Parameters.AddWithValue(
        "@precioCompra",
        producto.PrecioCompra
    );

    command.Parameters.AddWithValue(
        "@precioVenta",
        producto.PrecioVenta
    );

    command.Parameters.AddWithValue(
        "@cantidad",
        producto.Cantidad
    );

    command.Parameters.AddWithValue(
        "@stockMinimo",
        producto.StockMinimo
    );

    command.Parameters.AddWithValue(
        "@idProducto",
        producto.IdProducto
    );

    command.Parameters.AddWithValue(
        "@idNegocio",
        producto.IdNegocio
    );

    int filasAfectadas = command.ExecuteNonQuery();

    return filasAfectadas > 0;
}



// =========================
// DESACTIVAR PRODUCTO
// =========================
public bool Desactivar(int idNegocio, int idProducto)
{
    using var connection = DatabaseConnection.GetConnection();
    connection.Open();

    string sql = @"
        UPDATE productos
        SET activo = FALSE
        WHERE id_producto = @idProducto
          AND id_negocio = @idNegocio
          AND activo = TRUE;
    ";

    using var command = new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue(
        "@idProducto",
        idProducto
    );

    command.Parameters.AddWithValue(
        "@idNegocio",
        idNegocio
    );

    int filasAfectadas = command.ExecuteNonQuery();

    return filasAfectadas > 0;
}



    // =========================
    // AGREGAR PRODUCTO
    // =========================
    public bool Agregar(Producto producto)
    {
        using var connection =
            DatabaseConnection.GetConnection();

        connection.Open();

        string sql = @"
            INSERT INTO productos (
                id_negocio,
                id_categoria,
                codigo,
                nombre,
                descripcion,
                precio_compra,
                precio_venta,
                cantidad,
                stock_minimo,
                activo
            )
            VALUES (
                @idNegocio,
                @idCategoria,
                @codigo,
                @nombre,
                @descripcion,
                @precioCompra,
                @precioVenta,
                @cantidad,
                @stockMinimo,
                TRUE
            );
        ";

        using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "@idNegocio",
            producto.IdNegocio
        );

        command.Parameters.AddWithValue(
            "@idCategoria",
            producto.IdCategoria.HasValue
                ? producto.IdCategoria.Value
                : DBNull.Value
        );

        command.Parameters.AddWithValue(
            "@codigo",
            (object?)producto.Codigo
                ?? DBNull.Value
        );

        command.Parameters.AddWithValue(
            "@nombre",
            producto.Nombre
        );

        command.Parameters.AddWithValue(
            "@descripcion",
            (object?)producto.Descripcion
                ?? DBNull.Value
        );

        command.Parameters.AddWithValue(
            "@precioCompra",
            producto.PrecioCompra
        );

        command.Parameters.AddWithValue(
            "@precioVenta",
            producto.PrecioVenta
        );

        command.Parameters.AddWithValue(
            "@cantidad",
            producto.Cantidad
        );

        command.Parameters.AddWithValue(
            "@stockMinimo",
            producto.StockMinimo
        );

        int filasAfectadas =
            command.ExecuteNonQuery();

        return filasAfectadas > 0;
    }
}