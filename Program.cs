using StockFlow.Models;
using StockFlow.Repositories;

var usuarioRepository = new UsuarioRepository();
var productoRepository = new ProductoRepository();

Usuario? usuarioActual = null;

// =========================
// LOGIN
// =========================
while (usuarioActual == null)
{
    Console.Clear();

    Console.WriteLine("===== STOCKFLOW =====");
    Console.WriteLine("       INICIAR SESIÓN");
    Console.WriteLine();

    Console.Write("Correo: ");
    string correo = Console.ReadLine() ?? "";

    Console.Write("Contraseña: ");
    string contraseña = Console.ReadLine() ?? "";

    try
    {
        usuarioActual = usuarioRepository.Login(correo, contraseña);

        if (usuarioActual == null)
        {
            Console.WriteLine();
            Console.WriteLine("❌ Usuario o contraseña incorrectos.");
            Pausar();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {ex.Message}");
        Pausar();
    }
}

// =========================
// MENÚ PRINCIPAL
// =========================
bool salir = false;

while (!salir)
{
    Console.Clear();

    Console.WriteLine("===== STOCKFLOW =====");
    Console.WriteLine($"Bienvenido, {usuarioActual.Nombre}");
    Console.WriteLine($"Rol: {usuarioActual.Rol}");
    Console.WriteLine();

    try
{
    var alertasStock =
        productoRepository.ObtenerStockBajo(
            usuarioActual!.IdNegocio
        );

    if (alertasStock.Count > 0)
    {
        int sinStock =
            alertasStock.Count(p => p.Cantidad == 0);

        int stockBajo =
            alertasStock.Count(p => p.Cantidad > 0);

        Console.WriteLine("⚠ ALERTAS DE INVENTARIO");

        if (sinStock > 0)
        {
            Console.WriteLine(
                $"🚨 {sinStock} producto(s) sin stock."
            );
        }

        if (stockBajo > 0)
        {
            Console.WriteLine(
                $"⚠ {stockBajo} producto(s) con stock bajo."
            );
        }

        Console.WriteLine(
            "Seleccione la opción 6 para ver los detalles."
        );

        Console.WriteLine();
    }
}
catch (Exception)
{
    // El menú continúa funcionando aunque
    // falle temporalmente la consulta.
}

Console.WriteLine("1. Ver productos");
Console.WriteLine("2. Registrar producto");
Console.WriteLine("3. Buscar producto");
Console.WriteLine("4. Editar producto");
Console.WriteLine("5. Desactivar producto");
Console.WriteLine("6. Ver alertas de stock");
Console.WriteLine("7. Cerrar sesión");

    Console.WriteLine();
    Console.Write("Seleccione una opción: ");

    string? opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        MostrarProductos();
        break;

    case "2":
        RegistrarProducto();
        break;

    case "3":
        BuscarProducto();
        break;

    case "4":
        EditarProducto();
        break;

    case "5":
        DesactivarProducto();
        break;

    case "6":
        MostrarAlertasStock();
        break;

    case "7":
        salir = true;
        break;

    default:
        Console.WriteLine();
        Console.WriteLine("❌ Opción inválida.");
        Pausar();
        break;
}

try
{
    var alertas =
        productoRepository.ObtenerStockBajo(
            usuarioActual!.IdNegocio
        );

    if (alertas.Count > 0)
    {
        Console.WriteLine(
            $"⚠ {alertas.Count} producto(s) con stock bajo."
        );

        Console.WriteLine();
    }
}
catch
{
    // Si falla la consulta de alertas,
    // el menú puede seguir funcionando.
}

}


