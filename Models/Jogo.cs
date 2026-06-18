using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Jogo
    {
        public string Nome { get; set; }
        public string Plataforma { get; set; }
        public int Pontuacao { get; set; }

        public void Jogar()
        {
            Pontuacao += 10;
            Console.WriteLine($"Você jogou {Nome} e ganhou 10 pontos.");
        }

        public void SalvarProgresso()
        {
            Console.WriteLine("Progresso salvo.");
        }

        public void MostrarPontuacao()
        {
            Console.WriteLine($"Pontuação atual: {Pontuacao}");
        }
    }
}