using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classproduto
    {
        public classproduto()
        {
            cod_produto = 0;
            cod_marca = 0;
            cod_modelo = 0;
            nome_produto = null;
            valor_produto = 0;
            qntd = 0;
            personalizado = 0;
            arte = null;
            paddle = 0;
            cor_paddle = null;
            grip = 0;
            cor_grip = null;
            data_cadastro = DateTime.Now;
            status = 0;
        }

        public int cod_produto { get; set; }
        public int cod_marca { get; set; }
        public int cod_modelo { get; set; }
        public string nome_produto { get; set; }
        public decimal valor_produto { get; set; }
        public int qntd { get; set; }
        public int personalizado { get; set; }
        public string arte { get; set; }
        public int paddle { get; set; }
        public string cor_paddle { get; set; }
        public int grip { get; set; }
        public string cor_grip { get; set; }
        public DateTime data_cadastro { get; set; }
        public int status { get; set; }

        public int cadproduto()
        {
            string query = "insert into produto values (0, " + cod_marca + ", " + cod_modelo + ", '" + nome_produto + "', '"+ valor_produto.ToString().Replace(",",".") +"', "+ qntd +", "+ personalizado +", '"+ arte +"', "+ paddle +", '"+ cor_paddle +"', "+ grip +", '"+ cor_grip +"',now(), 1)";

            classConexao cConexao = new classConexao();

            return cConexao.ExecutaQuery(query);
        }

        public DataTable constatus(int status)
        {
            string query = "select cod_produto 'COD', nome_produto 'Nome', personalizado 'Personalizado', data_cadastro 'Data de Cadastro', status 'Status' from produto where status = " + status + "";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable connome(string nome)
        {
            string query = "select cod_produto 'COD', nome_produto 'Nome', personalizado 'Personalizado', data_cadastro 'Data de Cadastro', status 'Status' from produto where nome_produto like '%" + nome + "%' and status = 1";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable conmodelo(string modelo)
        {
            classmodelo cmodelo = new classmodelo();

            string query = "select produto.cod_produto 'COD', produto.nome_produto 'Nome', produto.personalizado 'Personalizado', produto.data_cadastro 'Data de Cadastro', produto.status 'Status', modelo.nome_modelo from produto join modelo on produto.cod_modelo = modelo.cod_modelo where modelo.nome_modelo = '" + modelo + "' and produto.status = 1 ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable conperso(int perso)
        {
            string query = "select cod_produto 'COD', nome_produto 'Nome', personalizado 'Personalizado', data_cadastro 'Data de Cadastro', status 'Status' from produto where personalizado = " + perso + " and status = 1";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable conmarca(string marca)
        {
            classmarca cmarca = new classmarca();

            string query = "select produto.cod_produto 'COD', produto.nome_produto 'Nome', produto.personalizado 'Personalizado', produto.data_cadastro 'Data de Cadastro', produto.status 'Status', marca.nome_marca 'Marca' from produto join marca on produto.cod_marca = marca.cod_marca where marca.nome_marca = '"+ marca +"' and produto.status = 1";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public int retornaconsulta(int cod)
        {
            string query = "select * from produto where cod_produto = " + cod + "";

            classConexao cconexao = new classConexao();

            DataTable dt = cconexao.RetornaDataTable(query);

            if(dt.Rows.Count > 0)
            {
                cod_produto = Convert.ToInt32(dt.Rows[0]["cod_produto"]);
                cod_marca = Convert.ToInt32(dt.Rows[0]["cod_marca"]);
                cod_modelo = Convert.ToInt32(dt.Rows[0]["cod_modelo"]);
                nome_produto = Convert.ToString(dt.Rows[0]["nome_produto"]);
                valor_produto = Convert.ToDecimal(dt.Rows[0]["valor_produto"]);
                qntd = Convert.ToInt32(dt.Rows[0]["qntd"]);
                personalizado = Convert.ToInt32(dt.Rows[0]["personalizado"]);
                arte = Convert.ToString(dt.Rows[0]["arte"]);
                paddle = Convert.ToInt32(dt.Rows[0]["paddle"]);
                cor_paddle = Convert.ToString(dt.Rows[0]["cor_paddle"]);
                grip = Convert.ToInt32(dt.Rows[0]["grip"]);
                cor_grip = Convert.ToString(dt.Rows[0]["cor_grip"]);
                data_cadastro = Convert.ToDateTime(dt.Rows[0]["data_cadastro"]);
                status = Convert.ToInt32(dt.Rows[0]["status"]);

                return 1;
            }
            else
            {
                return 0;
            }

            
        }

        public int updateproduto()
        {
            string query = "update produto set cod_marca = " + cod_marca + ", cod_modelo = " + cod_modelo + ", nome_produto = '" + nome_produto + "', valor_produto = " + valor_produto.ToString().Replace(",", ".") + ", qntd = "+ qntd +", personalizado = " + personalizado + ", arte = '" + arte + "', paddle = " + paddle + ", cor_paddle = '" + cor_paddle + "', grip = " + grip + ", cor_grip = '" + cor_grip + "', status = " + status + " where cod_produto = " + cod_produto + "";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int deleteproduto()
        {
            string query = "update produto set status = 0 where cod_produto = " + cod_produto + "";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public DataTable vendaproduto(string produto)
        {
            string query = "select produto.cod_produto 'COD', produto.nome_produto 'Nome', marca.nome_marca 'Marca', modelo.nome_modelo 'Modelo', produto.valor_produto 'Valor' from produto join marca on produto.cod_marca = marca.cod_marca join modelo on produto.cod_modelo = modelo.cod_modelo where produto.nome_produto like '%" + produto + "%' and produto.status = 1 and produto.qntd > 1 order by produto.nome_produto";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public string buscarvendaproduto(int cod)
        {
            string query = "select nome_produto from produto where cod_produto = " + cod + "";
            classConexao cconexao = new classConexao();
            DataTable dt = cconexao.RetornaDataTable(query);

            if(dt.Rows.Count > 0)
            {
                nome_produto = dt.Rows[0]["nome_produto"].ToString();
            }
            return nome_produto;
        }

        public bool updateestoque(int qntd, int cod)
        {
            string query = "update produto set qntd = " + qntd + " where cod_produto = " + cod + "";

            classConexao cconexao = new classConexao();
            int resp = cconexao.ExecutaQuery(query);

            if(resp == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public DataTable reportcad(DateTime cad1, DateTime cad2)
        {
            string query = "select nome_produto, personalizado, qntd, valor_produto, status, data_cadastro from produto where data_cadastro between '"+ cad1.ToString("yyyy-MM-dd") +"' and '"+ cad2.ToString("yyyy-MM-dd") + "' and status = 1 order by nome_produto";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportqntd(int qntd1, int qntd2)
        {
            string query = "select nome_produto, personalizado, qntd, valor_produto, status, data_cadastro from produto where qntd between " + qntd1 + " and " + qntd2 + " and status = 1 order by nome_produto";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportmarca(int marca)
        {
            string query = "select nome_produto, personalizado, qntd, valor_produto, status, data_cadastro from produto where cod_marca = '" + marca + "' and status = 1 order by nome_produto";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportmodelo(int modelo)
        {
            string query = "select nome_produto, personalizado, qntd, valor_produto, status, data_cadastro from produto where cod_modelo = '" + modelo + "' and status = 1 order by nome_produto";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportstatus(int status)
        {
            string query = "select nome_produto, personalizado, qntd, valor_produto, status, data_cadastro from produto where status = " + status + " order by nome_produto";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportpersonalizado(int p)
        {
            string query = "select nome_produto, personalizado, qntd, valor_produto, status, data_cadastro from produto where personalizado = " + p + " and status = 1 order by nome_produto";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }
    }
}
