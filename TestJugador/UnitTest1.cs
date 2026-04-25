using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Practica_6._2;

namespace TestJugador
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void CrearJugadorNombreCorrecto()
        {
            Jugador j = new Jugador("Ash");
            Assert.AreEqual("Ash", j.GetNombre());
        }

        [TestMethod]
        public void AnadirOroFunciona()
        {
            Jugador j = new Jugador("Ash");
            j.AnadirOro(50);
            Assert.AreEqual(50, j.GetOro());
        }

        [TestMethod]
        public void QuitarOroFunciona()
        {
            Jugador j = new Jugador("Ash");
            j.AnadirOro(50);
            j.QuitarOro(20);
            Assert.AreEqual(30, j.GetOro());
        }

        [TestMethod]
        public void NPCInicialEsFalse()
        {
            Jugador j = new Jugador("Ash");
            Assert.IsFalse(j.GetNpc());
        }

        [TestMethod]
        public void AsignarNPCFunciona()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            Assert.IsTrue(j.GetNpc());
        }

        [TestMethod]
        public void AsignarYDesasignarNPC()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            j.DesasignarNPC();
            Assert.IsFalse(j.GetNpc());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarOroMayorLanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.QuitarOro(10);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarResistenciaInvalida()
        {
            Jugador j = new Jugador("Ash");

            // bajar resistencia hasta provocar error
            for (int i = 0; i < 6; i++)
            {
                j.QuitarResistencia();
            }
        }

        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CambiarNombreNull()
        {
            Jugador j = new Jugador("Ash");
            j.CambiarNombre(null);
        }

        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CrearJugadorNombreNull()
        {
            Jugador j = new Jugador(null);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void AnadirResistenciaSiEsNPC()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            j.AnadirResistencia();
        }
    }
}
