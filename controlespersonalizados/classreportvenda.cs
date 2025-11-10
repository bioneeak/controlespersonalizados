using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classreportvenda
    {
        public classreportvenda()
        {

            cod_venda = 0;
            cod_cliente = 0;
            cod_func = 0;
            valor_total = 0;
            desconto = 0;
            metodo_pagamento = null;
            data_venda = DateTime.Now;
            observacao = null;

            cod_item = 0;
            preco = 0;
            qntd = 0;
            cod_produto = 0;

            cod_marca = null;
            cod_modelo = null;
        }

        public int cod_venda { get; set; }
        public int cod_cliente { get; set; }
        public int cod_func { get; set; }
        public decimal valor_total { get; set; }
        public decimal desconto { get; set; }
        public string metodo_pagamento { get; set; }
        public DateTime data_venda { get; set; }
        public string observacao { get; set; }

        public int cod_item { get; set; }
        public decimal preco { get; set; }
        public int qntd { get; set; }
        public int cod_produto { get; set; }

        public string cod_marca { get; set; }
        public string cod_modelo { get; set; }

        public DataTable reportdatavenda(DateTime venda1, DateTime venda2)
        {
            string query = "select cliente.nome_cliente 'cod_cliente', funcionario.nome_func 'cod_func', venda.data_venda, venda.metodo_pagamento, venda.valor_total, produto.nome_produto 'cod_produto', marca.nome_marca 'cod_marca', modelo.nome_modelo 'cod_modelo', venda_produto.qntd, venda_produto.preco from venda join cliente on venda.cod_cliente = cliente.cod_cliente join funcionario on venda.cod_func = funcionario.cod_func join venda_produto on venda.cod_venda = venda_produto.cod_venda join produto on venda_produto.cod_produto = produto.cod_produto join marca on produto.cod_marca = marca.cod_marca join modelo on produto.cod_modelo = modelo.cod_modelo where venda.data_venda BETWEEN '"+ venda1.ToString("yyyy-MM-dd") +"' and '"+ venda2.ToString("yyyy-MM-dd") +"' order by venda.data_venda";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportfunc(string func)
        {
            string query = "select cliente.nome_cliente 'cod_cliente', funcionario.nome_func 'cod_func', venda.data_venda, venda.metodo_pagamento, venda.valor_total, produto.nome_produto 'cod_produto', marca.nome_marca 'cod_marca', modelo.nome_modelo 'cod_modelo', venda_produto.qntd, venda_produto.preco from venda join cliente on venda.cod_cliente = cliente.cod_cliente join funcionario on venda.cod_func = funcionario.cod_func join venda_produto on venda.cod_venda = venda_produto.cod_venda join produto on venda_produto.cod_produto = produto.cod_produto join marca on produto.cod_marca = marca.cod_marca join modelo on produto.cod_modelo = modelo.cod_modelo where funcionario.nome_func = '" + func + "' order by venda.data_venda";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportcliente(string cliente)
        {
            string query = "select cliente.nome_cliente 'cod_cliente', funcionario.nome_func 'cod_func', venda.data_venda, venda.metodo_pagamento, venda.valor_total, produto.nome_produto 'cod_produto', marca.nome_marca 'cod_marca', modelo.nome_modelo 'cod_modelo', venda_produto.qntd, venda_produto.preco from venda join cliente on venda.cod_cliente = cliente.cod_cliente join funcionario on venda.cod_func = funcionario.cod_func join venda_produto on venda.cod_venda = venda_produto.cod_venda join produto on venda_produto.cod_produto = produto.cod_produto join marca on produto.cod_marca = marca.cod_marca join modelo on produto.cod_modelo = modelo.cod_modelo where cliente.nome_cliente like '%" + cliente +"%' order by venda.data_venda";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportpagamento(string pagamento)
        {
            string query = "select cliente.nome_cliente 'cod_cliente', funcionario.nome_func 'cod_func', venda.data_venda, venda.metodo_pagamento, venda.valor_total, produto.nome_produto 'cod_produto', marca.nome_marca 'cod_marca', modelo.nome_modelo 'cod_modelo', venda_produto.qntd, venda_produto.preco from venda join cliente on venda.cod_cliente = cliente.cod_cliente join funcionario on venda.cod_func = funcionario.cod_func join venda_produto on venda.cod_venda = venda_produto.cod_venda join produto on venda_produto.cod_produto = produto.cod_produto join marca on produto.cod_marca = marca.cod_marca join modelo on produto.cod_modelo = modelo.cod_modelo where venda.metodo_pagamento = '" + pagamento + "' order by venda.data_venda";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportvalores(decimal valor1, decimal valor2)
        {
            string query = "select cliente.nome_cliente 'cod_cliente', funcionario.nome_func 'cod_func', venda.data_venda, venda.metodo_pagamento, venda.valor_total, produto.nome_produto 'cod_produto', marca.nome_marca 'cod_marca', modelo.nome_modelo 'cod_modelo', venda_produto.qntd, venda_produto.preco from venda join cliente on venda.cod_cliente = cliente.cod_cliente join funcionario on venda.cod_func = funcionario.cod_func join venda_produto on venda.cod_venda = venda_produto.cod_venda join produto on venda_produto.cod_produto = produto.cod_produto join marca on produto.cod_marca = marca.cod_marca join modelo on produto.cod_modelo = modelo.cod_modelo where venda.valor_total between '" + valor1 + "' and '" + valor2 + "' order by venda.data_venda";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }
    }

}
