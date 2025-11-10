using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classsetor
    {
        public classsetor()
        {
            cod_setor = 0;
            nome_setor = null;
            data_cadastro = DateTime.Now;
            status = 0;
        }

        public int cod_setor { get; set; }
        public string nome_setor { get; set; }
        public DateTime data_cadastro { get; set; }
        public int status { get; set; }

        public int cadsetor()
        {
            string query = "insert into setor values (0, '" + nome_setor + "', now(), 1)";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public DataTable buscarsetor()
        {
            string query = "select cod_setor, nome_setor from setor where status = 1 order by cod_setor";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable consetornome(string nome)
        {
            string query = "select * from setor where status = 1 and nome_setor like '%" + nome + "%' ";

            classConexao cconexao = new classConexao();
            return cconexao.RetornaDataTable(query);
        }

        public DataTable consetorstatus(int status)
        {
            string query = "select * from setor where status = " + status + " ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public int retornaconsulta(int cod)
        {
            string query = "select * from setor where cod_setor = " + cod + "";

            classConexao cconexao = new classConexao();
            DataTable dt = cconexao.RetornaDataTable(query);

            if(dt.Rows.Count > 0)
            {
                cod_setor = Convert.ToInt32(dt.Rows[0]["cod_setor"]);
                nome_setor = Convert.ToString(dt.Rows[0]["nome_setor"]);
                data_cadastro = Convert.ToDateTime(dt.Rows[0]["data_cadastro"]);
                status = Convert.ToInt32(dt.Rows[0]["status"]);

                return 1;
            }
            else
            {
                return 0;
            }    
        }

        public int updatesetor()
        {
            string query = "update setor set cod_setor = " + cod_setor + ", nome_setor = '" + nome_setor + "', status = "+ status +" where cod_setor = "+ cod_setor +" ";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int deletesetor()
        {
            string query = "update setor set status = 0 where cod_setor = " + cod_setor + " ";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public DataTable relsetor()
        {
            string query = "select nome_setor, data_cadastro, status from setor order by nome_setor";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }
    }

}
