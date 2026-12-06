using System.ComponentModel.DataAnnotations;
using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class LineaCarrito
{
    public int AccesorioId { get; set; }
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Compatibilidad { get; set; } = "";
    public int Cantidad { get; set; }
    public int Disponibles { get; set; }
    public decimal PrecioUnidad { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnidad;
}

public class DatosCompraForm
{
    [Required(ErrorMessage = "Indica tu nombre")]
    public string NombreCliente { get; set; } = "";

    [Required(ErrorMessage = "Indica tus apellidos")]
    public string ApellidosCliente { get; set; } = "";

    [Required(ErrorMessage = "Indica la dirección de envío")]
    [StringLength(100, MinimumLength = 10, ErrorMessage = "La dirección debe tener entre 10 y 100 caracteres")]
    public string DireccionEnvio { get; set; } = "";

    [Required(ErrorMessage = "Indica el teléfono")]
    [Phone(ErrorMessage = "El teléfono no es válido")]
    public string NumeroTelefono { get; set; } = "";

    public MetodoPago MetodoPago { get; set; } = Enum.GetValues<MetodoPago>().First();
}

public class CompraAccesoriosStateContainer
{
    public List<LineaCarrito> Lineas { get; } = new();
    public decimal PrecioTotal { get; private set; }

    // Datos del formulario de compra: se conservan al volver al listado (flujo 7.2)
    public DatosCompraForm Datos { get; private set; } = new();

    // Mensaje pendiente de mostrar en el listado (flujo 7.3)
    public string? Aviso { get; set; }

    // Tu método original: añade una unidad
    public void AddAccesorio(Accesorio3DForGetDTO a) => AddAccesorio(a, 1);

    // Añade varias unidades. Devuelve un aviso si se supera el stock (flujo 3.1)
    public string? AddAccesorio(Accesorio3DForGetDTO a, int cantidad)
    {
        var linea = Lineas.FirstOrDefault(l => l.AccesorioId == a.Id);
        if (linea == null)
        {
            linea = new LineaCarrito
            {
                AccesorioId = a.Id,
                Nombre = a.Nombre,
                Categoria = a.Categoria?.ToString() ?? "",
                Compatibilidad = a.Compatibilidad,
                Cantidad = 0,
                Disponibles = a.CantidadDisponible,
                PrecioUnidad = (decimal)a.Precio
            };
            Lineas.Add(linea);
        }
        return SetCantidad(linea, linea.Cantidad + Math.Max(cantidad, 1));
    }

    // Cambia la cantidad de una línea (flujos 3.1 y 5). Devuelve un aviso si se ajusta al stock
    public string? SetCantidad(LineaCarrito linea, int cantidad)
    {
        string? aviso = null;
        if (cantidad > linea.Disponibles)
        {
            cantidad = linea.Disponibles;
            aviso = $"La cantidad máxima disponible de \"{linea.Nombre}\" es {linea.Disponibles}.";
        }
        if (cantidad < 1) cantidad = 1;
        linea.Cantidad = cantidad;
        ComputeTotalPrice();
        return aviso;
    }

    // Ajusta el stock de las líneas a los datos actuales del listado
    public string? SincronizarStock(IEnumerable<Accesorio3DForGetDTO> actuales)
    {
        var avisos = new List<string>();
        foreach (var linea in Lineas.ToList())
        {
            var actual = actuales.FirstOrDefault(a => a.Id == linea.AccesorioId);
            if (actual == null)
            {
                Lineas.Remove(linea);
                avisos.Add($"\"{linea.Nombre}\" ya no tiene stock y se ha quitado del carrito.");
            }
            else
            {
                linea.Disponibles = actual.CantidadDisponible;
                var aviso = SetCantidad(linea, linea.Cantidad);
                if (aviso != null) avisos.Add(aviso);
            }
        }
        ComputeTotalPrice();
        return avisos.Count == 0 ? null : string.Join(" ", avisos);
    }

    public void RemoveLinea(LineaCarrito linea)
    {
        Lineas.Remove(linea);
        ComputeTotalPrice();
    }

    public void ClearCarrito()
    {
        Lineas.Clear();
        PrecioTotal = 0;
        Datos = new DatosCompraForm();
    }

    private void ComputeTotalPrice() => PrecioTotal = Lineas.Sum(l => l.Subtotal);
}