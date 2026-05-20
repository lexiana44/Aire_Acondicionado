using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aire_Acondicionado
{
    public class AIRE
    {
        private string _Marca;
        private int _Frigorias;
        private bool _Split;
        private string _Pais;
        private bool _FrioSolo;
        private int _Temperatura;
        private bool _Encendido;

        public AIRE(string marca, int frigorias, bool split, string pais, bool frioSolo)
        {
            _Marca = marca;
            _Frigorias = frigorias;
            _Split = split;
            _Pais = pais.ToUpper();
            _FrioSolo = frioSolo;
            _Encendido = false;
            _Temperatura = ObtenerMinima();
        }

        public string MODELO
        {
            get
            {
                string marca = _Marca.Substring(0, 3).ToUpper();
                string pais = _Pais.Substring(0, 3).ToUpper();

                string tipoFrio;

                if (_FrioSolo)
                {
                    tipoFrio = "FS";
                }
                else
                {
                    tipoFrio = "FC";
                }

                string modelo = marca + _Frigorias + pais + tipoFrio;

                if (_Split)
                {
                    modelo = modelo + "/S";
                }

                return modelo;
            }
        }

        public int Temperatura
        {
            get { return _Temperatura; }
        }

        public bool Encendido
        {
            get { return _Encendido; }
        }

        public void POWER()
        {
            if (_Encendido)
            {
                _Encendido = false;
            }
            else
            {
                _Encendido = true;
            }
        }

        private int ObtenerMinima()
        {
            int minima = 18;

            if (_Split)
            {
                minima = minima - 1;
            }

            return minima;
        }

        private int ObtenerMaxima()
        {
            int maxima;

            if (_FrioSolo)
            {
                maxima = 24;
            }
            else
            {
                maxima = 30;
            }

            if (_Split)
            {
                maxima = maxima + 1;
            }

            return maxima;
        }

        public void SUBIR(int grados)
        {
            if (_Encendido == false)
            {
                Console.WriteLine("El equipo está apagado.");
                Console.ReadKey();
                return;
            }

            _Temperatura = _Temperatura + grados;

            if (_Temperatura > ObtenerMaxima())
            {
                _Temperatura = ObtenerMaxima();
            }
        }

        public void SUBIR()
        {
            if (_Encendido == false)
            {
                Console.WriteLine("El equipo está apagado.");
                Console.ReadKey();
                return;
            }

            _Temperatura = ObtenerMaxima();
        }

        public void BAJAR(int grados)
        {
            if (_Encendido == false)
            {
                Console.WriteLine("El equipo está apagado.");
                Console.ReadKey();
                return;
            }

            _Temperatura = _Temperatura - grados;

            if (_Temperatura < ObtenerMinima())
            {
                _Temperatura = ObtenerMinima();
            }
        }

        public void BAJAR()
        {
            if (_Encendido == false)
            {
                Console.WriteLine("El equipo está apagado.");
                Console.ReadKey();
                return;
            }

            _Temperatura = ObtenerMinima();
        }
    }
}
