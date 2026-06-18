using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Filme
    {
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public int Duracao { get; set; }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Gênero: {Genero}");
            Console.WriteLine($"Duração: {Duracao} minutos");
        }

        public void IniciarFilme()
        {
            Console.WriteLine($"Iniciando o filme {Titulo}...");
        }
    }
}