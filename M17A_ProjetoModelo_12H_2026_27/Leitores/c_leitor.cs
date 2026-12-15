using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M17A_ProjetoModelo_12H_2026_27.Leitores
{
    public class c_leitor : icrud
    {
        public int id;
        public string nome;
        public string email;
        public DateTime data_nascimento;
        public bool estado;
        c_basedados bd;
        public c_leitor(c_basedados bd)
        {
            this.bd = bd;
        }
        public void adicionar()
        {
            string sql = "";
            List<SqlParameter> parametros = new List<SqlParameter>();

        }

        public void apagar()
        {
            throw new NotImplementedException();
        }

        public void atualizar()
        {
            throw new NotImplementedException();
        }

        public DataTable listar()
        {
            throw new NotImplementedException();
        }
        public override string ToString()
        {
            return nome + " - " + id;
        }
    }
}
