using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MaquinaCafe;

namespace MaquinaCafe.Tests
{
    [TestClass]
    public class MaquinaDeCafeTests
    {
        private Cafetera cafetera;
        private Vaso vasosPequeno;
        private Vaso vasosMediano;
        private Vaso vasosGrande;
        private Azucarero azucarero;
        private MaquinaDeCafe maquinaDeCafe;

        [TestInitialize]
        public void SetUp()
        {
            cafetera = new Cafetera(50);
            vasosPequeno = new Vaso(5, 10);
            vasosMediano = new Vaso(5, 20);
            vasosGrande = new Vaso(5, 30);
            azucarero = new Azucarero(20);

            maquinaDeCafe = new MaquinaDeCafe();

            maquinaDeCafe.Cafetera = cafetera;
            maquinaDeCafe.VasosPequeno = vasosPequeno;
            maquinaDeCafe.VasosMediano = vasosMediano;
            maquinaDeCafe.VasosGrande = vasosGrande;
            maquinaDeCafe.Azucarero = azucarero;
        }

        [TestMethod]
        public void DeberiaDevolverUnVasoPequeno()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            Assert.AreEqual(maquinaDeCafe.VasosPequeno, vaso);
        }

        [TestMethod]
        public void DeberiaDevolverUnVasoMediano()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("mediano");

            Assert.AreEqual(maquinaDeCafe.VasosMediano, vaso);
        }

        [TestMethod]
        public void DeberiaDevolverUnVasoGrande()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("grande");

            Assert.AreEqual(maquinaDeCafe.VasosGrande, vaso);
        }

        [TestMethod]
        public void DeberiaDevolverNoHayVasos()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            string resultado = maquinaDeCafe.GetVasoDeCafe(vaso, 10, 2);

            Assert.AreEqual("No hay Vasos", resultado);
        }

        [TestMethod]
        public void DeberiaDevolverNoHayCafe()
        {
            cafetera = new Cafetera(5);
            maquinaDeCafe.Cafetera = cafetera;

            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            string resultado = maquinaDeCafe.GetVasoDeCafe(vaso, 1, 2);

            Assert.AreEqual("No hay Cafe", resultado);
        }

        [TestMethod]
        public void DeberiaDevolverNoHayAzucar()
        {
            azucarero = new Azucarero(2);
            maquinaDeCafe.Azucarero = azucarero;

            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            string resultado = maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

            Assert.AreEqual("No hay Azucar", resultado);
        }

        [TestMethod]
        public void DeberiaRestarCafe()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.Cafetera.CantidadCafe;

            Assert.AreEqual(40, resultado);
        }

        [TestMethod]
        public void DeberiaRestarVaso()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.VasosPequeno.CantidadVasos;

            Assert.AreEqual(4, resultado);
        }

        [TestMethod]
        public void DeberiaRestarAzucar()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.Azucarero.CantidadAzucar;

            Assert.AreEqual(17, resultado);
        }

        [TestMethod]
        public void DeberiaDevolverFelicitaciones()
        {
            Vaso vaso = maquinaDeCafe.GetTipoDeVaso("pequeno");

            string resultado = maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

            Assert.AreEqual("Felicitaciones", resultado);
        }

        [TestMethod]
        public void DeberiaDevolverNullParaTipoDeVasoDesconocidoONulo()
        {
            Assert.IsNull(maquinaDeCafe.GetTipoDeVaso("gigante"));
            Assert.IsNull(maquinaDeCafe.GetTipoDeVaso(null!));
            Assert.IsNull(maquinaDeCafe.GetTipoDeVaso("   "));
        }

        [TestMethod]
        public void DeberiaIgnorarMayusculasYEspaciosEnTipoDeVaso()
        {
            Assert.AreEqual(vasosGrande, maquinaDeCafe.GetTipoDeVaso("  GRANDE "));
            Assert.AreEqual(vasosPequeno, maquinaDeCafe.GetTipoDeVaso("pequeño"));
        }

        [TestMethod]
        public void DeberiaDevolverNoHayVasosSiElVasoEsNulo()
        {
            Assert.AreEqual("No hay Vasos", maquinaDeCafe.GetVasoDeCafe(null, 1, 0));
        }

        [TestMethod]
        public void DeberiaRechazarCantidadesInvalidasSinModificarInventario()
        {
            Assert.AreEqual("Cantidad invalida", maquinaDeCafe.GetVasoDeCafe(vasosPequeno, 0, 1));
            Assert.AreEqual("Cantidad invalida", maquinaDeCafe.GetVasoDeCafe(vasosPequeno, -1, 1));
            Assert.AreEqual("Cantidad invalida", maquinaDeCafe.GetVasoDeCafe(vasosPequeno, 1, -5));
            Assert.AreEqual(50, cafetera.CantidadCafe);
            Assert.AreEqual(5, vasosPequeno.CantidadVasos);
            Assert.AreEqual(20, azucarero.CantidadAzucar);
        }

        [TestMethod]
        public void DeberiaPermitirServirSinAzucar()
        {
            Assert.AreEqual("Felicitaciones", maquinaDeCafe.GetVasoDeCafe(vasosPequeno, 1, 0));
            Assert.AreEqual(20, azucarero.CantidadAzucar);
        }

        [TestMethod]
        public void NoDeberiaModificarInventarioSiFaltaAlgunInsumo()
        {
            azucarero = new Azucarero(1);
            maquinaDeCafe.Azucarero = azucarero;

            maquinaDeCafe.GetVasoDeCafe(vasosPequeno, 1, 3);

            Assert.AreEqual(5, vasosPequeno.CantidadVasos);
            Assert.AreEqual(50, cafetera.CantidadCafe);
            Assert.AreEqual(1, azucarero.CantidadAzucar);
        }

        [TestMethod]
        public void DeberiaAceptarExactamenteElCafeDisponible()
        {
            cafetera = new Cafetera(10);
            maquinaDeCafe.Cafetera = cafetera;

            Assert.AreEqual("Felicitaciones", maquinaDeCafe.GetVasoDeCafe(vasosPequeno, 1, 0));
            Assert.AreEqual(0, cafetera.CantidadCafe);
        }
    }
}