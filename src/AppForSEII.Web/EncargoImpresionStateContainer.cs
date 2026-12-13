// DTOs y clases generadas por NSwag a partir de la API
using AppForSEII.Web.API;

// Namespace de la carpeta donde está guardado este archivo dentro de AppForSEII.Web
namespace AppForSEII.Web;

// Contenedor de estado: guarda en memoria el encargo en preparación y el total
// mientras el usuario navega entre las pantallas del caso de uso
public class EncargoImpresionStateContainer
{
    // Instancia del DTO que se enviará por POST al crear el encargo.
    // Se crea vacía con su lista LineasEncargo inicializada para evitar nulos.
    public EncargoImpresionForCreateDTO Encargo { get; private set; } = new()
    {
        LineasEncargo = new List<LineaEncargoForCreateDTO>()
    };

    // [NUEVO] Guardo cada pieza añadida (nombre, categoría, peso y materiales válidos) por su id,
    // para poder mostrar sus datos en las pantallas y calcular su precio
    public Dictionary<int, Pieza3DForListDTO> PiezasSeleccionadas { get; private set; } = new();

    // [NUEVO] Importe total del encargo: se calcula a partir de las líneas,
    // así se actualiza solo al cambiar la cantidad o el material
    public decimal PrecioTotal => Encargo.LineasEncargo.Sum(l => GetPrecioUnidad(l) * l.Cantidad);

    // [NUEVO] Mensaje que se muestra al volver a la selección de piezas cuando falta material (FA 7.4)
    public string MensajeError { get; set; } = "";

    // Evento por si algún componente quiere suscribirse a cambios del estado
    public event Action? OnChange;

    // Método auxiliar para invocar OnChange si tiene suscriptores
    private void NotifyStateChanged() => OnChange?.Invoke();

    // Añade una pieza con su material por defecto si no estaba ya incluida.
    // [NUEVO] Devuelve false si la pieza no tiene material disponible (FA 2.2)
    public bool AddPiezaToEncargo(Pieza3DForListDTO pieza, int cantidad = 1)
    {
        if (pieza.MaterialPorDefecto == null)
        {
            return false;
        }

        if (!Encargo.LineasEncargo.Any(l => l.Pieza3DID == pieza.Id))
        {
            Encargo.LineasEncargo.Add(new LineaEncargoForCreateDTO
            {
                Cantidad = cantidad,
                Pieza3DID = pieza.Id,
                MaterialId = pieza.MaterialPorDefecto.Id
            });

            PiezasSeleccionadas[pieza.Id] = pieza;
            NotifyStateChanged();
        }

        return true;
    }

    // Elimina una línea concreta de la selección
    public void RemoveLineaEncargo(LineaEncargoForCreateDTO linea)
    {
        if (Encargo.LineasEncargo.Remove(linea))
        {
            PiezasSeleccionadas.Remove(linea.Pieza3DID);
            NotifyStateChanged();
        }
    }

    // [NUEVO] Cambia el material de una línea por otro material válido de su pieza (FA 7.3)
    public void CambiarMaterial(LineaEncargoForCreateDTO linea, int materialId)
    {
        var pieza = GetPieza(linea);
        if (pieza != null && pieza.MaterialesValidos.Any(m => m.Id == materialId))
        {
            linea.MaterialId = materialId;
            NotifyStateChanged();
        }
    }

    // [NUEVO] Devuelve la pieza de una línea
    public Pieza3DForListDTO? GetPieza(LineaEncargoForCreateDTO linea)
    {
        return PiezasSeleccionadas.TryGetValue(linea.Pieza3DID, out var pieza) ? pieza : null;
    }

    // [NUEVO] Devuelve el material elegido para una línea
    public MaterialForListDTO? GetMaterial(LineaEncargoForCreateDTO linea)
    {
        return GetPieza(linea)?.MaterialesValidos.FirstOrDefault(m => m.Id == linea.MaterialId);
    }

    // [NUEVO] Precio de una unidad: peso de la pieza por el precio por gramo del material elegido
    public decimal GetPrecioUnidad(LineaEncargoForCreateDTO linea)
    {
        var pieza = GetPieza(linea);
        var material = GetMaterial(linea);
        if (pieza == null || material == null)
        {
            return 0m;
        }
        return Convert.ToDecimal(pieza.Peso) * Convert.ToDecimal(material.PrecioPorGramo);
    }

    // Vacía todas las líneas seleccionadas
    public void ClearEncargoCart()
    {
        Encargo.LineasEncargo.Clear();
        PiezasSeleccionadas.Clear();
        NotifyStateChanged();
    }

    // Reinicia el encargo cuando ya se ha completado y guardado el encargo
    public void EncargoProcessed()
    {
        Encargo = new EncargoImpresionForCreateDTO
        {
            LineasEncargo = new List<LineaEncargoForCreateDTO>()
        };
        PiezasSeleccionadas = new Dictionary<int, Pieza3DForListDTO>();
        MensajeError = "";
        NotifyStateChanged();
    }
}