using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Carro
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int VelocidadeAtual { get; set; }

        public void Acelerar()
        {
            VelocidadeAtual += 10;
            Console.WriteLine("Carro acelerou.");
        }

        public void Frear()
        {
            if (VelocidadeAtual >= 10)
            {
                VelocidadeAtual -= 10;
            }
            else
            {
                VelocidadeAtual = 0;
            }

            Console.WriteLine("Carro freou.");
        }

        public void ExibirVelocidade()
        {
            Console.WriteLine($"Velocidade atual: {VelocidadeAtual} km/h");
        }
    }
}