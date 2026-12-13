using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.UIT.ReservarImpresora3D
{
    public class CreateReserva_PO : ReservaPageObject
    {
        private readonly By _tablaResumen = By.Id("tablaResumen");

        public CreateReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private void Write(By by, string text)
        {
            var campo = _driver.FindElement(by);
            campo.Clear();
            // El Tab hace que Blazor registre el valor escrito
            campo.SendKeys(text + Keys.Tab);
        }

        // Pasos 5 y 6: datos del cliente y método de pago ("Tarjeta de crédito", "PayPal" o "Bizum")
        public void FillInReservaInfo(string nombre, string apellidos, string direccion, string metodoPago)
        {
            WaitForBeingVisible(By.Id("nombre"));
            Write(By.Id("nombre"), nombre);
            Write(By.Id("apellidos"), apellidos);
            Write(By.Id("direccion"), direccion);
            new SelectElement(_driver.FindElement(By.Id("metodoPago"))).SelectByText(metodoPago);
        }

        // Flujo alternativo 7.3: cambia el tiempo de una impresora ("1 hora", "2 horas", ... "1 día", "2 días")
        public void ChangeTiempo(string nombreImpresora, string tiempo)
        {
            WaitForBeingVisible(_tablaResumen);
            var desplegable = _driver.FindElement(By.XPath(
                $"//table[@id='tablaResumen']//tr[td[1][normalize-space()='{nombreImpresora}']]//select"));
            new SelectElement(desplegable).SelectByText(tiempo);
        }

        public void PressConfirmarReserva()
        {
            WaitForBeingClickable(By.Id("confirmarReserva"));
            _driver.FindElement(By.Id("confirmarReserva")).Click();
        }

        // Flujo alternativo 7.2
        public void PressModificarImpresoras()
        {
            WaitForBeingClickable(By.Id("modificarImpresoras"));
            _driver.FindElement(By.Id("modificarImpresoras")).Click();
        }

        public void PressAceptar()
        {
            PressOkModalDialog();
        }

        // Solo se comparan las 6 primeras columnas: la fila también contiene el desplegable del tiempo
        public bool CheckResumen(List<string[]> expectedRows)
        {
            WaitForRows(_tablaResumen, expectedRows.Count);
            return CheckBodyTable(expectedRows, _tablaResumen);
        }

        // Subtotal (octava columna) de una impresora del resumen
        public bool CheckSubtotal(string nombreImpresora, string expectedSubtotal)
        {
            return WaitForTextContains(By.XPath(
                $"//table[@id='tablaResumen']//tr[td[1][normalize-space()='{nombreImpresora}']]/td[8]"), expectedSubtotal);
        }

        public bool CheckPrecioTotal(string expectedPrice)
        {
            return WaitForTextContains(By.Id("precioTotal"), expectedPrice);
        }

        // Flujo alternativo 5: acceso al formulario sin impresoras seleccionadas
        public bool CheckNoSeleccionMessage(string expectedMessage)
        {
            return WaitForTextContains(By.Id("mensajeSinSeleccion"), expectedMessage);
        }

        // Flujo alternativo 7.1: datos que quedan escritos en el formulario
        public bool CheckFormValues(string nombre, string apellidos, string direccion)
        {
            WaitForBeingVisible(By.Id("nombre"));
            bool nombreOk = CheckValue("nombre", nombre);
            bool apellidosOk = CheckValue("apellidos", apellidos);
            bool direccionOk = CheckValue("direccion", direccion);
            return nombreOk && apellidosOk && direccionOk;
        }

        private bool CheckValue(string id, string expected)
        {
            var actual = _driver.FindElement(By.Id(id)).GetAttribute("value") ?? string.Empty;
            if (actual != expected)
            {
                _output.WriteLine($"Error en '{id}': esperado '{expected}', actual '{actual}'");
                return false;
            }
            return true;
        }

        // El diálogo de confirmación aparece cuando el formulario pasa la validación del cliente
        private bool DialogAppears()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(3));
            try
            {
                return wait.Until(d => d.FindElements(By.Id("dialogoConfirmacion")).Any());
            }
            catch (WebDriverTimeoutException) { return false; }
        }

        // Flujo alternativo 7.1: aviso de dato obligatorio. Se acepta el texto de la validación del cliente
        // o el que devuelve la API, según quién detecte antes el error.
        public bool CheckValidationError(params string[] expectedErrors)
        {
            if (DialogAppears())
                PressOkModalDialog();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d => expectedErrors.Any(e => d.PageSource.Contains(e)));
            }
            catch (WebDriverTimeoutException) { return false; }
        }
    }
}