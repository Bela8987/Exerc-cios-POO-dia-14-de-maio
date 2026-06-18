using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Animal
    {
        public string Nome { get; set; }
        public string Especie { get; set; }

        public void EmitirSom()
        {
            if (Especie == "Cachorro")
            {
                Console.WriteLine("Au Au");
            }
            else if (Especie == "Gato")
            {
                Console.WriteLine("Miau");
            }
            else
            {
                Console.WriteLine("Som desconhecido.");
            }
        }
    }
}