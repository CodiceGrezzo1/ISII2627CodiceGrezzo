using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class LineaCarrito
{
    public int AccesorioId { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public int Disponibles { get; set; }
    public decimal PrecioUnidad { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnidad;
}

public class CompraAccesoriosStateContainer
{
    public List<LineaCarrito> Lineas { get; } = new();
    public decimal PrecioTotal { get; private set; }

    public void AddAccesorio(Accesorio3DForGetDTO a)
    {
        var existente = Lineas.FirstOrDefault(l => l.AccesorioId == a.Id);
        if (existente == null)
        {
            Lineas.Add(new LineaCarrito
            {
                AccesorioId = a.Id,
                Nombre = a.Nombre,
                Cantidad = 1,
                Disponibles = a.CantidadDisponible,
                PrecioUnidad = (decimal)a.Precio      // vale si Precio es double o decimal
            });
        }
        else if (existente.Cantidad < existente.Disponibles)
        {
            existente.Cantidad++;
        }
        ComputeTotalPrice();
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
    }

    private void ComputeTotalPrice() => PrecioTotal = Lineas.Sum(l => l.Subtotal);
}