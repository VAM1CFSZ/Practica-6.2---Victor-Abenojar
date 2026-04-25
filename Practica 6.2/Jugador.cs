using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_6._2
{
    public class Jugador
    {
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        public Jugador()
        {
        }

       
        public Jugador(string nombreJugador)
        {
            if (nombreJugador == null)
                throw new NullReferenceException();

            nombre = nombreJugador;
            vida = 100;
            oro = 0;
            npc = false;
            resistencia = 50;
        }

      
        public string GetNombre()
        {
            return nombre;
        }

        public int GetVida()
        {
            return vida;
        }

        public double GetOro()
        {
            return oro;
        }

        public bool GetNpc()
        {
            return npc;
        }

        public int GetResistencia()
        {
            return resistencia;
        }

        
        public void CambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
                throw new NullReferenceException();

            nombre = nuevoNombre;
        }

        public void AnadirOro(double cantidad)
        {
            oro += cantidad;
        }

        public void QuitarOro(double cantidad)
        {
            if (cantidad > oro)
                throw new ArgumentOutOfRangeException();

            oro -= cantidad;
        }

        public void AsignarNPC()
        {
            npc = true;
        }

        public void DesasignarNPC()
        {
            npc = false;
        }

        public void AnadirResistencia()
        {
            if (npc)
                throw new Exception("Error de resistencia, este personaje es un npc");

            resistencia += 10;
        }

        public void QuitarResistencia()
        {
            if (resistencia <= 0)
                throw new ArgumentOutOfRangeException();

            resistencia -= 10;
        }
    }
}
