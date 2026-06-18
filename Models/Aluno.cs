using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Aluno
    {
        public string Nome { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }

        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }

        public void VerificarAprovacao()
        {
            double media = CalcularMedia();

            Console.WriteLine($"Média: {media}");

            if (media >= 7)
            {
                Console.WriteLine("Aluno aprovado.");
            }
            else
            {
                Console.WriteLine("Aluno reprovado.");
            }
        }
    }
}