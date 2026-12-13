using System.Globalization;
using System.Text.RegularExpressions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelo3D
{
    /// <summary>
    /// Page Object de /comprasmodelo3d/listmodelos3d (ListModelos3DParaComprar.razor):
    /// opción del menú, filtros, tabla de modelos, carrito y botón "Comprar modelos".
    /// </summary>
    public class ListModelos3DForCompraModelo3D_PO : PageObject
    {
        // Opción del menú lateral (NavMenu.razor)
        private By _menuComprarModelos3D = By.Id("ComprarModelos3D");

        // Filtros y acciones (ids definidos en la página Razor)
        private By _inputNombre = By.Id("nombre");
        private By _inputCategoria = By.Id("categoria");
        private By _searchButton = By.Id("buscar");
        private By _buyButton = By.Id("comprar");

        // Resultados
        private By _tablaModelos = By.Id("TablaModelos");
        private By _noResultsMessage = By.CssSelector("div.alert.alert-warning");

        // Carrito (la página no le pone id: se localiza por su columna y por su texto)
        private By _cartLines = By.CssSelector("div.col-md-4 div.d-flex > span");
        private By _cartTotal = By.XPath("//div[contains(@class,'col-md-4')]//strong[contains(normalize-space(.),'Total')]");
        private By _emptyCartMessage = By.CssSelector("div.col-md-4 p.text-muted");

        // Aviso de licencias que caducan en el próximo mes (flujo alternativo 7.4)
        private By _avisoLicencia = By.Id("avisoLicencia");

        public ListModelos3DForCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // ------------------------------------------------------------------
        // Utilidades privadas
        // ------------------------------------------------------------------

        private WebDriverWait NewWait(int seconds = 15)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(seconds));
            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementNotInteractableException),
                typeof(InvalidElementStateException));
            return wait;
        }

        // Espera a que el elemento exista, esté visible y habilitado; hace scroll y clic (JS si lo tapa otro elemento).
        private void ClickWhenReady(By by)
        {
            NewWait().Until(d =>
            {
                var el = d.FindElement(by);
                if (!el.Displayed || !el.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
                try
                {
                    el.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].click();", el);
                }
                return true;
            });
        }

        // Botón "Añadir" de la fila del modelo (se busca por nombre, no por id, para no depender de la BD)
        private By AddButtonOf(string nombre) =>
            By.XPath($"//table[@id='TablaModelos']//tr[td[1][normalize-space()='{nombre}']]//button");

        // Botón "Quitar" de la línea del carrito cuyo texto empieza por "<nombre> x "
        private By RemoveButtonOf(string nombre) =>
            By.XPath($"//div[contains(@class,'col-md-4')]//div[span[starts-with(normalize-space(.),'{nombre} x ')]]//button");

        // Campo numérico de cantidad de licencias de la línea del carrito de ese modelo
        private By QuantityInputOf(string nombre) =>
            By.XPath($"//div[contains(@class,'col-md-4')]//div[span[starts-with(normalize-space(.),'{nombre} x ')]]//input[@type='number']");

        // Subtotal (<small>) de la línea del carrito de ese modelo
        private By SubtotalOf(string nombre) =>
            By.XPath($"//div[contains(@class,'col-md-4')]//div[span[starts-with(normalize-space(.),'{nombre} x ')]]/small");

        private static string Normalize(string text) => Regex.Replace(text ?? "", @"\s+", " ").Trim();

        private string SnapshotOfResults()
        {
            try
            {
                return string.Join("|", _driver
                    .FindElements(By.CssSelector("#TablaModelos tbody tr"))
                    .Select(r => r.Text));
            }
            catch (StaleElementReferenceException)
            {
                return "";
            }
        }

        // Texto de la línea del carrito de ese modelo ("Nombre x 2") o "" si no está en el carrito
        private string CartLineOf(string nombre) =>
            _driver.FindElements(_cartLines)
                   .Select(e => Normalize(e.Text))
                   .FirstOrDefault(t => t.StartsWith(nombre + " x ")) ?? "";

        private bool WaitUntil(Func<bool> condition, int seconds)
        {
            try
            {
                NewWait(seconds).Until(d =>
                {
                    try { return condition(); }
                    catch (StaleElementReferenceException) { return false; }
                });
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        private static bool TryParseAmount(string text, out decimal amount)
        {
            // Acepta "17,25 €" y "17.25 €" (depende de la cultura del servidor)
            var m = Regex.Match(text ?? "", @"\d+(?:[.,]\d+)?");
            amount = 0;
            return m.Success && decimal.TryParse(m.Value.Replace(',', '.'),
                NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }

        private void SetFilter(By by, string value)
        {
            var el = _driver.FindElement(by);
            if (string.IsNullOrEmpty(value))
            {
                // Si el campo ya tenía algo de una búsqueda anterior lo vaciamos; si no, no lo tocamos.
                if (!string.IsNullOrEmpty(el.GetAttribute("value")))
                {
                    el.Clear();
                    el.SendKeys(Keys.Tab);
                }
                return;
            }
            el.Clear();
            el.SendKeys(value);
            el.SendKeys(Keys.Tab); // @bind de Blazor se actualiza en el evento "change" (al salir del campo)
        }

        // ------------------------------------------------------------------
        // Acciones
        // ------------------------------------------------------------------

        // Paso 1: el cliente selecciona "Comprar modelos 3D" en el menú principal
        public void ClickMenuComprarModelos3D()
        {
            ClickWhenReady(_menuComprarModelos3D);
            WaitForBeingVisible(_tablaModelos);
        }

        public void FilterModelos(string nombre = "", string categoria = "")
        {
            WaitForBeingClickable(_inputNombre);
            string previous = SnapshotOfResults();

            // La página se pre-renderiza antes de que el circuito de Blazor esté conectado.
            // Un clic anterior a esa conexión se pierde, así que se reintenta (escribiendo los filtros otra vez).
            for (int attempt = 0; attempt < 3; attempt++)
            {
                SetFilter(_inputNombre, nombre);
                SetFilter(_inputCategoria, categoria);
                ClickWhenReady(_searchButton);

                bool changed = WaitUntil(() =>
                    _driver.FindElements(_noResultsMessage).Any(e => e.Displayed)
                    || SnapshotOfResults() != previous, 5);
                if (changed) return;
            }
        }

        public void AddModeloToCart(string nombre, int veces = 1)
        {
            WaitForBeingVisible(_tablaModelos);
            for (int i = 0; i < veces; i++)
            {
                string before = CartLineOf(nombre);
                for (int attempt = 0; attempt < 3; attempt++)
                {
                    ClickWhenReady(AddButtonOf(nombre));
                    if (WaitUntil(() => CartLineOf(nombre) != before, 5)) break;
                }
            }
        }

        public void RemoveModeloFromCart(string nombre)
        {
            ClickWhenReady(RemoveButtonOf(nombre));
            WaitUntil(() => CartLineOf(nombre) == "", 5);
        }

        // Flujo 7.3: escribe la nueva cantidad de licencias en el campo numérico de la línea del carrito
        public void SetCantidadLicencias(string nombre, int cantidad)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                ClickWhenReady(QuantityInputOf(nombre));              // da el foco al campo
                var input = _driver.FindElement(QuantityInputOf(nombre));
                input.SendKeys(Keys.Control + "a");                   // selecciona lo que hubiera
                input.SendKeys(cantidad.ToString());                  // lo sustituye por la nueva cantidad
                input.SendKeys(Keys.Tab);                             // dispara el "change" de Blazor

                if (WaitUntil(() => CartLineOf(nombre) == $"{nombre} x {cantidad}", 5)) break;
            }
        }

        public void ClickBuyButton()
        {
            ClickWhenReady(_buyButton);
        }

        // ------------------------------------------------------------------
        // Comprobaciones
        // ------------------------------------------------------------------

        public bool CheckListOfModelos(List<string[]> expectedModelos)
        {
            WaitForBeingVisible(_tablaModelos);
            return CheckBodyTable(expectedModelos, _tablaModelos);
        }

        // Paso 2: la columna "Licencia" (4.ª columna de la tabla) del modelo indicado tiene ese texto
        public bool CheckLicenciaDeModelo(string nombre, string licenciaEsperada)
        {
            WaitForBeingVisible(_tablaModelos);
            bool ok = WaitUntil(() =>
                _driver.FindElements(By.CssSelector("#TablaModelos tbody tr")).Any(r =>
                {
                    var celdas = r.FindElements(By.TagName("td")).Select(c => Normalize(c.Text)).ToList();
                    return celdas.Count > 3 && celdas[0] == nombre && celdas[3] == licenciaEsperada;
                }), 10);

            if (!ok)
                _output.WriteLine($"Error: no se encontró el modelo '{nombre}' con la licencia '{licenciaEsperada}' en la tabla");
            return ok;
        }

        public bool CheckNoResultsMessage()
        {
            return WaitUntil(() =>
            {
                var els = _driver.FindElements(_noResultsMessage);
                return els.Any(e => e.Displayed && e.Text.Contains("No hay modelos disponibles"));
            }, 10);
        }

        public bool CheckBuyButtonEnabled(bool expected)
        {
            WaitForBeingVisible(_buyButton);
            return WaitUntil(() => _driver.FindElement(_buyButton).Enabled == expected, 5);
        }

        public bool CheckEmptyCart()
        {
            return WaitUntil(() =>
            {
                var els = _driver.FindElements(_emptyCartMessage);
                return els.Any(e => e.Displayed && e.Text.Contains("No has añadido ningún modelo"));
            }, 10);
        }

        // expectedLines: textos tal y como los pinta la página, p. ej. "Jarrón Decorativo Moderno x 2"
        public bool CheckCartLines(params string[] expectedLines)
        {
            bool ok = WaitUntil(() =>
            {
                var actual = _driver.FindElements(_cartLines).Select(e => Normalize(e.Text)).ToList();
                return actual.SequenceEqual(expectedLines);
            }, 10);

            if (!ok)
            {
                var actual = _driver.FindElements(_cartLines).Select(e => Normalize(e.Text));
                _output.WriteLine($"Error: \n \t expected cart:{string.Join(" | ", expectedLines)} \n \t actual cart:{string.Join(" | ", actual)}");
            }
            return ok;
        }

        public bool CheckCartTotal(decimal expectedTotal)
        {
            bool ok = WaitUntil(() =>
                TryParseAmount(_driver.FindElement(_cartTotal).Text, out var total) && total == expectedTotal, 10);

            if (!ok)
            {
                var texts = _driver.FindElements(_cartTotal).Select(e => e.Text);
                _output.WriteLine($"Error: \n \t expected total:{expectedTotal} \n \t actual total text:{string.Join(" ", texts)}");
            }
            return ok;
        }

        // Flujo 7.3: subtotal de la línea del carrito de ese modelo (precio unidad x cantidad de licencias)
        public bool CheckCartSubtotal(string nombre, decimal expectedSubtotal)
        {
            bool ok = WaitUntil(() =>
                TryParseAmount(_driver.FindElement(SubtotalOf(nombre)).Text, out var subtotal) && subtotal == expectedSubtotal, 10);

            if (!ok)
            {
                var texts = _driver.FindElements(SubtotalOf(nombre)).Select(e => e.Text);
                _output.WriteLine($"Error: \n \t expected subtotal de '{nombre}':{expectedSubtotal} \n \t actual subtotal text:{string.Join(" ", texts)}");
            }
            return ok;
        }

        // Flujo 7.4: el aviso nombra la licencia y el modelo afectados y habla de su caducidad
        public bool CheckAvisoLicencia(string licencia, string modelo)
        {
            bool ok = WaitUntil(() =>
            {
                var aviso = _driver.FindElement(_avisoLicencia);
                string texto = Normalize(aviso.Text);
                return aviso.Displayed && texto.Contains(licencia) && texto.Contains(modelo) && texto.Contains("expir");
            }, 10);

            if (!ok)
            {
                var textos = _driver.FindElements(_avisoLicencia).Select(e => Normalize(e.Text));
                _output.WriteLine($"Error: \n \t se esperaba un aviso de la licencia '{licencia}' del modelo '{modelo}' \n \t avisos mostrados:{string.Join(" | ", textos)}");
            }
            return ok;
        }

        // Flujo 7.4 (caso negativo): no se muestra ningún aviso de caducidad
        public bool CheckNoAvisoLicencia()
        {
            return WaitUntil(() => !_driver.FindElements(_avisoLicencia).Any(e => e.Displayed), 5);
        }
    }
}