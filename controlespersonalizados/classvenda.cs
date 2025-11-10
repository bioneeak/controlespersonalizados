using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classvenda
    {
        public classvenda()
        {
            cod_venda = 0;
            cod_cliente = 0;
            cod_func = 0;
            valor_total = 0;
            desconto = 0;
            metodo_pagamento = null;
            data_venda = DateTime.Now;
            observacao = null;
        }

        public int cod_venda { get; set; }
        public int cod_cliente { get; set; }
        public int cod_func { get; set; }
        public decimal valor_total { get; set; }
        public decimal desconto { get; set; }
        public string metodo_pagamento { get; set; }
        public DateTime data_venda { get; set; }
        public string observacao { get; set; }

        public bool cadvenda()
        {
            string query = "insert into venda values (0, " + cod_cliente + ", " + cod_func + ", " + valor_total.ToString().Replace(",", ".") + ", " + desconto.ToString().Replace(",", ".") + ", '" + metodo_pagamento + "', '" + data_venda.ToString("yyyy-MM-dd") + "', '" + observacao + "'); select last_insert_id()";

            classConexao cconexao = new classConexao();

            cod_venda = 0;
            cod_venda = cconexao.ExecutaQueryID(query);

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
