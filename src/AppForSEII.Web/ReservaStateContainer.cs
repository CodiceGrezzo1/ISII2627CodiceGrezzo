using AppForSEII.Web.API;

namespace AppForSEII.Web;

// Una línea del carrito: la impresora elegida (para mostrarla en pantalla) y su tiempo de reserva
public class LineaCarritoReserva
{
    public LineaCarritoReserva(ImpresoraParaReservarDTO impresora)
    {
        Impresora = impresora;
    }

    public ImpresoraParaReservarDTO Impresora { get; }

    public TiempoReserva TiempoReserva { get; set; } = TiempoReserva.UnaHora;

    // Mismo cálculo que hace la API: PrecioReserva x horas
    public decimal Subtotal => Convert.ToDecimal(Impresora.PrecioReserva) * ReservaStateContainer.HorasDeReserva(TiempoReserva);
}

public class ReservaStateContainer
{
    // Lo que se enviará a la API al confirmar la reserva
    public ReservaForCreateDTO Reserva { get; private set; } = NuevaReserva();

    // Lo que se muestra en pantalla: cada impresora elegida con su tiempo
    public List<LineaCarritoReserva> Carrito { get; } = new List<LineaCarritoReserva>();

    public decimal PrecioTotal { get; private set; }

    // Aviso para el cliente (flujo alternativo 7.4): se muestra en la lista de impresoras
    public string? Aviso { get; set; }

    // Añade una impresora al carrito (una hora por defecto), sin duplicados
    public void AddImpresoraToReserva(ImpresoraParaReservarDTO impresora)
    {
        if (Carrito.Any(l => l.Impresora.Id == impresora.Id))
            return;

        Carrito.Add(new LineaCarritoReserva(impresora));
        Reserva.Lineas.Add(new LineaReservaForCreateDTO
        {
            ImpresoraId = impresora.Id,
            TiempoReserva = TiempoReserva.UnaHora
        });
        ComputeTotalPrice();
    }

    public void RemoveImpresoraFromReserva(LineaCarritoReserva linea)
    {
        Carrito.Remove(linea);
        var lineaDto = Reserva.Lineas.FirstOrDefault(l => l.ImpresoraId == linea.Impresora.Id);
        if (lineaDto != null)
            Reserva.Lineas.Remove(lineaDto);
        ComputeTotalPrice();
    }

    // Quita del carrito la impresora con ese id (si está)
    public void RemoveImpresoraById(int impresoraId)
    {
        var linea = Carrito.FirstOrDefault(l => l.Impresora.Id == impresoraId);
        if (linea != null)
            RemoveImpresoraFromReserva(linea);
    }

    // Cambia el tiempo de reserva de una impresora (flujo alternativo 7.3)
    public void ChangeTiempo(LineaCarritoReserva linea, TiempoReserva tiempo)
    {
        linea.TiempoReserva = tiempo;
        var lineaDto = Reserva.Lineas.FirstOrDefault(l => l.ImpresoraId == linea.Impresora.Id);
        if (lineaDto != null)
            lineaDto.TiempoReserva = tiempo;
        ComputeTotalPrice();
    }

    // Vacía el carrito y los datos de la reserva
    public void ClearReservaCart()
    {
        Carrito.Clear();
        Reserva = NuevaReserva();
        PrecioTotal = 0;
    }

    // Crea una reserva con la lista de líneas ya inicializada (NSwag la deja a null)
    private static ReservaForCreateDTO NuevaReserva()
    {
        return new ReservaForCreateDTO { Lineas = new List<LineaReservaForCreateDTO>() };
    }

    private void ComputeTotalPrice()
    {
        PrecioTotal = Carrito.Sum(l => l.Subtotal);
    }

    public static int HorasDeReserva(TiempoReserva tiempo)
    {
        return tiempo switch
        {
            TiempoReserva.UnaHora => 1,
            TiempoReserva.DosHoras => 2,
            TiempoReserva.TresHoras => 3,
            TiempoReserva.CuatroHoras => 4,
            TiempoReserva.CincoHoras => 5,
            TiempoReserva.UnDia => 24,
            TiempoReserva.DosDias => 48,
            _ => 1
        };
    }
}