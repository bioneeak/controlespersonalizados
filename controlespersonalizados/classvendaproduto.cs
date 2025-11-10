using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace controlespersonalizados
{
    class classvendaproduto
    {
        public classvendaproduto()
        {
            cod_item = 0;
            preco = 0;
            qntd = 0;
            cod_venda = 0;
            cod_produto = 0;
        }

        public int cod_item { get; set; }
        public decimal preco { get; set; }
        public int qntd { get; set; }
        public int cod_venda { get; set; }
        public int cod_produto { get; set; }

        public bool cadvendaproduto()
        {
            string query = "insert into venda_produto values (0, " + preco.ToString().Replace(",", ".") + ", " + qntd + ", " + cod_venda + ", " + cod_produto + ")";

            classConexao cconexao = new classConexao();

            cod_venda = 0;
            cod_venda = cconexao.ExecutaQuery(query);
            
            if(cod_venda == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
