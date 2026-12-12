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

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_1_BF_ReservarImpresoras()
        {
            // Arrange
            var expectedLineas = new List<string[]>
            {
                new string[] { Creality[0], Creality[1], Creality[2], Creality[3], "UnaHora", Creality[4], Creality[5], "10.50 €" },
                new string[] { Elegoo[0], Elegoo[1], Elegoo[2], Elegoo[3], "UnaHora", Elegoo[4], Elegoo[5], "15.00 €" },
            };

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.AddImpresoras(new List<string> { Creality[0], Elegoo[0] });
            listImpresoras.PressReservarImpresoras();
            createReserva.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "Tarjeta de crédito");
            createReserva.PressConfirmarReserva();
            createReserva.PressAceptar();

            // Assert
            Assert.True(detailReserva.CheckDatosReserva(clienteNombre, clienteApellidos, clienteDireccion, "TarjetaCredito"),
                "Los datos del cliente de la reserva no coinciden");
            Assert.True(detailReserva.CheckLineas(expectedLineas), "Las impresoras reservadas no coinciden");
            Assert.True(detailReserva.CheckPrecioTotal("25.50 €"), "El precio total no coincide");
        }

        public static IEnumerable<object[]> TestCasesFor_UC2_2_3_4_AF2_2_filtering()
        {
            var allTests = new List<object[]>
            {
                new object[] { "Prusa", "Todos", new List<string[]> { Prusa } },
                new object[] { "", "Resina", new List<string[]> { Anycubic, Elegoo } },
                new object[] { "Creality", "Filamento", new List<string[]> { Creality } },
            };
            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_2_3_4_AF2_2_filtering))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_2_3_4_AF2_2_filteringbyNameandType(string filterName, string filterType,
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

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_5_AF2_1_NoImpresorasFound()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.FilterImpresoras("zzz", "Todos");

            // Assert
            Assert.True(listImpresoras.CheckNoImpresorasMessage("No se han encontrado impresoras disponibles."),
                "No se muestra el aviso de que no hay impresoras");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_6_AF5_ReservarButtonNotAvailable()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.AddImpresora(Creality[0]);
            listImpresoras.RemoveImpresoraFromCart(Creality[0]);

            // Assert
            Assert.True(listImpresoras.CheckReservarImpresorasDisabled(),
                "El botón Reservar impresoras debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_7_AF7_2_ModifySelectedImpresoras()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.AddImpresoras(new List<string> { Creality[0], Elegoo[0] });
            listImpresoras.PressReservarImpresoras();
            createReserva.PressModificarImpresoras();

            // Assert
            Assert.True(listImpresoras.CheckCartSummary("Carrito (2) - 25.50 €"),
                "El carrito no conserva las impresoras seleccionadas");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_8_AF7_3_ChangeReservationTime()
        {
            // Arrange

            // Act
            InitialStepsForReservarImpresoras_UIT();
            listImpresoras.AddImpresora(Creality[0]);
            listImpresoras.PressReservarImpresoras();
            createReserva.ChangeTiempo(Creality[0], "3 horas");

            // Assert
            Assert.True(createReserva.CheckPrecioTotal("31.50 €"),
                "El precio total no se ha actualizado con el nuevo tiempo");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_9_Precondition_LoginRequired()
        {
            // Arrange

            // Act
            listImpresoras.OpenDirectly(_URI);

            // Assert
            Assert.True(listImpresoras.CheckRedirectedToLogin(),
                "Sin iniciar sesión debería redirigir al login");
        }
    }
}