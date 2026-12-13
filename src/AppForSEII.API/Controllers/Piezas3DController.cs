
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net; // Necesario para HttpStatusCode.OK
using AppForSEII.API.Data;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.Pieza3DDTOs;

// El namespace agrupa lógicamente este controlador dentro de la estructura del proyecto
namespace AppForSEII.API.Controllers;

// [Route("api/[controller]")] define la URL base para acceder a este controlador (ej: /api/Piezas3D)[cite: 15]
[Route("api/[controller]")]
// [ApiController] indica que esta clase es un controlador de API, activando comportamientos automáticos[cite: 15]
[ApiController]
public class Piezas3DController : ControllerBase
{
    // Variable para acceder a la base de datos a través de Entity Framework[cite: 15, 17]
    private readonly ApplicationDbContext _context;
    
    // Variable para registrar (loguear) errores o información útil en la consola[cite: 15, 17]
    private readonly ILogger<Piezas3DController> _logger;

    // Constructor del controlador: recibe automáticamente las dependencias (Inyección de Dependencias)
    public Piezas3DController(ApplicationDbContext context, ILogger<Piezas3DController> logger)
    {
        _context = context; // Guardar la conexión a la base de datos
        _logger = logger;   // Guardar el sistema de logs
    }

    // ==========================================================================
    // MÉTODO DE ACCIÓN GET: Filtrar Piezas 3D por nombre y categoría (o devolver todas si son null)
    // ==========================================================================
    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(IList<Pieza3DForListDTO>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult> GetPiezas3D(string? name, CategoriaPieza? categoria)
    {
        // 1. Consultar la base de datos aplicando el filtro Where, cargando también los materiales válidos
        var piezasBD = await _context.Piezas3D
            .Include(p => p.MaterialesValidos)// Cargar los materiales válidos de cada pieza para poder calcular el material por defecto
            .Where(p => (name == null || p.Nombre.Contains(name)) &&
                        (categoria == null || p.Categoria == categoria))
            .OrderBy(p => p.Categoria)      // Orden principal por categoría
            .ThenBy(p => p.Nombre)          // Orden secundario por nombre
            .ToListAsync();

        // 2. Convertir cada pieza en su DTO, calculando su material por defecto
        var piezas = piezasBD
            .Select(p => new Pieza3DForListDTO(
                p.Id,
                p.Nombre,
                p.Peso,
                p.Categoria.ToString(),
                CalcularMaterialPorDefecto(p),
                p.MaterialesValidos
                    .OrderBy(m => m.PrecioPorGramo)
                    .Select(m => new MaterialForListDTO(m.Id, m.Nombre, m.PrecioPorGramo, m.StockGramos))
                    .ToList()))
            .ToList();

        // 3. Devolver la lista resultante con un código HTTP 200 (OK)
        return Ok(piezas);
    }

    // Devuelve el material más barato de la pieza que tenga stock suficiente para imprimirla (FA 2.1)
    // Si ningún material tiene stock suficiente devuelve null, para que la web avise al cliente (FA 2.2)
    private static MaterialForListDTO? CalcularMaterialPorDefecto(Pieza3D pieza)
    {
        var material = pieza.MaterialesValidos
            .Where(m => m.StockGramos >= pieza.Peso)   // solo los que tienen stock para imprimir una unidad
            .OrderBy(m => m.PrecioPorGramo)            // el más barato primero
            .FirstOrDefault();

        if (material == null)
            return null;

        return new MaterialForListDTO(material.Id, material.Nombre, material.PrecioPorGramo, material.StockGramos);
    }

}