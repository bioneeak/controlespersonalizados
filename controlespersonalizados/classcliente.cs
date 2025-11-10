using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classcliente
    {
        public classcliente()
        {
            cod_cliente = 0;
            nome_cliente = null;
            sexo = null;
            data_nasc = DateTime.Now;
            estado_civil = null;
            cpf = null;
            rg = null;
            email = null;
            telefone = null;
            endereco = null;
            complemento = null;
            numero = 0;
            bairro = null;
            cidade = null;
            estado = null;
            cep = null;
            data_cadastro = DateTime.Now;
            status = 0;
        }

        public int cod_cliente { get; set; }
        public string nome_cliente { get; set; }
        public string sexo { get; set; }
        public DateTime data_nasc { get; set; }
        public string estado_civil { get; set; }
        public string cpf { get; set; }
        public string rg { get; set; }
        public string email { get; set; }
        public string telefone { get; set; }
        public string endereco { get; set; }
        public string complemento { get; set; }
        public int numero { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string estado { get; set; }
        public string cep { get; set; }
        public DateTime data_cadastro { get; set; }
        public int status { get; set; }

        public int cadcliente()
        {
            string query = "insert into cliente values (0, '" + nome_cliente + "', '"+ sexo +"', '" + data_nasc.ToString("yyyy-MM-dd") + "', '"+ estado_civil +"', '" + cpf + "', '" + rg + "', '" + email + "', '" + telefone + "', '" + endereco + "', '" + complemento + "', " + numero + ", '" + bairro + "', '" + cidade + "', '" + estado + "', '" + cep + "', now(), " + status + ")";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int retornaconsulta(int cod)
        {
            string query = "select * from cliente where cod_cliente = " + cod + " ";

            classConexao cconexao = new classConexao();
            DataTable dt = cconexao.RetornaDataTable(query);

            if(dt.Rows.Count > 0)
            {
                cod_cliente = Convert.ToInt32(dt.Rows[0]["cod_cliente"]);
                nome_cliente = Convert.ToString(dt.Rows[0]["nome_cliente"]);
                sexo = Convert.ToString(dt.Rows[0]["sexo"]);
                data_nasc = Convert.ToDateTime(dt.Rows[0]["data_nasc"]);
                estado_civil = Convert.ToString(dt.Rows[0]["estado_civil"]);
                cpf = Convert.ToString(dt.Rows[0]["cpf"]);
                rg = Convert.ToString(dt.Rows[0]["rg"]);
                email = Convert.ToString(dt.Rows[0]["email"]);
                telefone = Convert.ToString(dt.Rows[0]["telefone"]);
                endereco = Convert.ToString(dt.Rows[0]["email"]);
                complemento = Convert.ToString(dt.Rows[0]["complemento"]);
                numero = Convert.ToInt32(dt.Rows[0]["numero"]);
                bairro = Convert.ToString(dt.Rows[0]["bairro"]);
                cidade = Convert.ToString(dt.Rows[0]["cidade"]);
                estado = Convert.ToString(dt.Rows[0]["estado"]);
                cep = Convert.ToString(dt.Rows[0]["cep"]);
                data_cadastro = Convert.ToDateTime(dt.Rows[0]["data_cadastro"]);
                status = Convert.ToInt32(dt.Rows[0]["status"]);

                return 1;
            }
            else
            {
                return 0;
            }
        }

        public int updatecliente()
        {
            string query = "update cliente set nome_cliente = '" + nome_cliente + "', sexo = '"+ sexo +"', data_nasc = '" + data_nasc.ToString("yyyy-MM-dd") + "', estado_civil = '"+ estado_civil +"', cpf = '" + cpf + "', rg = '" + rg + "', email = '" + email + "', telefone = '" + telefone + "', endereco = '" + endereco + "', complemento = '" + complemento + "', numero = " + numero + ", bairro = '" + bairro + "', cidade = '" + cidade + "', estado = '" + estado + "', cep = '" + cep + "', status = " + status + " where cod_cliente = "+ cod_cliente +" ";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int deletecliente()
        {
            string query = "update cliente set status = 0 where cod_cliente = " + cod_cliente + " ";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }


        public DataTable consultanome(string nome)
        {
            string query = "select cod_cliente 'COD', nome_cliente 'Nome', cpf 'CPF', status 'Status' from cliente where nome_cliente like '%" + nome + "%'";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable consultastatus(int status)
        {
            string query = "select cod_cliente 'COD', nome_cliente 'Nome', cpf 'CPF', status 'Status' from cliente where status = " + status + " ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable consultacep(string cep)
        {
            string query = "select cod_cliente 'COD', nome_cliente 'Nome', cpf 'CPF', status 'Status', cep 'CEP' from cliente where cep like '%" + cep + "%'";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable consultaestadocivil(string estadocivil)
        {
            string query = "select cod_cliente 'COD', nome_cliente 'Nome', cpf 'CPF', status 'Status', estado_civil 'Estado Civil' from cliente where estado_civil = '"+ estadocivil +"' ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable consultatelefone(string telefone)
        {
            string query = "select cod_cliente 'COD', nome_cliente 'Nome', cpf 'CPF', status 'Status', telefone 'Telefone' from cliente where telefone like '%" + telefone + "%'";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable concidade()
        {
            string query = "select distinct cidade from cliente where status = 1 order by cidade";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportcidade(string cidade)
        {
            string query = "select nome_cliente, cpf, telefone, data_cadastro, status from cliente where cidade = '"+ cidade +"' and status = 1 order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportsexo(string sexo)
        {
            string query = "select nome_cliente, cpf, telefone, data_cadastro, status from cliente where sexo = '"+ sexo +"' and status = 1 order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportstatus(int status)
        {
            string query = "select nome_cliente, cpf, telefone, data_cadastro, status from cliente where status = "+ status +" order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportidade(int idade1, int idade2)
        {
            string query = "select nome_cliente, cpf, telefone, data_cadastro, status from cliente where timestampdiff(year, data_nasc, now()) between "+ idade1 +" and "+ idade2 +" and status = 1 order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportcadastro(DateTime cad1, DateTime cad2)
        {
            string query = "select nome_cliente, cpf, telefone, data_cadastro, status from cliente where data_cadastro between '"+ cad1.ToString("yyyy-MM-dd") +"' and '"+ cad2.ToString("yyyy-MM-dd") +"' and status = 1 order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportnome(string nome)
        {
            string query = "select nome_cliente, cpf, telefone, data_cadastro, status from cliente where nome_cliente like '%"+ nome +"%' and status = 1 order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable vendacliente(string nome)
        {
            string query = "select cod_cliente 'Código', nome_cliente 'Nome', cpf 'CPF' from cliente where nome_cliente like '%"+ nome +"%' and status = 1 order by nome_cliente";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }
    }
}
