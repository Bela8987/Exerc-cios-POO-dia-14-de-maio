using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Celular
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Bateria { get; set; }

        public void Ligar()
        {
            if (Bateria > 0)
            {
                Console.WriteLine("Celular ligado.");
            }
            else
            {
                Console.WriteLine("Bateria descarregada.");
            }
        }

        public void Carregar()
        {
            Bateria = 100;
            Console.WriteLine("Celular carregado.");
        }

        public void MostrarStatus()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Bateria: {Bateria}%");
        }
    }
}