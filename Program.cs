

using Aire_Acondicionado;
using System;

namespace AireAcondicionado
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");
            Console.WriteLine("   INGRESO DE DATOS - NUEVO EQUIPO");
            Console.WriteLine("");

            Console.Write(" Ingrese la Marca: ");
            string marca = Console.ReadLine();

            Console.Write(" Ingrese las Frigorías: ");
            int frigorias = int.Parse(Console.ReadLine());

            Console.Write(" ¿Es un equipo Split? (S/N): ");
            string respuestaSplit = Console.ReadLine().ToUpper();

            bool split;

            if (respuestaSplit == "S")
            {
                split = true;
            }
            else
            {
                split = false;
            }

            Console.Write(" Ingrese el País de fabricación: ");
            string pais = Console.ReadLine();

            Console.Write(" ¿Es un equipo de Frío Solo? (S/N - 'N' significa Frío/Calor): ");
            string respuestaFrio = Console.ReadLine().ToUpper();

            bool frioSolo;

            if (respuestaFrio == "S")
            {
                frioSolo = true;
            }
            else
            {
                frioSolo = false;
            }

            Console.WriteLine("");
            Console.WriteLine(" Procesando datos y creando objeto...");
            Console.WriteLine(" ¡Equipo inicializado con éxito!");
            Console.WriteLine(" Presione cualquier tecla para abrir el Control Remoto...");
            Console.ReadKey();

            AIRE aire = new AIRE(marca, frigorias, split, pais, frioSolo);

            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("");
                Console.WriteLine(" MODELO EQUIPO: " + aire.MODELO);

                if (aire.Encendido)
                {
                    Console.WriteLine(" PANTALLA DIGITAL: [ ON ] | Temp: " + aire.Temperatura + "°C");
                }
                else
                {
                    Console.WriteLine(" PANTALLA DIGITAL:       | Temp: " + aire.Temperatura + "°C");
                }

                Console.WriteLine("");
                Console.WriteLine(" [1] Presionar Botón POWER");
                Console.WriteLine(" [2] Presionar Botón TEMP + (Sube 1 grado con parámetro)");
                Console.WriteLine(" [3] Presionar Botón TEMP - (Baja 1 grado con parámetro)");
                Console.WriteLine(" [4] Presionar Botón TEMP MAX (Ir al máximo sin parámetro)");
                Console.WriteLine(" [5] Presionar Botón TEMP MIN (Ir al mínimo sin parámetro)");
                Console.WriteLine(" [0] Salir del simulador");
                Console.WriteLine("");
                Console.Write(" Seleccione una opción del control: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        aire.POWER();
                        break;

                    case 2:
                        aire.SUBIR(1);
                        break;

                    case 3:
                        aire.BAJAR(1);
                        break;

                    case 4:
                        aire.SUBIR();
                        break;

                    case 5:
                        aire.BAJAR();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del simulador...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}