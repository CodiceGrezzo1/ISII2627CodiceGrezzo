using System;
using AppForSEII.API.DTOs.Pieza3DDTOs;

namespace AppForSEII.API.DTOs.EncargoImpresionDTOs;

public class LineaEncargoForGetDTO
{
    public int Id { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnidad { get; set; }

    public decimal Subtotal { get; set; }

    public Pieza3DForListDTO Pieza3D { get; set; }

    // nombre del material con el que se imprime la pieza (lo pide el paso 7 del caso de uso)
    public string MaterialNombre { get; set; }

    public LineaEncargoForGetDTO()
    {
        Pieza3D = new Pieza3DForListDTO();
        MaterialNombre = string.Empty;
    }

    public LineaEncargoForGetDTO(
        int id,
        int cantidad,
        decimal precioUnidad,
        decimal subtotal,
        Pieza3DForListDTO pieza3D)
    {
        Id = id;
        Cantidad = cantidad;
        PrecioUnidad = precioUnidad;
        Subtotal = subtotal;
        Pieza3D = pieza3D;
        MaterialNombre = string.Empty;
    }

    // constructor que incluye también el nombre del material
    public LineaEncargoForGetDTO(
        int id,
        int cantidad,
        decimal precioUnidad,
        decimal subtotal,
        Pieza3DForListDTO pieza3D,
        string materialNombre)
        : this(id, cantidad, precioUnidad, subtotal, pieza3D)
    {
        MaterialNombre = materialNombre;
    }

    public override bool Equals(object? obj)
    {
        return obj is LineaEncargoForGetDTO dto &&
               Id == dto.Id &&
               Cantidad == dto.Cantidad &&
               PrecioUnidad == dto.PrecioUnidad &&
               Subtotal == dto.Subtotal &&
               EqualityComparer<Pieza3DForListDTO>.Default.Equals(Pieza3D, dto.Pieza3D);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Cantidad, PrecioUnidad, Subtotal, Pieza3D);
    }
}