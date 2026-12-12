using System;
using System.Collections.Generic;

namespace AppForSEII.UIT.ReservarImpresora3D
{
    public class DetailReserva_PO : ReservaPageObject
    {
        public DetailReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private bool CheckText(string id, string expected)
        {
            var actual = _driver.FindElement(By.Id(id)).Text.Trim();
            if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
            {
                _output.WriteLine($"Error en '{id}': esperado '{expected}', actual '{actual}'");
                return false;
            }
            return true;
        }

        // Paso 7: datos del cliente de la reserva realizada
        public bool CheckDatosReserva(string nombre, string apellidos, string direccion, string metodoPago)
        {
            WaitForBeingVisible(By.Id("datosReserva"));
            bool nombreOk = CheckText("nombreCliente", nombre);
            bool apellidosOk = CheckText("apellidosCliente", apellidos);
            bool direccionOk = CheckText("direccionFacturacion", direccion);
            bool metodoOk = CheckText("metodoPago", metodoPago);
            return nombreOk && apellidosOk && direccionOk && metodoOk;
        }

        // Paso 7: lista de impresoras reservadas
        public bool CheckLineas(List<string[]> expectedRows)
        {
            WaitForRows(By.Id("tablaLineas"), expectedRows.Count);
            return CheckBodyTable(expectedRows, By.Id("tablaLineas"));
        }

        public bool CheckPrecioTotal(string expectedPrice)
        {
            return WaitForTextContains(By.Id("precioTotal"), expectedPrice);
        }
    }
}