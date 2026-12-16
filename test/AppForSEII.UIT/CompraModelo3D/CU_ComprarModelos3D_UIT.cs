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
        private const string _licenciaPersonal = "Licencia Personal";
        private const string _licenciaComercial = "Licencia Comercial";
        private const string _licenciaTemporal = "Licencia Temporal";   // caduca en menos de un mes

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

        private const string _temporalNombre = "Plantilla Navideña Temporal";
        private const string _temporalCategoria = "Temporal";
        private const string _temporalFormato = "STL";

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
                new[] { _engranajeNombre, _engranajeCategoria, _engranajeFormato },
                new[] { _temporalNombre, _temporalCategoria, _temporalFormato }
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

        // Paso 2 del caso de uso: la lista muestra la licencia de cada modelo
        [Theory]
        [InlineData(_soporteNombre, _licenciaPersonal)]
        [InlineData(_jarronNombre, _licenciaPersonal)]
        [InlineData(_dragonNombre, _licenciaComercial)]
        [InlineData(_engranajeNombre, _licenciaComercial)]
        [InlineData(_temporalNombre, _licenciaTemporal)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_11_ListadoMuestraLaLicenciaDeCadaModelo(string nombreModelo, string licenciaEsperada)
        {
            // Arrange
            LoginAndGoToList();

            // Assert
            Assert.True(_listPO.CheckLicenciaDeModelo(nombreModelo, licenciaEsperada));
        }

        // Flujo alternativo 7.3: cambiar la cantidad de licencias actualiza el subtotal de la línea y el total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_12_CambiarCantidadDeLicencias_ActualizaSubtotalYTotal()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.AddModeloToCart(_engranajeNombre);

            // Act
            _listPO.SetCantidadLicencias(_jarronNombre, 3);

            // Assert
            Assert.True(_listPO.CheckCartLines($"{_jarronNombre} x 3", $"{_engranajeNombre} x 1"));
            Assert.True(_listPO.CheckCartSubtotal(_jarronNombre, _jarronPrecio * 3));
            Assert.True(_listPO.CheckCartSubtotal(_engranajeNombre, _engranajePrecio));
            Assert.True(_listPO.CheckCartTotal(_jarronPrecio * 3 + _engranajePrecio));
        }

        // Paso 5: el formulario muestra los modelos seleccionados con categoría, licencia, formato, precio y subtotal
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_13_Formulario_MuestraLosModelosSeleccionados()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.SetCantidadLicencias(_jarronNombre, 2);

            // Act
            _listPO.ClickBuyButton();

            // Assert
            Assert.True(_createPO.CheckModeloSeleccionado(
                _jarronNombre, _jarronCategoria, _licenciaPersonal, _jarronFormato,
                cantidad: 2, precio: _jarronPrecio, subtotal: _jarronPrecio * 2));
        }

        // Pasos 5 y 6: solo se ofrece tarjeta de crédito y PayPal, y el botón se llama "Confirmar y pagar"
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_14_Formulario_MetodosDePagoYBotonConfirmarYPagar()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);

            // Act
            _listPO.ClickBuyButton();
            _createPO.WaitForBeingVisible(By.Id("confirmar"));

            // Assert
            var esperados = new List<string> { "TarjetaCredito", "Paypal" };
            Assert.True(esperados.SequenceEqual(_createPO.GetMetodoPagoValues(), StringComparer.OrdinalIgnoreCase));
            Assert.Equal("Confirmar y pagar", _createPO.GetConfirmarButtonText());
        }

        // Paso 7: el detalle de la compra muestra los modelos comprados, la descripción y el precio total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_15_DetalleDeLaCompra_MuestraModelosCompradosDescripcionYTotal()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.AddModeloToCart(_dragonNombre, veces: 2);
            _listPO.ClickBuyButton();
            _createPO.FillFormularioCompra(_nombre, _apellidos, _correo, _direccion, _descripcion, "Paypal");

            // Act
            _createPO.PressConfirmarCompra();
            try
            {
                _detailsPO.WaitForBeingVisible(By.XPath("//p[strong[contains(normalize-space(.),'Número de compra')]]"));
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail($"No se llegó al detalle de la compra. Errores en el formulario: {_createPO.GetErrorsText()}");
            }

            // Assert
            var esperados = new List<(string nombre, string categoria, string formato, int cantidad, decimal precio, decimal subtotal)>
            {
                (_jarronNombre, _jarronCategoria, _jarronFormato, 1, _jarronPrecio, _jarronPrecio),
                (_dragonNombre, _dragonCategoria, _dragonFormato, 2, _dragonPrecio, _dragonPrecio * 2)
            };
            Assert.True(_detailsPO.CheckModelosComprados(esperados));
            Assert.True(_detailsPO.CheckDescripcionYPrecioTotal(_descripcion, _jarronPrecio + _dragonPrecio * 2));
        }

        // Paso 1: el cliente selecciona "Comprar modelos 3D" en el menú principal
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_16_Paso1_SeleccionarComprarModelos3DEnElMenu_MuestraElListado()
        {
            // Arrange: iniciamos sesión y nos quedamos en la página de inicio
            Perform_login(_userEmail, _userPassword);
            _listPO.WaitForBeingVisible(By.LinkText(_userEmail));

            // Act
            _listPO.ClickMenuComprarModelos3D();

            // Assert
            Assert.Contains(_listUrl, _driver.Url);
            Assert.True(_listPO.CheckEmptyCart());
        }

        // Flujo alternativo 7.4: si una licencia expira en el próximo mes se informa al cliente (en la lista y en el formulario)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_17_Flujo7_4_LicenciaQueCaducaPronto_AvisaAlCliente()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.AddModeloToCart(_temporalNombre);

            // Assert: aviso en el carrito
            Assert.True(_listPO.CheckAvisoLicencia(_licenciaTemporal, _temporalNombre));

            // Act + Assert: el aviso también aparece al pasar al formulario de compra
            _listPO.ClickBuyButton();
            Assert.True(_createPO.CheckAvisoLicencia(_licenciaTemporal, _temporalNombre));
        }

        // Flujo alternativo 7.4 (caso negativo): una licencia que no caduca pronto no genera aviso
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_18_Flujo7_4_LicenciaQueNoCaducaPronto_NoMuestraAviso()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.AddModeloToCart(_jarronNombre);

            // Assert
            Assert.True(_listPO.CheckCartLines($"{_jarronNombre} x 1"));
            Assert.True(_listPO.CheckNoAvisoLicencia());
        }

        // Flujo alternativo 7.1: falta un dato obligatorio (nombre, apellidos o dirección): se notifica y se vuelve al paso 5
        [Theory]
        [InlineData("", _apellidos, _direccion)]
        [InlineData(_nombre, "", _direccion)]
        [InlineData(_nombre, _apellidos, "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_19_Flujo7_1_DatoObligatorioSinRellenar_MuestraErrorYSigueEnElFormulario(
            string nombre, string apellidos, string direccion)
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddModeloToCart(_jarronNombre);
            _listPO.ClickBuyButton();
            _createPO.FillFormularioCompra(nombre, apellidos, _correo, direccion, _descripcion, "TarjetaCredito");

            // Act
            _createPO.PressConfirmarCompra();

            // Assert
            Assert.True(_createPO.CheckErrorIsShown());
            Assert.Contains(_createUrl, _driver.Url);
        }
        
          [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_PRUEBA_FILTRAR()
        {
            // Arrange (igual que en cualquier test)
            LoginAndGoToList();

            //filtro por categoria
            _listPO.FilterModelos(categoria: "Decoración");
            //añado el modelo al carrito
            _listPO.AddModeloToCart(_jarronNombre);
           
           //filtro por nombre otro y lo añado al carrito
            _listPO.FilterModelos(_dragonNombre);
            _listPO.AddModeloToCart(_dragonNombre);
            
            //para volver para atras
            _listPO.ClickBuyButton();
            _createPO.PressVolver();

            //pulso comprarModelo3D
            _listPO.ClickMenuComprarModelos3D();
            
            Assert.Contains(_listUrl, _driver.Url);
            Assert.True(_listPO.CheckEmptyCart());
            //elimino el primer modelo3D
            
            _listPO.RemoveModeloFromCart(_jarronNombre);
            _listPO.ClickBuyButton();
            _createPO.FillFormularioCompra(_nombre, _apellidos, _correo, _direccion, _descripcion, "Paypal");

            // Act
            _createPO.PressConfirmarCompra();
            try
            {
                _detailsPO.WaitForBeingVisible(By.XPath("//p[strong[contains(normalize-space(.),'Número de compra')]]"));
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail($"No se llegó al detalle de la compra. Errores en el formulario: {_createPO.GetErrorsText()}");
            }

            // Assert
            var esperados = new List<(string nombre, string categoria, string formato, int cantidad, decimal precio, decimal subtotal)>
            {
                
                (_dragonNombre, _dragonCategoria, _dragonFormato, 1, _dragonPrecio, _dragonPrecio )
            };
            Assert.True(_detailsPO.CheckModelosComprados(esperados));
            Assert.True(_detailsPO.CheckDescripcionYPrecioTotal(_descripcion,  _dragonPrecio ));
        }
    }
    
}
