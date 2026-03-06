using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Parcial1Programacion1G2;

namespace Parcial1Programacion1G2
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Vehículo:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
        }

        public virtual void Encender()
        {
            Console.WriteLine("El vehículo se está encendiendo...");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SISTEMA DE VEHICULOS - PARCIAL   ");
            Console.WriteLine("====================================");
            Console.WriteLine();

            // Crear una lista de tipo Vehiculo
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            // Crear al menos DOS objetos de clases hijas
            Carro miCarro = new Carro("Toyota", "Corolla", 2020, 4);
            Moto miMoto = new Moto("Honda", "CBR", 2019, 600);

            // Agregar los objetos a la lista
            vehiculos.Add(miCarro);
            vehiculos.Add(miMoto);

            // Recorrer la lista usando foreach
            foreach (var v in vehiculos)
            {
                // Llamar a los métodos
                v.MostrarInformacion();
                v.Encender();
                Console.WriteLine();
            }


            Console.WriteLine();
            Console.WriteLine("Programa finalizado.");
            Console.ReadLine();
        }
    }
}


