using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.ReservaDTOs
{
    public class ReservaDetailDTO
    {
        public int Id { get; set; }
        public DateTime FechaReserva { get; set; }
        public string NombreCliente { get; set; }
        public string? ApellidosCliente { get; set; }
        public string DireccionFacturacion { get; set; }
        public decimal PrecioTotal { get; set; }
        public MetodoPago MetodoPago { get; set; }
        public IList<LineaReservaDTO> Lineas { get; set; }

        public ReservaDetailDTO(int id, DateTime fechaReserva, string nombreCliente, string? apellidosCliente,
            string direccionFacturacion, decimal precioTotal, MetodoPago metodoPago, IList<LineaReservaDTO> lineas)
        {
            Id = id;
            FechaReserva = fechaReserva;
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            DireccionFacturacion = direccionFacturacion;
            PrecioTotal = precioTotal;
            MetodoPago = metodoPago;
            Lineas = lineas;
        }

               // Dos fechas se consideran iguales si difieren menos de un minuto (FechaReserva = DateTime.Now)
        private static bool CompareDate(DateTime date1, DateTime date2)
        {
            return Math.Abs((date1 - date2).TotalMinutes) < 1;
        }

        public override bool Equals(object? obj)
        {
            return obj is ReservaDetailDTO dTO &&
                   Id == dTO.Id &&
                   CompareDate(FechaReserva, dTO.FechaReserva) &&
                   NombreCliente == dTO.NombreCliente &&
                   ApellidosCliente == dTO.ApellidosCliente &&
                   DireccionFacturacion == dTO.DireccionFacturacion &&
                   PrecioTotal == dTO.PrecioTotal &&
                   MetodoPago == dTO.MetodoPago &&
                   Lineas.SequenceEqual(dTO.Lineas);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, NombreCliente, ApellidosCliente, DireccionFacturacion, PrecioTotal, MetodoPago);
        }

    }
}