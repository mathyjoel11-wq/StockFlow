namespace StockFlow.Models;

public class Usuario
{
    public int IdUsuario {get; set;}
    public int IdNegocio {get; set;}
    public string Nombre {get; set;} = string.Empty;
    public string Correo {get; set;} = string.Empty;
    public string Rol {get; set;} = string.Empty;

    public bool Activo {get; set;}
}