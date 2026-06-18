using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class Pedido
    {
        public int Numero { get; set; }
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }

        public double CalcularTotal()
        {
            return Quantidade * PrecoUnitario;
        }
    }
}