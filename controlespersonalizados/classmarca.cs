using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classmarca
    {
        public classmarca()
        {
            cod_marca = 0;
            nome_marca = null;
            data_cadastro = DateTime.Now;
            status = 0;
        }

        public int cod_marca { get; set; }
        public string nome_marca { get; set; }
        public DateTime data_cadastro { get; set; }
        public int status { get; set; }

        public int cadmarca()
        {
            string query = "insert into marca values (0, '" + nome_marca + "', now(), 1)";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public DataTable buscarmarca()
        {
            string query = "select cod_marca, nome_marca from marca where status = 1 order by nome_marca";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable connome(string nome)
        {
            string query = "select cod_marca 'COD', nome_marca 'Nome', data_cadastro 'Data de Cadastro', status 'Status' from marca where nome_marca like '%" + nome + "%'";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable constatus(int status)
        {
            string query = "select cod_marca 'COD', nome_marca 'Nome', data_cadastro 'Data de Cadastro', status 'Status' from marca where status = " + status + "";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public int retornaconsulta(int cod)
        {
            string query = "select * from marca where cod_marca = " + cod + "";

            classConexao cconexao = new classConexao();

            DataTable dt = cconexao.RetornaDataTable(query);

            if(dt.Rows.Count > 0)
            {
                cod_marca = Convert.ToInt32(dt.Rows[0]["cod_marca"]);
                nome_marca = Convert.ToString(dt.Rows[0]["nome_marca"]);
                data_cadastro = Convert.ToDateTime(dt.Rows[0]["data_cadastro"]);
                status = Convert.ToInt32(dt.Rows[0]["status"]);

                return 1;
            }
            else
            {
                return 0;
            }

        }

        public int updatemarca()
        {
            string query = "update marca set nome_marca = '" + nome_marca + "', status = " + status + " where cod_marca = " + cod_marca + "";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int deletemarca()
        {
            string query = "update marca set status = 0 where cod_marca = " + cod_marca + "";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }
    }
}
