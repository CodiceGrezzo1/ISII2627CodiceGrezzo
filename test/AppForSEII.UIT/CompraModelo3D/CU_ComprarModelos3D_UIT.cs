using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelo3D
{
    public class CU_ComprarModelos3D_UIT : UC_UIT
    {
        private readonly ListModelos3DForCompraModelo3D_PO _listPO;
        private readonly CreateCompraModelo3D_PO _createPO;
        private readonly DetailsCompraModelo3D_PO _detailsPO;

        private const string _userEmail = "peter@uclm.es";
        private const string _userPassword = "OtherPass12$";
        private const string _listUrl = "comprasmodelo3d/listmodelos3d";
        private const string _createUrl = "comprasmodelo3d/createcompra";
        private const string _detailUrl = "comprasmodelo3d/detailcompra";

        // Datos exactos de SeedData.cs (SeedModelos3D). La tabla se ordena por categoría y luego por nombre.
        private const string _soporteNombre = "Soporte para Auriculares Magsafe";
        private const string _soporteCategoria = "Accesorios";
        private const string _soporteFormato = "OBJ";

        private const string _jarronNombre = "Jarrón Decorativo Moderno";
        private const string _jarronCategoria = "Decoración";
        private const string _jarronFormato = "STL";
        private const decimal _jarronPrecio = 12.50m;

        private const string _dragonNombre = "Figura Dragón Articulado";
        private const string _dragonCategoria = "Juegos y Figuras";
        private const string _dragonFormato = "TresMF";
        private const decimal _dragonPrecio = 8.50m;

        private const string _engranajeNombre = "Engranaje de Recambio M3";
        private const string _engranajeCategoria = "Repuestos";
        private const string _engranajeFormato = "STL";
        private const decimal _engranajePrecio = 4.75m;

        // Datos del cliente para rellenar el formulario
        private const string _nombre = "Peter";
        private const string _apellidos = "Jackson";
        private const string _correo = "peter@uclm.es";
        private const string _direccion = "Calle Universidad 1, Albacete";
        private const string _descripcion = "Compra de prueba UIT";

        public CU_ComprarModelos3D_UIT(ITestOutputHelper output) : base(output)
        {
            _listPO = new ListModelos3DForCompraModelo3D_PO(_driver, _output);
            _createPO = new CreateCompraModelo3D_PO(_driver, _output);
            _detailsPO = new DetailsCompraModelo3D_PO(_driver, _output);
        }

        private void LoginAndGoToList()
        {
            Perform_login(_userEmail, _userPassword);
            _listPO.WaitForBeingVisible(By.LinkText(_userEmail));
            _driver.Navigate().GoToUrl(_URI + _listUrl);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_Precondicion_AccesoSinLogin_RedirigeALogin()
        {
            // Act
            _driver.Navigate().GoToUrl(_URI + _listUrl);

            // Assert
            _listPO.WaitForBeingVisible(By.Name("Input.Email"));
            Assert.Contains("Account/Login", _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_2_ListadoInicial_MuestraTodosCarritoVacioYBotonDeshabilitado()
        {
            // Arrange
            LoginAndGoToList();
            // Orden: categoría y después nombre. Se comprueban nombre, categoría y formato
            // (el precio depende de la cultura con la que el servidor formatea los decimales).
            var expected = new List<string[]>
            {
                new[] { _soporteNombre, _soporteCategoria, _soporteFormato },
                new[] { _jarronNombre, _jarronCategoria, _jarronFormato },
                new[] { _dragonNombre, _dragonCategoria, _dragonFormato },
                new[] { _engranajeNombre, _engranajeCategoria, _engranajeFormato }
            };

            // Assert
            Assert.True(_listPO.CheckListOfModelos(expected));
            Assert.True(_listPO.CheckEmptyCart());
            Assert.True(_listPO.CheckBuyButtonEnabled(false));
        }

        [Theory]
        [InlineData("Jarrón", "", _jarronNombre, _jarronCategoria, _jarronFormato)]
        [InlineData("", "Repuestos", _engranajeNombre, _engranajeCategoria, _engranajeFormato)]
        [InlineData("Dragón", "Juegos y Figuras", _dragonNombre, _dragonCategoria, _dragonFormato)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_3_FiltrarModelos_PorNombreYCategoria(
            string filtroNombre, string filtroCategoria,
            string nombreEsp, string categoriaEsp, string formatoEsp)
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.FilterModelos(filtroNombre, filtroCategoria);

            // Assert
            var expected = new List<string[]>
            {
                new[] { nombreEsp, categoriaEsp, formatoEsp }
            };
            Assert.True(_listPO.CheckListOfModelos(expected));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_FiltrarSinResultados_MuestraAviso()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.FilterModelos("ModeloInexistenteXYZ");

            // Assert
            Assert.True(_listPO.CheckNoResultsMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_AnadirMismoModeloDosVeces_IncrementaLicencias()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.AddModeloToCart(_jarronNombre, veces: 2);

            // Assert
            Assert.True(_listPO.CheckCartLines($"{_jarronNombre} x 2"));
            Assert.True(_listPO.CheckCartTotal(_jarronPrecio * 2));
            Assert.True(_listPO.CheckBuyButtonEnabled(true));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_6_AnadirYQuitarModelosDelCarrito()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.AddModeloToCart(_engranajeNombre);

            // Assert
            Assert.True(_listPO.CheckCartLines($"{_jarronNombre} x 1", $"{_engranajeNombre} x 1"));
            Assert.True(_listPO.CheckCartTotal(_jarronPrecio + _engranajePrecio));

            // Act: quitamos el jarrón
            _listPO.RemoveModeloFromCart(_jarronNombre);

            // Assert
            Assert.True(_listPO.CheckCartLines($"{_engranajeNombre} x 1"));
            Assert.True(_listPO.CheckCartTotal(_engranajePrecio));
            Assert.True(_listPO.CheckBuyButtonEnabled(true));

            // Act: quitamos el último modelo
            _listPO.RemoveModeloFromCart(_engranajeNombre);

            // Assert
            Assert.True(_listPO.CheckEmptyCart());
            Assert.True(_listPO.CheckBuyButtonEnabled(false));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_7_FormularioVacio_MuestraErrorYNoCreaLaCompra()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.ClickBuyButton();
            _createPO.WaitForBeingVisible(By.Id("confirmar"));
            string urlAntes = _driver.Url;

            // Act
            _createPO.PressConfirmarCompra();

            // Assert: sigue en el formulario (no navega a Detail) y se muestra algún error
            Assert.True(_createPO.CheckErrorIsShown());
            Assert.Equal(urlAntes, _driver.Url);
            Assert.Contains(_createUrl, _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_CorreoNoValido_MuestraErrorYNoCreaLaCompra()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.ClickBuyButton();
            _createPO.FillFormularioCompra(_nombre, _apellidos, "correo-no-valido", _direccion, _descripcion, "TarjetaCredito");

            // Act
            _createPO.PressConfirmarCompra();

            // Assert
            Assert.True(_createPO.CheckErrorIsShown());
            Assert.Contains(_createUrl, _driver.Url);
            _output.WriteLine($"Errores mostrados: {_createPO.GetErrorsText()}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_9_VolverDesdeElFormulario_ConservaCarritoYDatos()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.ClickBuyButton();
            _createPO.FillFormularioCompra(_nombre, _apellidos, _correo, _direccion, _descripcion, "Paypal");

            // Act
            _createPO.PressVolver();

            // Esperar a que la navegación complete antes de comprobar el listado.
            _listPO.WaitForBeingVisible(By.Id("comprar"));

            // Assert: el carrito sigue como estaba
            Assert.True(_listPO.CheckCartLines($"{_jarronNombre} x 1"));

            // Act: volvemos al formulario
            _listPO.ClickBuyButton();
            _createPO.WaitForBeingVisible(By.Id("confirmar"));

            // Assert: los datos ya escritos siguen en el formulario y el resumen es el mismo
            Assert.Equal(_nombre, _createPO.GetNombreValue());
            Assert.Equal(_correo, _createPO.GetCorreoValue());
            Assert.Equal(_direccion, _createPO.GetDireccionValue());
            Assert.True(_createPO.CheckResumenLines($"{_jarronNombre} x 1"));
        }

        // El caso de uso solo contempla tarjeta de crédito y PayPal (Bizum ya no se ofrece en el formulario)
        [Theory]
        [InlineData("TarjetaCredito", "tarjetaCredito")]
        [InlineData("Paypal", "paypal")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_FlujoBasico_CompraCompleta_MuestraDetalle(string metodoPagoSeleccionado, string metodoPagoEsperado)
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.AddModeloToCart(_dragonNombre, veces: 2);
            Assert.True(_listPO.CheckCartTotal(_jarronPrecio + _dragonPrecio * 2));
            _listPO.ClickBuyButton();

            // El resumen del formulario recoge lo que había en el carrito
            Assert.True(_createPO.CheckResumenLines($"{_jarronNombre} x 1", $"{_dragonNombre} x 2"));
            Assert.True(_createPO.CheckResumenTotal(_jarronPrecio + _dragonPrecio * 2));

            _createPO.FillFormularioCompra(_nombre, _apellidos, _correo, _direccion, _descripcion, metodoPagoSeleccionado);

            // Act
            _createPO.PressConfirmarCompra();

            // Esperar a que termine la navegación al detalle antes de validar el resultado.
            // Si no se llega, el mensaje del test incluye el error que muestra el formulario.
            try
            {
                _detailsPO.WaitForBeingVisible(By.XPath("//p[strong[contains(normalize-space(.),'Número de compra')]]"));
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail($"No se llegó al detalle de la compra. Errores en el formulario: {_createPO.GetErrorsText()}");
            }

            // Assert
            Assert.True(_detailsPO.CheckCompraDetails(_nombre, _apellidos, _correo, _direccion, metodoPagoEsperado),
                "Error: los datos de la compra no son los esperados");
            Assert.Contains(_detailUrl, _driver.Url);
        }
    }
}