// =========================
// MOSTRAR PRODUCTOS
// =========================
void MostrarProductos()
{
    Console.Clear();

    Console.WriteLine("===== PRODUCTOS =====");
    Console.WriteLine();

    try
    {
        var productos =
            productoRepository.ObtenerTodos(usuarioActual!.IdNegocio);

        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
        }
        else
        {
            foreach (var producto in productos)
            {
                Console.WriteLine(
                    $"{producto.Codigo} | " +
                    $"{producto.Nombre} | " +
                    $"Gs. {producto.PrecioVenta:N0} | " +
                    $"Stock: {producto.Cantidad}"
                );
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Pausar();
}

// =========================
// MOSTRAR ALERTAS DE STOCK
// =========================
void MostrarAlertasStock()
{
    Console.Clear();

    Console.WriteLine("===== ALERTAS DE STOCK =====");
    Console.WriteLine();

    try
    {
        var productos =
            productoRepository.ObtenerStockBajo(
                usuarioActual!.IdNegocio
            );

        if (productos.Count == 0)
        {
            Console.WriteLine(
                "✅ Todos los productos tienen stock suficiente."
            );

            Pausar();
            return;
        }

        foreach (var producto in productos)
        {
            if (producto.Cantidad == 0)
            {
                Console.WriteLine("🚨 SIN STOCK");
            }
            else
            {
                Console.WriteLine("⚠ STOCK BAJO");
            }

            Console.WriteLine(
                $"{producto.Codigo} | {producto.Nombre}"
            );

            Console.WriteLine(
                $"Stock actual: {producto.Cantidad} | " +
                $"Stock mínimo: {producto.StockMinimo}"
            );

            Console.WriteLine();
        }

        Console.WriteLine(
            $"⚠ {productos.Count} producto(s) necesitan reposición."
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {ex.Message}");
    }

    Pausar();
}

// =========================
// BUSCAR PRODUCTO
// =========================
void BuscarProducto()
{
    Console.Clear();

    Console.WriteLine("===== BUSCAR PRODUCTO =====");
    Console.WriteLine();

    Console.Write("Nombre o código: ");
    string termino = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(termino))
    {
        Console.WriteLine();
        Console.WriteLine("❌ Debe ingresar un nombre o código.");
        Pausar();
        return;
    }

    try
    {
        var productos =
            productoRepository.Buscar(
                usuarioActual!.IdNegocio,
                termino
            );

        Console.WriteLine();

        if (productos.Count == 0)
        {
            Console.WriteLine("❌ No se encontraron productos.");
            Pausar();
            return;
        }

        Console.WriteLine(
            $"Se encontraron {productos.Count} producto(s):"
        );

        Console.WriteLine();

        foreach (var producto in productos)
        {
            Console.WriteLine(
                $"{producto.Codigo} | " +
                $"{producto.Nombre} | " +
                $"Gs. {producto.PrecioVenta:N0} | " +
                $"Stock: {producto.Cantidad}"
            );
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {ex.Message}");
    }

    Pausar();
}

// =========================
// EDITAR PRODUCTO
// =========================

void EditarProducto()
{
    Console.Clear();

    Console.WriteLine("===== EDITAR PRODUCTO =====");
    Console.WriteLine();

    Console.Write("Código del producto: ");
    string codigo = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(codigo))
    {
        Console.WriteLine();
        Console.WriteLine("❌ Debe ingresar un código.");
        Pausar();
        return;
    }

    try
    {
        var producto =
            productoRepository.ObtenerPorCodigo(
                usuarioActual!.IdNegocio,
                codigo
            );

        if (producto == null)
        {
            Console.WriteLine();
            Console.WriteLine("❌ Producto no encontrado.");
            Pausar();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Producto encontrado:");
        Console.WriteLine(
            $"{producto.Codigo} | {producto.Nombre} | " +
            $"Gs. {producto.PrecioVenta:N0} | " +
            $"Stock: {producto.Cantidad}"
        );

        Console.WriteLine();
        Console.WriteLine(
            "Deje vacío y presione ENTER para mantener el valor actual."
        );
        Console.WriteLine();

        // NOMBRE
        Console.WriteLine($"Nombre actual: {producto.Nombre}");
        Console.Write("Nuevo nombre: ");
        string? nuevoNombre = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevoNombre))
        {
            producto.Nombre = nuevoNombre;
        }

        Console.WriteLine();

        // DESCRIPCIÓN
        Console.WriteLine(
            $"Descripción actual: {producto.Descripcion}"
        );
        Console.Write("Nueva descripción: ");
        string? nuevaDescripcion = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevaDescripcion))
        {
            producto.Descripcion = nuevaDescripcion;
        }

        Console.WriteLine();

        // PRECIO COMPRA
        Console.WriteLine(
            $"Precio compra actual: Gs. {producto.PrecioCompra:N0}"
        );
        Console.Write("Nuevo precio compra: ");
        string? nuevoPrecioCompra = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevoPrecioCompra))
        {
            if (decimal.TryParse(
                nuevoPrecioCompra,
                out decimal precioCompra))
            {
                producto.PrecioCompra = precioCompra;
            }
            else
            {
                Console.WriteLine("❌ Precio de compra inválido.");
                Pausar();
                return;
            }
        }

        Console.WriteLine();

        // PRECIO VENTA
        Console.WriteLine(
            $"Precio venta actual: Gs. {producto.PrecioVenta:N0}"
        );
        Console.Write("Nuevo precio venta: ");
        string? nuevoPrecioVenta = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevoPrecioVenta))
        {
            if (decimal.TryParse(
                nuevoPrecioVenta,
                out decimal precioVenta))
            {
                producto.PrecioVenta = precioVenta;
            }
            else
            {
                Console.WriteLine("❌ Precio de venta inválido.");
                Pausar();
                return;
            }
        }

        Console.WriteLine();

        // CANTIDAD
        Console.WriteLine(
            $"Cantidad actual: {producto.Cantidad}"
        );
        Console.Write("Nueva cantidad: ");
        string? nuevaCantidad = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevaCantidad))
        {
            if (int.TryParse(
                nuevaCantidad,
                out int cantidad))
            {
                producto.Cantidad = cantidad;
            }
            else
            {
                Console.WriteLine("❌ Cantidad inválida.");
                Pausar();
                return;
            }
        }

        Console.WriteLine();

        // STOCK MÍNIMO
        Console.WriteLine(
            $"Stock mínimo actual: {producto.StockMinimo}"
        );
        Console.Write("Nuevo stock mínimo: ");
        string? nuevoStockMinimo = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevoStockMinimo))
        {
            if (int.TryParse(
                nuevoStockMinimo,
                out int stockMinimo))
            {
                producto.StockMinimo = stockMinimo;
            }
            else
            {
                Console.WriteLine("❌ Stock mínimo inválido.");
                Pausar();
                return;
            }
        }

        bool actualizado =
            productoRepository.Actualizar(producto);

        Console.WriteLine();

        if (actualizado)
        {
            Console.WriteLine(
                "✅ Producto actualizado correctamente."
            );
        }
        else
        {
            Console.WriteLine(
                "❌ No se pudo actualizar el producto."
            );
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {ex.Message}");
    }

    Pausar();
}



