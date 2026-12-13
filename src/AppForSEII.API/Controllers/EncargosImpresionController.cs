using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using AppForSEII.API.Data;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.EncargoImpresionDTOs;
using AppForSEII.API.DTOs.Pieza3DDTOs;

namespace AppForSEII.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EncargosImpresionController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EncargosImpresionController> _logger;

    public EncargosImpresionController(
        ApplicationDbContext context,
        ILogger<EncargosImpresionController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(IList<EncargoImpresionForGetDTO>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult> GetEncargosImpresion(string? nombre, string? apellidos)
    {
        var encargos = await _context.EncargoImpresiones
            .Where(e => (nombre == null || e.NombreCliente.Contains(nombre)) &&
                        (apellidos == null || e.ApellidosCliente.Contains(apellidos)))
            .OrderBy(e => e.ApellidosCliente)
            .ThenBy(e => e.NombreCliente)
            .Select(e => new EncargoImpresionForGetDTO(
                e.Id,
                e.FechaEncargo,
                e.NombreCliente,
                e.ApellidosCliente,
                e.DireccionEnvio,
                e.NumeroTelefono,
                e.Descripcion,
                e.PrecioTotal,
                e.MetodoPago.ToString()
            ))
            .ToListAsync();

        return Ok(encargos);
    }

    [HttpGet]
    [Route("[action]/{id}")]
    [ProducesResponseType(typeof(EncargoImpresionForGetDTO), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> GetEncargoImpresionDetails(int id)
    {
        // cargamos el encargo con sus líneas, y de cada línea su pieza y su material
        var encargo = await _context.EncargoImpresiones
            .Include(e => e.LineasEncargo)
                .ThenInclude(l => l.Pieza3D)
            .Include(e => e.LineasEncargo)
                .ThenInclude(l => l.Material)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (encargo == null)
        {
            return NotFound();
        }

        return Ok(ToEncargoForGetDTO(encargo));
    }

    // METODO POST
    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(typeof(EncargoImpresionForGetDTO), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> CreateEncargoImpresion(EncargoImpresionForCreateDTO createDTO)
    {
        // La web manda el usuario en el DTO; si no viene, uso la identidad de la petición (para los tests)
        string? currentUserName = !string.IsNullOrWhiteSpace(createDTO.ClienteUserName)
            ? createDTO.ClienteUserName
            : User?.Identity?.Name;

        var cliente = string.IsNullOrWhiteSpace(currentUserName)
            ? null
            : await _context.Users.OfType<Cliente>().FirstOrDefaultAsync(c => c.UserName == currentUserName);

        if (cliente == null)
        {
            ModelState.AddModelError("Cliente", "Error! Client is not registered or authenticated.");
        }

        if (ModelState.ErrorCount > 0)
        {
            return BadRequest(new ValidationProblemDetails(ModelState));
        }

        // 1. Creamos el encargo con la lista de líneas vacía
        var encargo = new EncargoImpresion
        {
            FechaEncargo = DateTime.Now,
            NombreCliente = createDTO.NombreCliente,
            ApellidosCliente = createDTO.ApellidosCliente,
            DireccionEnvio = createDTO.DireccionEnvio,
            NumeroTelefono = createDTO.NumeroTelefono,
            Descripcion = createDTO.Descripcion,
            MetodoPago = createDTO.MetodoPago,
            PrecioTotal = 0,
            Cliente = cliente!,
            LineasEncargo = new List<LineaEncargo>()
        };

        decimal precioTotalCalculado = 0;

        // aquí vamos sumando los gramos que hacen falta de cada material (clave: id del material)
        var gramosNecesarios = new Dictionary<int, (Material Material, decimal Gramos)>();

        // 2. Recorremos las líneas para comprobarlas, calcular sus precios y asociarlas al encargo
        foreach (var item in createDTO.LineasEncargo)
        {
            var material = await _context.Materiales.FindAsync(item.MaterialId);
            // cargamos la pieza con sus materiales válidos para poder comprobar el material elegido
            var pieza = await _context.Piezas3D
                .Include(p => p.MaterialesValidos)
                .FirstOrDefaultAsync(p => p.Id == item.Pieza3DID);

            if (material == null || pieza == null)
            {
                ModelState.AddModelError("LineasEncargo", "Error! La pieza o el material indicados no existen.");
                continue;
            }

            // FA 7.3: el material elegido tiene que ser uno de los materiales válidos de la pieza
            if (!pieza.MaterialesValidos.Any(m => m.Id == material.Id))
            {
                ModelState.AddModelError("LineasEncargo",
                    $"Error! El material {material.Nombre} no es válido para la pieza {pieza.Nombre}.");
                continue;
            }

            // El precio de una pieza es su peso en gramos por el precio por gramo del material
            decimal precioUnidad = pieza.Peso * material.PrecioPorGramo;
            decimal subtotal = precioUnidad * item.Cantidad;

            // sumamos los gramos que necesita esta línea al total de su material
            decimal gramosLinea = pieza.Peso * item.Cantidad;
            if (gramosNecesarios.ContainsKey(material.Id))
                gramosNecesarios[material.Id] = (material, gramosNecesarios[material.Id].Gramos + gramosLinea);
            else
                gramosNecesarios[material.Id] = (material, gramosLinea);

            var linea = new LineaEncargo
            {
                Cantidad = item.Cantidad,
                PrecioUnidad = precioUnidad,
                Subtotal = subtotal,
                Pieza3DId = item.Pieza3DID,
                MaterialId = item.MaterialId,
                Pieza3D = pieza,
                Material = material,
                EncargoImpresion = encargo
            };

            encargo.LineasEncargo.Add(linea);
            precioTotalCalculado += subtotal;
        }

        // FA 7.4: comprobamos que hay stock suficiente de cada material para todo el encargo
        foreach (var (material, gramos) in gramosNecesarios.Values)
        {
            if (gramos > material.StockGramos)
            {
                ModelState.AddModelError("LineasEncargo",
                    $"Error! No hay material suficiente de {material.Nombre} para imprimir las piezas del encargo.");
            }
        }

        if (ModelState.ErrorCount > 0)
        {
            return BadRequest(new ValidationProblemDetails(ModelState));
        }

        // 3. Descontamos del stock los gramos de material que se van a usar
        foreach (var (material, gramos) in gramosNecesarios.Values)
        {
            material.StockGramos -= gramos;
        }

        // 4. Asignamos el precio total ya calculado al encargo
        encargo.PrecioTotal = precioTotalCalculado;

        // 5. Guardamos en la base de datos
        _context.Add(encargo);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Conflict("Error: " + ex.Message);
        }

        return CreatedAtAction(nameof(GetEncargoImpresionDetails), new { id = encargo.Id }, ToEncargoForGetDTO(encargo));
    }

    // Convierte un encargo (con sus líneas, piezas y materiales cargados) en el DTO que se envía a la web
    private static EncargoImpresionForGetDTO ToEncargoForGetDTO(EncargoImpresion encargo)
    {
        var encargoDTO = new EncargoImpresionForGetDTO(
            encargo.Id,
            encargo.FechaEncargo,
            encargo.NombreCliente,
            encargo.ApellidosCliente,
            encargo.DireccionEnvio,
            encargo.NumeroTelefono,
            encargo.Descripcion,
            encargo.PrecioTotal,
            encargo.MetodoPago.ToString()
        );

        encargoDTO.LineasEncargo = encargo.LineasEncargo
            .Select(l => new LineaEncargoForGetDTO(
                l.Id,
                l.Cantidad,
                l.PrecioUnidad,
                l.Subtotal,
                new Pieza3DForListDTO(
                    l.Pieza3D.Id,
                    l.Pieza3D.Nombre,
                    l.Pieza3D.Peso,
                    l.Pieza3D.Categoria.ToString()
                ),
                l.Material?.Nombre ?? string.Empty
            ))
            .ToList();

        return encargoDTO;
    }
}