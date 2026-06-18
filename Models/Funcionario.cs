using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; set; }

        public void AumentarSalario(double porcentagem)
        {
            Salario += Salario * porcentagem / 100;
            Console.WriteLine("Salário aumentado.");
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário: R${Salario}");
        }
    }
}