void DesactivarProducto()
{
    Console.Clear();

    Console.WriteLine("===== DESACTIVAR PRODUCTO =====");
    Console.WriteLine();

    Console.Write("Código del producto: ");
    string codigo = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(codigo))
    {
        Console.WriteLine();
        Console.WriteLine("❌ Debe ingresar un código.");
        Pausar();
        return;
    }

    try
    {
        var producto =
            productoRepository.ObtenerPorCodigo(
                usuarioActual!.IdNegocio,
                codigo
            );

        if (producto == null)
        {
            Console.WriteLine();
            Console.WriteLine("❌ Producto no encontrado.");
            Pausar();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Producto encontrado:");
        Console.WriteLine(
            $"{producto.Codigo} | " +
            $"{producto.Nombre} | " +
            $"Gs. {producto.PrecioVenta:N0} | " +
            $"Stock: {producto.Cantidad}"
        );

        Console.WriteLine();
        Console.Write(
            $"⚠ ¿Está seguro que desea desactivar " +
            $"{producto.Nombre}? (S/N): "
        );

        string confirmacion =
            (Console.ReadLine() ?? "")
            .Trim()
            .ToUpper();

        if (confirmacion != "S")
        {
            Console.WriteLine();
            Console.WriteLine(
                "Operación cancelada. El producto sigue activo."
            );

            Pausar();
            return;
        }

        bool desactivado =
            productoRepository.Desactivar(
                usuarioActual.IdNegocio,
                producto.IdProducto
            );

        Console.WriteLine();

        if (desactivado)
        {
            Console.WriteLine(
                "✅ Producto desactivado correctamente."
            );
        }
        else
        {
            Console.WriteLine(
                "❌ No se pudo desactivar el producto."
            );
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {ex.Message}");
    }

    Pausar();
}



// =========================
// REGISTRAR PRODUCTO
// =========================
void RegistrarProducto()
{
    Console.Clear();

    Console.WriteLine("===== NUEVO PRODUCTO =====");
    Console.WriteLine();

    try
    {
        Console.Write("Código: ");
        string? codigo = Console.ReadLine();

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("ID Categoría: ");
        int idCategoria =
            int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Descripción: ");
        string? descripcion = Console.ReadLine();

        Console.Write("Precio compra: ");
        decimal precioCompra =
            decimal.Parse(Console.ReadLine() ?? "0");

        Console.Write("Precio venta: ");
        decimal precioVenta =
            decimal.Parse(Console.ReadLine() ?? "0");

        Console.Write("Cantidad: ");
        int cantidad =
            int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Stock mínimo: ");
        int stockMinimo =
            int.Parse(Console.ReadLine() ?? "0");

        var producto = new Producto
        {
            IdNegocio = usuarioActual!.IdNegocio,
            IdCategoria = idCategoria,
            Codigo = codigo,
            Nombre = nombre,
            Descripcion = descripcion,
            PrecioCompra = precioCompra,
            PrecioVenta = precioVenta,
            Cantidad = cantidad,
            StockMinimo = stockMinimo
        };

        bool registrado =
            productoRepository.Agregar(producto);

        Console.WriteLine();

        if (registrado)
        {
            Console.WriteLine(
                "✅ Producto registrado correctamente."
            );
        }
        else
        {
            Console.WriteLine(
                "❌ No se pudo registrar el producto."
            );
        }
    }
    catch (FormatException)
    {
        Console.WriteLine();
        Console.WriteLine(
            "❌ Uno de los valores numéricos no es válido."
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {ex.Message}");
    }

    Pausar();
}

// =========================
// PAUSA
// =========================
void Pausar()
{
    Console.WriteLine();
    Console.WriteLine(
        "Presione ENTER para continuar..."
    );

    Console.ReadLine();
}