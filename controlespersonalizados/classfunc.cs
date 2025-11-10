using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace controlespersonalizados
{
    class classfunc
    {
        public classfunc()
        {
            cod_func = 0;
            cod_setor = 0;
            nome_func = null;
            sexo = null;
            data_nasc = DateTime.Now;
            estado_civil = null;
            cpf = null;
            rg = null;
            salario = 0;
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
            data_admissao = DateTime.Now;
            data_demissao = DateTime.Now;
            status = 0;
        }

        public int cod_func { get; set; }
        public int cod_setor { get; set; }
        public string nome_func { get; set; }
        public string sexo { get; set; }
        public DateTime data_nasc { get; set; }
        public string estado_civil { get; set; }
        public string cpf { get; set; }
        public string rg { get; set; }
        public decimal salario { get; set; }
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
        public DateTime data_admissao { get; set; }
        public DateTime data_demissao { get; set; }
        public int status { get; set; }


        public int cadfunc()
        {
            string query = "insert into funcionario values (0, " + cod_setor + ", '" + nome_func +"', '"+ sexo +"', '"+ data_nasc.ToString("yyyy-MM-dd") +"', '"+ estado_civil +"', '"+ cpf +"', '"+ rg +"', '"+ salario +"', '"+ email +"', '"+ telefone +"', '"+ endereco +"', '"+ complemento +"', "+ numero +", '"+ bairro +"', '"+ cidade +"', '"+ estado + "', '" + cep + "', now(), '" + data_admissao.ToString("yyyy-MM-dd") + "', '" + data_demissao.ToString("yyyy-MM-dd") +"', 1)";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public DataTable buscarfunc()
        {
            string query = "select cod_func 'Código', nome_func 'Nome', cpf 'CPF', telefone 'Telefone' from funcionario where status = 1";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable buscarstatus(int status)
        {
            string query = "select cod_func 'Código', nome_func 'Nome', cpf 'CPF', telefone 'Telefone', status 'Status' from funcionario where status = " + status + " ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable buscarnome(string nome)
        {
            string query = "select cod_func 'Código', nome_func 'Nome', cpf 'CPF', telefone 'Telefone' from funcionario where nome_func like '%" + nome + "%' and status = 1; ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable buscarsetor(int setor)
        {
            string query = "select funcionario.cod_func 'Código', funcionario.nome_func 'Nome', setor.nome_setor 'Setor', cpf 'CPF', telefone 'Telefone' from funcionario join setor on funcionario.cod_setor = setor.cod_setor where funcionario.status = 1 and funcionario.cod_setor = '"+ setor +"' ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable buscarestadocivil(string estadocivil)
        {
            string query = "select cod_func 'Código', nome_func 'Nome', estado_civil 'Estado Civil', cpf 'CPF', telefone 'Telefone' from funcionario where estado_civil = '" + estadocivil + "' ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable buscarbairro(string bairro)
        {
            string query = "select cod_func 'Código', nome_func 'Nome', bairro 'Bairro', cpf 'CPF', telefone 'Telefone' from funcionario where bairro like '%" + bairro + "%' and status = 1; ";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public int updatefunc()
        {
            string query = "update funcionario set cod_setor = "+ cod_setor +", nome_func = '"+ nome_func +"', sexo = '"+ sexo +"', data_nasc = '"+ data_nasc.ToString("yyyy-MM-dd") +"', estado_civil = '"+ estado_civil +"', cpf = '"+ cpf +"', rg = '"+ rg +"', salario = '"+ salario +"', email = '"+ email +"', telefone = '"+ telefone +"', endereco = '"+ endereco +"', complemento = '"+ complemento +"', numero = "+ numero +", bairro = '"+ bairro +"', cidade = '"+ cidade +"', estado = '"+ estado +"', cep = '"+ cep +"', data_admissao = '"+ data_admissao.ToString("yyyy-MM-dd") +"', data_demissao = '"+ data_demissao.ToString("yyyy-MM-dd") +"', status = "+ status +" where cod_func = "+ cod_func +" ";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int deletefunc()
        {
            string query = "update funcionario set status = 0 where cod_func = " + cod_func + " ";

            classConexao cconexao = new classConexao();

            return cconexao.ExecutaQuery(query);
        }

        public int retornaconsulta(int cod)
        {
            string query = "select * from funcionario where cod_func = '" + cod + "' ";

            classConexao cconexao = new classConexao();
            DataTable dt = cconexao.RetornaDataTable(query);

            if (dt.Rows.Count > 0)
            {
                cod_func = Convert.ToInt32(dt.Rows[0]["cod_func"]);
                cod_setor = Convert.ToInt32(dt.Rows[0]["cod_setor"]);
                nome_func = Convert.ToString(dt.Rows[0]["nome_func"]);
                sexo = Convert.ToString(dt.Rows[0]["sexo"]);
                data_nasc = Convert.ToDateTime(dt.Rows[0]["data_nasc"]);
                estado_civil = Convert.ToString(dt.Rows[0]["estado_civil"]);
                cpf = Convert.ToString(dt.Rows[0]["cpf"]);
                rg = Convert.ToString(dt.Rows[0]["rg"]);
                salario = Convert.ToDecimal(dt.Rows[0]["salario"]);
                email = Convert.ToString(dt.Rows[0]["email"]);
                telefone = Convert.ToString(dt.Rows[0]["telefone"]);
                endereco = Convert.ToString(dt.Rows[0]["endereco"]);
                complemento = Convert.ToString(dt.Rows[0]["complemento"]);
                numero = Convert.ToInt32(dt.Rows[0]["numero"]);
                bairro = Convert.ToString(dt.Rows[0]["bairro"]);
                cidade = Convert.ToString(dt.Rows[0]["cidade"]);
                estado = Convert.ToString(dt.Rows[0]["estado"]);
                cep = Convert.ToString(dt.Rows[0]["cep"]);
                data_cadastro = Convert.ToDateTime(dt.Rows[0]["data_cadastro"]);
                data_admissao = Convert.ToDateTime(dt.Rows[0]["data_admissao"]);
                data_demissao = Convert.ToDateTime(dt.Rows[0]["data_demissao"]);
                status = Convert.ToInt32(dt.Rows[0]["status"]);

                return 1;
            }
            else
            {
                return 0;
            }


        }
            public DataTable buscarcidade()
            {
                string query = "select distinct cidade from funcionario where status = 1 order by cidade";

                classConexao cconexao = new classConexao();

                return cconexao.RetornaDataTable(query);
            }
        
        public DataTable reportcidade(string cidade)
        {
            string query = "select funcionario.nome_func, setor.nome_setor 'cod_setor', funcionario.cpf, funcionario.telefone, funcionario.data_admissao, funcionario.status from funcionario join setor on funcionario.cod_setor = setor.cod_setor where funcionario.cidade = '" + cidade + "' order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportsetor(int cod)
        {
            string query = "select funcionario.nome_func, setor.nome_setor 'cod_setor', funcionario.cpf, funcionario.telefone, funcionario.data_admissao, funcionario.status from funcionario join setor on funcionario.cod_setor = setor.cod_setor where funcionario.cod_setor = " + cod + " order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportsexo(string sexo)
        {
            string query = "select funcionario.nome_func, setor.nome_setor 'cod_setor', funcionario.cpf, funcionario.telefone, funcionario.data_admissao, funcionario.status from funcionario join setor on funcionario.cod_setor = setor.cod_setor where funcionario.sexo = '"+ sexo +"' order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportstatus(int status)
        {
            string query = "select funcionario.nome_func, setor.nome_setor 'cod_setor', funcionario.cpf, funcionario.telefone, funcionario.data_admissao, funcionario.status from funcionario join setor on funcionario.cod_setor = setor.cod_setor where funcionario.status = " + status + " order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportidade(int idade1, int idade2)
        {
            string query = "select funcionario.nome_func, setor.nome_setor 'cod_setor', funcionario.cpf, funcionario.telefone, funcionario.data_admissao, funcionario.status from funcionario join setor on funcionario.cod_setor = setor.cod_setor where timestampdiff(year, funcionario.data_nasc, now()) between " + idade1 + " and " + idade2 + " order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable reportadmissao(DateTime admissao1, DateTime admissao2)
        {
            string query = "select funcionario.nome_func, setor.nome_setor 'cod_setor', funcionario.cpf, funcionario.telefone, funcionario.data_admissao, funcionario.status from funcionario join setor on funcionario.cod_setor = setor.cod_setor where data_admissao between '" + admissao1.ToString("yyyy-MM-dd") + "' and '" + admissao2.ToString("yyyy-MM-dd") + "' order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }

        public DataTable vendafunc()
        {
            string query = "select funcionario.cod_func, funcionario.nome_func, setor.nome_setor from funcionario join setor on funcionario.cod_setor = setor.cod_setor where setor.nome_setor = 'Vendas' and funcionario.status = 1 order by funcionario.nome_func";

            classConexao cconexao = new classConexao();

            return cconexao.RetornaDataTable(query);
        }
    }
}
