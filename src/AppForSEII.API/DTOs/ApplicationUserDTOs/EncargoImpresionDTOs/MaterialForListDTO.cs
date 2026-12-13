using System;
using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.Pieza3DDTOs;

// DTO con la información de un material que se envía a la web
// (se usa para el material por defecto de cada pieza y para la lista de materiales válidos)
public class MaterialForListDTO
{
    public int Id { get; set; }

    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres")]
    public string Nombre { get; set; }

    // precio en euros por cada gramo de material
    public decimal PrecioPorGramo { get; set; }

    // gramos de material que quedan en el almacén
    public decimal StockGramos { get; set; }

    public MaterialForListDTO()
    {
        Nombre = string.Empty;
    }

    public MaterialForListDTO(int id, string nombre, decimal precioPorGramo, decimal stockGramos)
    {
        Id = id;
        Nombre = nombre;
        PrecioPorGramo = precioPorGramo;
        StockGramos = stockGramos;
    }

    // comparamos dos materiales por sus datos (lo necesitan los tests unitarios con Assert.Equal)
    public override bool Equals(object? obj)
    {
        return obj is MaterialForListDTO dto &&
               Id == dto.Id &&
               Nombre == dto.Nombre &&
               PrecioPorGramo == dto.PrecioPorGramo &&
               StockGramos == dto.StockGramos;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Nombre, PrecioPorGramo, StockGramos);
    }
}