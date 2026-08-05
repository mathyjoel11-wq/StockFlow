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

    Console.WriteLine("1. Ver productos");
    Console.WriteLine("2. Registrar producto");
    Console.WriteLine("3. Buscar producto");
    Console.WriteLine("4. Cerrar sesión");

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
            salir = true;
            break;

        default:
            Console.WriteLine();
            Console.WriteLine("❌ Opción inválida.");
            Pausar();
            break;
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