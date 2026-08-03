namespace StockFlow.Models;

public class Producto
{
	public int IdProducto { get; set; }
	public int IdNegocio { get; set; }
	public int? IdCategoria { get; set; }
	public string? Codigo { get; set; }
	public string Nombre { get; set; } = string.Empty;
	public string? Descripcion { get; set; }
	public decimal PrecioCompra { get; set; }
	public decimal PrecioVenta { get; set; }
	public int Cantidad { get; set; }
	public int StockMinimo { get; set; }
	public bool Activo { get; set; }
}
