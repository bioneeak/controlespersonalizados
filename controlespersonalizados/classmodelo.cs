using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classmodelo
    {
        public classmodelo()
        {
            cod_modelo = 0;
            nome_modelo = null;
            data_cadastro = DateTime.Now;
            status = 0;
        }

        public int cod_modelo { get; set; }
        public string nome_modelo { get; set; }
        public DateTime data_cadastro { get; set; }
        public int status { get; set; }

        public int cadmodelo()
        {
            string query = "insert into modelo values (0, '" + nome_modelo + "', now(), 1)";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public DataTable buscarmodelo()
        {
            string query = "select cod_modelo, nome_modelo from modelo where status = 1 order by nome_modelo";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public int retornaconsulta(int cod)
        {
            string query = "select * from modelo where cod_modelo = " + cod + "";

            classConexao cconexao = new classConexao();

            DataTable dt = cconexao.RetornaDataTable(query);

            if(dt.Rows.Count > 0)
            {
                cod_modelo = Convert.ToInt32(dt.Rows[0]["cod_modelo"]);
                nome_modelo = Convert.ToString(dt.Rows[0]["nome_modelo"]);
                data_cadastro = Convert.ToDateTime(dt.Rows[0]["data_cadastro"]);
                status = Convert.ToInt32(dt.Rows[0]["status"]);

                return 1;
            }
            else
            {
                return 0;
            }
        }

        public DataTable constatus(int status)
        {
            string query = "select cod_modelo 'COD', nome_modelo 'Nome', data_cadastro 'Data de Cadastro', status 'Status' from modelo where status = " + status + "";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable connome(string nome)
        {
            string query = "select cod_modelo 'COD', nome_modelo 'Nome', data_cadastro 'Data de Cadastro', status 'Status' from modelo where nome_modelo like '%" + nome + "%'";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public int updatemodelo()
        {
            string query = "update modelo set nome_modelo = '" + nome_modelo + "', status = " + status + " where cod_modelo = "+ cod_modelo +"";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int deletemodelo()
        {
            string query = "update modelo set status = 0 where cod_modelo = " + cod_modelo + "";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }
    }
}
