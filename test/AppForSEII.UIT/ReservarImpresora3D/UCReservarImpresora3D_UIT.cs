using System;
using System.Collections.Generic;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresora3D
{
    public class UCReservarImpresora3D_UIT : UC_UIT
    {
        private readonly ListImpresorasParaReservar_PO listImpresoras;
        private readonly CreateReserva_PO createReserva;
        private readonly DetailReserva_PO detailReserva;

        public UCReservarImpresora3D_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listImpresoras = new ListImpresorasParaReservar_PO(_driver, _output);
            createReserva = new CreateReserva_PO(_driver, _output);
            detailReserva = new DetailReserva_PO(_driver, _output);
        }

        // Impresoras sembradas por la API (nombre, modelo, tipo, descripción, precio kWh, precio de reserva)
        private static readonly string[] Anycubic = { "Anycubic Photon Mono X", "Photon Mono X", "Resina",
            "Impresora de resina de gran formato y alta velocidad de impresión.", "0.20 €", "20.75 €" };
        private static readonly string[] Creality = { "Creality Ender 3 V2", "Ender 3 V2", "Filamento",
            "Impresora de filamento ideal para prototipado rápido y principiantes.", "0.15 €", "10.50 €" };
        private static readonly string[] Elegoo = { "Elegoo Mars 3 Pro", "Mars 3 Pro", "Resina",
            "Impresora de resina de alta precisión, perfecta para miniaturas.", "0.12 €", "15.00 €" };
        private static readonly string[] Prusa = { "Prusa i3 MK3S+", "i3 MK3S+", "Filamento",
            "Impresora FDM de grado profesional, muy fiable y robusta.", "0.18 €", "25.00 €" };

        private const string clienteNombre = "Elena";
        private const string clienteApellidos = "Navarro Martínez";
        private const string clienteDireccion = "Calle Mayor 1, Albacete";

        private void Precondition_perform_login()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        // Paso 1: login (precondición) y entrada en "Reservar impresora 3D"
        private void InitialStepsForReservarImpresoras_UIT()
        {
            Precondition_perform_login();
            listImpresoras.OpenFromMenu();
        }

        // Pasos 3 y 4: añade las impresoras al carrito y pulsa "Reservar impresoras"
        private void SelectAndPressReservar(params string[] nombres)
        {
            listImpresoras.AddImpresoras(new List<string>(nombres));
            listImpresoras.PressReservarImpresoras();
        }

        // ---------- Precondición ----------

        [Theory]
        [InlineData("reservas/listimpresorasparareservar")]
        [InlineData("reservas/createreserva")]
        [InlineData("reservas/detailreserva?ReservaID=1")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_1_2_3_Precondition_LoginRequired(string relativeUrl)
        {
            // Arrange

            // Act
            listImpresoras.OpenDirectly(_URI + relativeUrl);

            // Assert
            Assert.True(listImpresoras.CheckRedirectedToLogin(),
                $"Sin iniciar sesión, '{relativeUrl}' debería redirigir al login");
        }

        // ---------- Flujo básico ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_4_BF_Step2_ListAllImpresoras()
        {
            // Arrange
            var expectedImpresoras = new List<string[]> { Anycubic, Creality, Elegoo, Prusa };

            // Act
            InitialStepsForReservarImpresoras_UIT();

            // Assert
            Assert.True(listImpresoras.CheckListOfImpresoras(expectedImpresoras),
                "La lista inicial no muestra las impresoras con todos sus datos");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_5_BF_Step3_AddImpresorasToCart()
        {
            // Arrange
            var expectedCart = new List<string[]>
            {
                new string[] { Creality[0], Creality[1], Creality[2], "UnaHora", "10.50 €" },
                new string[] { Elegoo[0], Elegoo[1], Elegoo[2], "UnaHora", "15.00 €" },
            };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.AddImpresoras(new List<string> { Creality[0], Elegoo[0] });

            // Assert
            Assert.True(listImpresoras.CheckCartSummary("Carrito (2) - 25.50 €"),
                "El total del carrito no se ha actualizado");
            Assert.True(listImpresoras.CheckCartTable(expectedCart),
                "El carrito no tiene las impresoras con una hora por defecto");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_6_BF_Step5_ShowSelectedImpresorasAndTotal()
        {
            // Arrange
            var expectedResumen = new List<string[]> { Creality, Elegoo };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0], Elegoo[0]);

            // Assert
            Assert.True(createReserva.CheckResumen(expectedResumen),
                "El resumen no muestra las impresoras seleccionadas");
            Assert.True(createReserva.CheckPrecioTotal("25.50 €"), "El precio total no coincide");
        }

        [Theory]
        [InlineData("Tarjeta de crédito", "TarjetaCredito")]
        [InlineData("PayPal", "PayPal")]
        [InlineData("Bizum", "Bizum")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_7_8_9_BF_ReservarImpresoras(string metodoPago, string metodoPagoEnDetalle)
        {
            // Arrange
            var expectedLineas = new List<string[]>
            {
                new string[] { Creality[0], Creality[1], Creality[2], Creality[3], "UnaHora", Creality[4], Creality[5], "10.50 €" },
                new string[] { Elegoo[0], Elegoo[1], Elegoo[2], Elegoo[3], "UnaHora", Elegoo[4], Elegoo[5], "15.00 €" },
            };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0], Elegoo[0]);
            createReserva.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, metodoPago);
            createReserva.PressConfirmarReserva();
            createReserva.PressAceptar();

            // Assert
            Assert.True(detailReserva.CheckDatosReserva(clienteNombre, clienteApellidos, clienteDireccion, metodoPagoEnDetalle),
                "Los datos del cliente de la reserva no coinciden");
            Assert.True(detailReserva.CheckLineas(expectedLineas), "Las impresoras reservadas no coinciden");
            Assert.True(detailReserva.CheckPrecioTotal("25.50 €"), "El precio total no coincide");
        }

        // ---------- Flujo alternativo 2.2: filtros ----------

        public static IEnumerable<object[]> TestCasesFor_UC2_10_11_12_13_AF2_2_filtering()
        {
            var allTests = new List<object[]>
            {
                new object[] { "Prusa", "Todos", new List<string[]> { Prusa } },
                new object[] { "", "Resina", new List<string[]> { Anycubic, Elegoo } },
                new object[] { "", "Filamento", new List<string[]> { Creality, Prusa } },
                new object[] { "Creality", "Filamento", new List<string[]> { Creality } },
            };
            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_10_11_12_13_AF2_2_filtering))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_10_11_12_13_AF2_2_filteringbyNameandType(string filterName, string filterType,
            List<string[]> expectedImpresoras)
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.FilterImpresoras(filterName, filterType);

            // Assert
            Assert.True(listImpresoras.CheckListOfImpresoras(expectedImpresoras),
                $"Las impresoras filtradas por '{filterName}' / '{filterType}' no coinciden");
        }

        // ---------- Flujo alternativo 2.1: sin impresoras ----------

        [Theory]
        [InlineData("zzz", "Todos")]
        [InlineData("", "Polímero")]
        [InlineData("Prusa", "Resina")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_14_15_16_AF2_1_NoImpresorasFound(string filterName, string filterType)
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.FilterImpresoras(filterName, filterType);

            // Assert
            Assert.True(listImpresoras.CheckNoImpresorasMessage("No se han encontrado impresoras disponibles."),
                $"No se muestra el aviso con el filtro '{filterName}' / '{filterType}'");
        }

        // ---------- Flujo alternativo 5: carrito vacío ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_17_AF5_ReservarButtonNotAvailable_NothingSelected()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();

            // Assert
            Assert.True(listImpresoras.CheckReservarImpresorasDisabled(),
                "Sin impresoras seleccionadas, el botón Reservar impresoras debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_18_AF5_ReservarButtonNotAvailable_AfterRemoving()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.AddImpresora(Creality[0]);
            listImpresoras.RemoveImpresoraFromCart(Creality[0]);

            // Assert
            Assert.True(listImpresoras.CheckReservarImpresorasDisabled(),
                "Tras quitar la impresora, el botón Reservar impresoras debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_19_AF5_FormWithoutImpresoras()
        {
            // Arrange

            // Act
            Precondition_perform_login();
            listImpresoras.WaitForBeingClickable(By.Id("ReservarImpresora"));
            listImpresoras.OpenDirectly(_URI + "reservas/createreserva");

            // Assert
            Assert.True(createReserva.CheckNoSeleccionMessage("No hay impresoras seleccionadas."),
                "El formulario no avisa de que no hay impresoras seleccionadas");
        }

        // ---------- Flujo alternativo 7.1: datos obligatorios ----------

        [Theory]
        [InlineData("", clienteApellidos, clienteDireccion, "NombreCliente", "Por favor, indica tu nombre")]
        [InlineData(clienteNombre, "", clienteDireccion, "ApellidosCliente", "Por favor, indica tus apellidos")]
        [InlineData(clienteNombre, clienteApellidos, "", "DireccionFacturacion", "Por favor, indica tu dirección de facturación")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_20_21_22_AF7_1_MandatoryDataNotProvided(string nombre, string apellidos, string direccion,
            string errorDelCliente, string errorDeLaApi)
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0]);
            createReserva.FillInReservaInfo(nombre, apellidos, direccion, "Tarjeta de crédito");
            createReserva.PressConfirmarReserva();

            // Assert
            Assert.True(createReserva.CheckValidationError(errorDelCliente, errorDeLaApi),
                $"No se avisa del dato obligatorio que falta ('{errorDeLaApi}')");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_23_AF7_1_DataAndCartKeptAfterError()
        {
            // Arrange
            var expectedResumen = new List<string[]> { Creality };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0]);
            createReserva.FillInReservaInfo(clienteNombre, clienteApellidos, "", "Tarjeta de crédito");
            createReserva.PressConfirmarReserva();

            // Assert
            Assert.True(createReserva.CheckValidationError("DireccionFacturacion", "Por favor, indica tu dirección de facturación"),
                "No se avisa de la dirección que falta");
            Assert.True(createReserva.CheckFormValues(clienteNombre, clienteApellidos, ""),
                "Los datos escritos no se han conservado");
            Assert.True(createReserva.CheckResumen(expectedResumen), "Las impresoras seleccionadas no se han conservado");
        }

        // ---------- Flujo alternativo 7.2: modificar impresoras ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_24_AF7_2_ModifyImpresoras_CartKept()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0], Elegoo[0]);
            createReserva.PressModificarImpresoras();

            // Assert
            Assert.True(listImpresoras.CheckCartSummary("Carrito (2) - 25.50 €"),
                "El carrito no conserva las impresoras seleccionadas");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_25_AF7_2_ModifyImpresoras_RemoveOne()
        {
            // Arrange
            var expectedResumen = new List<string[]> { Creality };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0], Elegoo[0]);
            createReserva.PressModificarImpresoras();
            listImpresoras.RemoveImpresoraFromCart(Elegoo[0]);
            listImpresoras.PressReservarImpresoras();

            // Assert
            Assert.True(createReserva.CheckResumen(expectedResumen), "El resumen debería tener solo una impresora");
            Assert.True(createReserva.CheckPrecioTotal("10.50 €"), "El precio total no se ha actualizado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_26_AF7_2_ModifyImpresoras_FormDataKept()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0]);
            createReserva.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "Tarjeta de crédito");
            createReserva.PressModificarImpresoras();
            listImpresoras.PressReservarImpresoras();

            // Assert
            Assert.True(createReserva.CheckFormValues(clienteNombre, clienteApellidos, clienteDireccion),
                "Los datos del formulario se han perdido al modificar las impresoras");
        }

        // ---------- Flujo alternativo 7.3: tiempo de reserva ----------

        [Theory]
        [InlineData("1 hora", "10.50 €")]
        [InlineData("2 horas", "21.00 €")]
        [InlineData("3 horas", "31.50 €")]
        [InlineData("4 horas", "42.00 €")]
        [InlineData("5 horas", "52.50 €")]
        [InlineData("1 día", "252.00 €")]
        [InlineData("2 días", "504.00 €")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_27_to_33_AF7_3_ChangeReservationTime(string tiempo, string importeEsperado)
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0]);
            createReserva.ChangeTiempo(Creality[0], tiempo);

            // Assert
            Assert.True(createReserva.CheckSubtotal(Creality[0], importeEsperado),
                $"El subtotal no se ha actualizado con '{tiempo}'");
            Assert.True(createReserva.CheckPrecioTotal(importeEsperado),
                $"El precio total no se ha actualizado con '{tiempo}'");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_34_AF7_3_TwoImpresorasDifferentTimes()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Creality[0], Elegoo[0]);
            createReserva.ChangeTiempo(Creality[0], "3 horas");
            createReserva.ChangeTiempo(Elegoo[0], "2 días");

            // Assert
            // 10.50 x 3 horas = 31.50, 15.00 x 48 horas = 720.00
            Assert.True(createReserva.CheckSubtotal(Creality[0], "31.50 €"), "Subtotal de la primera impresora");
            Assert.True(createReserva.CheckSubtotal(Elegoo[0], "720.00 €"), "Subtotal de la segunda impresora");
            Assert.True(createReserva.CheckPrecioTotal("751.50 €"), "Precio total");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_35_AF7_3_ReservationWithModifiedTime()
        {
            // Arrange
            var expectedLineas = new List<string[]>
            {
                new string[] { Prusa[0], Prusa[1], Prusa[2], Prusa[3], "DosHoras", Prusa[4], Prusa[5], "50.00 €" },
            };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            SelectAndPressReservar(Prusa[0]);
            createReserva.ChangeTiempo(Prusa[0], "2 horas");
            createReserva.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "Tarjeta de crédito");
            createReserva.PressConfirmarReserva();
            createReserva.PressAceptar();

            // Assert
            Assert.True(detailReserva.CheckLineas(expectedLineas), "La reserva no refleja el tiempo elegido");
            Assert.True(detailReserva.CheckPrecioTotal("50.00 €"), "El precio total no coincide");
        }

        // ---------- Flujo alternativo 2.1: base de datos sin impresoras (ejecución manual) ----------

        [Fact(Skip = "Manual: ejecutar antes 'DELETE FROM ReservasImpresora; DELETE FROM Impresoras3D;' en la BBDD local, sin reiniciar la API")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_36_AF2_1_NoImpresorasEnBBDD()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();

            // Assert
            Assert.True(listImpresoras.CheckNoImpresorasMessage("No se han encontrado impresoras disponibles."),
                "No se muestra el aviso con la base de datos sin impresoras");
        }
















        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void examenSprint3()
        {
            // Arrange
            var expectedLineas = new List<string[]>
            {
                new string[] { Creality[0], Creality[1], Creality[2], Creality[3], "UnaHora", Creality[4], Creality[5], "10.50 €" },
            };

            // Act
            InitialStepsForReservarImpresoras_UIT(); 

            listImpresoras.FilterImpresoras(Elegoo[0], "Todos");
            listImpresoras.CheckListOfImpresoras(new List<string[]> { Elegoo });
            listImpresoras.AddImpresora(Elegoo[0]);
            listImpresoras.FilterImpresoras("", "Filamento");
            listImpresoras.CheckListOfImpresoras(new List<string[]> { Creality, Prusa });
            listImpresoras.AddImpresora(Creality[0]);
            listImpresoras.PressReservarImpresoras();

            createReserva.PressModificarImpresoras();

            listImpresoras.RemoveImpresoraFromCart(Elegoo[0]);
            listImpresoras.PressReservarImpresoras();

            createReserva.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "Bizum");
            createReserva.PressConfirmarReserva();
            createReserva.PressAceptar();

            //assert
            Assert.True(detailReserva.CheckDatosReserva(clienteNombre, clienteApellidos, clienteDireccion, "Bizum"));
            Assert.True(detailReserva.CheckLineas(expectedLineas));
            Assert.True(detailReserva.CheckPrecioTotal("10.50 €"));

        }










    }
} 