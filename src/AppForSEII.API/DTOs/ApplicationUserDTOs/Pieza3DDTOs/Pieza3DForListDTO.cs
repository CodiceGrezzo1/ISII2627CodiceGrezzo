using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AppForSEII.API.DTOs.Pieza3DDTOs;

public class Pieza3DForListDTO
{
    public int Id { get; set; }

    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
    public string Nombre { get; set; }

    [Range(0.1, 10000.0, ErrorMessage = "El peso debe ser mayor a 0")]
    public decimal Peso { get; set; }

    [StringLength(50, ErrorMessage = "El nombre de la categoría no puede superar los 50 caracteres")]
    public string Categoria { get; set; }

    // material con el que se imprime la pieza por defecto: el más barato con stock suficiente (FA 2.1)
    // si ningún material tiene stock suficiente vale null, y la web avisa al cliente (FA 2.2)
    // [NUEVO] si es null no se envía en el JSON, porque el cliente generado por NSwag no acepta un null aquí
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MaterialForListDTO? MaterialPorDefecto { get; set; }

    // materiales con los que se puede imprimir la pieza, para poder cambiarlo en el formulario (FA 7.3)
    public List<MaterialForListDTO> MaterialesValidos { get; set; }

    public Pieza3DForListDTO()
    {
        Nombre = string.Empty;
        Categoria = string.Empty;
        MaterialesValidos = new List<MaterialForListDTO>();
    }

    public Pieza3DForListDTO(int id, string nombre, decimal peso, string categoria)
    {
        Id = id;
        Nombre = nombre;
        Peso = peso;
        Categoria = categoria;
        MaterialesValidos = new List<MaterialForListDTO>();
    }

    // constructor con el material por defecto y los materiales válidos
    public Pieza3DForListDTO(int id, string nombre, decimal peso, string categoria,
        MaterialForListDTO? materialPorDefecto, List<MaterialForListDTO> materialesValidos)
        : this(id, nombre, peso, categoria)
    {
        MaterialPorDefecto = materialPorDefecto;
        MaterialesValidos = materialesValidos;
    }

    public override bool Equals(object? obj)
    {
        return obj is Pieza3DForListDTO dto &&
               Id == dto.Id &&
               Nombre == dto.Nombre &&
               Peso == dto.Peso &&
               Categoria == dto.Categoria &&
               EqualityComparer<MaterialForListDTO?>.Default.Equals(MaterialPorDefecto, dto.MaterialPorDefecto);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Nombre, Peso, Categoria, MaterialPorDefecto);
    }
}