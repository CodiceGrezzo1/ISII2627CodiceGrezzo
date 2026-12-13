using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargoImpresion {
    public class SeleccionarPiezas3D_PO : PageObject {

        private By _piezaNombreBy = By.Id("piezaNombre");
        private By _selectCategoriaBy = By.Id("selectCategoria");

        private By _showEncargoCartBy = By.Id("showEncargoCart");
        private By _searchPiezasBy = By.Id("searchPiezas");
        private By _encargarButtonBy = By.Id("Encargar");

        private By _tableOfPiezasBy = By.Id("TableOfPiezas");
        private By _numPiezasBy = By.Id("NumPiezasSeleccionadas");
        private By _noPiezasMessageBy = By.Id("NoPiezasMessage");
        private By _messageErrorBy = By.Id("MessageError");

        private IWebElement _piezaNombre() => _driver.FindElement(_piezaNombreBy);
        //esto es una forma abreviada de:
        // private IWebElement _piezaNombre() {return _driver.FindElement(By.Id("piezaNombre"));}

        private IWebElement _selectCategoria() => _driver.FindElement(_selectCategoriaBy);
        private IWebElement _showEncargoCartButton() => _driver.FindElement(_showEncargoCartBy);
        private IWebElement _searchPiezasButton() => _driver.FindElement(_searchPiezasBy);
        private IWebElement _encargarButton() => _driver.FindElement(_encargarButtonBy);


        public SeleccionarPiezas3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FilterPiezas(string nombreFilter, string categoriaSelected) {
            WaitForBeingVisible(_piezaNombreBy);

            _piezaNombre().Clear();
            _piezaNombre().SendKeys(nombreFilter);

            //si no se selecciona ninguna categoría, se muestran todas
            if (categoriaSelected == "") categoriaSelected = "Todas";

            //creamos el objeto SelectElement para manejar el desplegable
            SelectElement selectElement = new SelectElement(_selectCategoria());
            //seleccionamos la categoría por el texto que se ve en el desplegable
            selectElement.SelectByText(categoriaSelected);

            WaitForBeingClickable(_searchPiezasBy);
            _searchPiezasButton().Click();
            //esperamos 2 segundos a que se recargue la tabla, ya que hay que esperar a que responda la API
            System.Threading.Thread.Sleep(2000);
        }

        //[NUEVO] ya no se elige material: cada pieza se añade con su material por defecto (FA 2.1)
        public void SelectPiezas(List<string> nombresPiezas) {
            foreach (var nombre in nombresPiezas) {
                //guardamos el valor del contador antes de añadir la pieza
                string numAntes = _driver.FindElement(_numPiezasBy).Text;
                WaitForBeingClickable(By.Id($"piezaToAdd_{nombre}"));
                _driver.FindElement(By.Id($"piezaToAdd_{nombre}")).Click();
                //esperamos a que cambie el contador de piezas seleccionadas
                WaitForTextToBePresentInElement(_numPiezasBy, numAntes);
            }
        }

        public void EncargarPiezas() {
            WaitForBeingClickable(_encargarButtonBy);
            _encargarButton().Click();
        }

        public void ModifyEncargoCart(int piezaId) {
            By lineaBy = By.Id($"LineaSelected_{piezaId}");
            //solo abrimos el carrito si no está ya abierto, porque el botón lo abre y lo cierra
            if (_driver.FindElements(lineaBy).Count == 0) {
                WaitForBeingClickable(_showEncargoCartBy);
                _showEncargoCartButton().Click();
            }
            //guardamos el valor del contador antes de quitar la pieza
            string numAntes = _driver.FindElement(_numPiezasBy).Text;
            WaitForBeingClickable(lineaBy);
            //al pulsar sobre la línea del carrito, la pieza se quita del encargo
            _driver.FindElement(lineaBy).Click();
            //esperamos a que cambie el contador de piezas seleccionadas
            WaitForTextToBePresentInElement(_numPiezasBy, numAntes);
        }

        public bool CheckListOfPiezas(List<string[]> expectedPiezas) {
            //comparamos las filas de la tabla con las filas esperadas
            return CheckBodyTable(expectedPiezas, _tableOfPiezasBy);
        }

        //[NUEVO] FA 2.1: comprobamos el material por defecto que se muestra en la fila de una pieza
        public bool CheckMaterialPorDefecto(string nombrePieza, string expectedMaterial) {
            By filaBy = By.Id($"PiezaData_{nombrePieza}");
            WaitForBeingVisible(filaBy);
            //la columna Material es la cuarta de la fila (Nombre, Peso, Categoría, Material...)
            string material = _driver.FindElement(filaBy).FindElements(By.TagName("td"))[3].Text;
            return material == expectedMaterial;
        }

        //[NUEVO] FA 2.2: comprobamos que se avisa de que la pieza no tiene material disponible
        public bool CheckNoMaterial(int piezaId) {
            By noMaterialBy = By.Id($"NoMaterial_{piezaId}");
            WaitForBeingVisible(noMaterialBy);
            return _driver.FindElement(noMaterialBy).Text.Contains("Sin material disponible");
        }

        //[NUEVO] FA 2.2: devolvemos true si el botón Add de la pieza está deshabilitado
        public bool CheckAddDisabled(string nombrePieza) {
            By addBy = By.Id($"piezaToAdd_{nombrePieza}");
            WaitForBeingVisible(addBy);
            return !(_driver.FindElement(addBy).Enabled);
        }

        public bool CheckEncargarDisabled() {
            //devolvemos true si el botón está deshabilitado
            return !(_encargarButton().Enabled);
        }

        public bool CheckEncargoCart(string price) {
            //comprobamos que el botón del carrito muestra el precio esperado
            return _showEncargoCartButton().Text.Contains(price);
        }

        public bool CheckNumPiezasSeleccionadas(int expected) {
            //comprobamos que el contador muestra el número de piezas esperado
            WaitForBeingVisible(_numPiezasBy);
            return _driver.FindElement(_numPiezasBy).Text.Trim() == expected.ToString();
        }

        public bool CheckNoPiezasMessage() {
            //comprobamos que se muestra el aviso de que no hay piezas
            WaitForBeingVisible(_noPiezasMessageBy);
            return _driver.FindElement(_noPiezasMessageBy).Displayed;
        }

        public string GetMessageError() {
            //esperamos a que aparezca el mensaje de error y devolvemos su texto
            WaitForBeingVisible(_messageErrorBy);
            string actualMessage = _driver.FindElement(_messageErrorBy).Text;
            return actualMessage;
        }

    }
}