using ControleDeProdutos.Emums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeProdutos.Entities
{
    /// <summary>
    /// classe de entidades para modelagem de produto.
    /// </summary>
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public decimal Preco { get; set; } = 0.0m;

        public int Quantidade { get; set; } = 0;

        public Categoria Categoria { get; set; }
    }
}
