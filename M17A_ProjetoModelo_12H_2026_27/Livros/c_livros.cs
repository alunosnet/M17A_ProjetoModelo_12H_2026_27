using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M17A_ProjetoModelo_12H_2026_27.Livros
{
    /// <summary>
    /// Responsável por manipular os livros na base de dados (CRUD)
    /// </summary>
    internal class c_livros : icrud
    {
        public int id;
        public string isbn;
        public string titulo;
        public string autor;
        public string tipo;
        public DateTime data_entrada;
        public string estado;
        public bool disponivel;
        c_basedados bd;
        public c_livros(c_basedados bd)
        {
            this.bd = bd;
        }

        public c_livros(int id, string isbn, string titulo, string autor, string tipo, DateTime data_entrada, string estado, bool disponivel)
        {
            this.id = id;
            this.isbn = isbn;
            this.titulo = titulo;
            this.autor = autor;
            this.tipo = tipo;
            this.data_entrada = data_entrada;
            this.estado = estado;
            this.disponivel = disponivel;
        }
        /// <summary>
        /// Faz a validação dos dados do objeto.
        /// </summary>
        /// <returns>String vazia se os dados são válidos. Erros a mostrar ao utilizador.</returns>
        public string validar()
        {
            string erros = "";
            //ISBN
            if (isbn == "")
                erros += "ISBN é obrigatório.";
            if (titulo == "")
                erros += "O titulo do livro é obrigatório.";
            if (autor == "" || autor.Length < 3)
                erros += "O autor é obrigatório e deve ter pelo menos 3 letras.";
            if (data_entrada.Date > DateTime.Now.Date)
                erros += "A data de entrada não pode ser superior à data atual.";
            if (estado == "")
                estado = "Bom estado";
            return erros;
        }


        public void atualizar()
        {
            string sql = $@"UPDATE Livros SET ISBN=@ISBN,TITULO=@TITULO,AUTOR=@AUTOR,
                        DATAENTRADA=@DATAENTRADA,TIPO=@TIPO,DISPONIVEL=@DISPONIVEL
                        ,ESTADO=@ESTADO WHERE ID=@ID";

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ISBN",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.isbn         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TITULO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.titulo         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@AUTOR",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.autor         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@DATAENTRADA",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Date,  //tipo de dados na bd
                    Value = this.data_entrada         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TIPO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.tipo         //valor a inserir
                }
            );
            parametros.Add(
                    new SqlParameter()
                    {
                        ParameterName = "@DISPONIVEL",  //Nome do parâmetro
                        SqlDbType = System.Data.SqlDbType.Bit,  //tipo de dados na bd
                        Value = this.disponivel         //valor a inserir
                    }
                );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ESTADO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.estado         //valor a inserir
                }
               );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ID",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Int,  //tipo de dados na bd
                    Value = this.id         //valor a inserir
                }
               );
            //executar comando insert
            bd.executaSQL(sql, parametros);
        }

        public DataTable listar()
        {
            DataTable dados = bd.consultaSQL("SELECT * FROM Livros");
            return dados;
        }
        public DataTable Pesquisar(string campo,string texto)
        {
            //A variável campo vem da combo por isso é seguro concatenar
            //A variável texto vem da textbox por isso NÃO é seguro concatenar
            string sql = "SELECT * FROM Livros WHERE " + campo + " LIKE @texto";
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName="@texto",
                    SqlDbType=SqlDbType.VarChar,
                    Value="%"+texto+"%"
                }
             );
            return bd.consultaSQL(sql, parametros);
        }
        public void adicionar() 
        {
            
            string sql = $@"INSERT INTO Livros(ISBN,TITULO,AUTOR,DATAENTRADA,TIPO,DISPONIVEL,ESTADO)
                        VALUES (@ISBN,@TITULO,@AUTOR,@DATAENTRADA,@TIPO,@DISPONIVEL,@ESTADO)";

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName="@ISBN",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value=this.isbn         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TITULO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.titulo         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@AUTOR",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.autor         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@DATAENTRADA",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Date,  //tipo de dados na bd
                    Value = this.data_entrada         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TIPO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.tipo         //valor a inserir
                }
            );
            parametros.Add(
                    new SqlParameter()
                    {
                        ParameterName = "@DISPONIVEL",  //Nome do parâmetro
                        SqlDbType = System.Data.SqlDbType.Bit,  //tipo de dados na bd
                        Value = this.disponivel         //valor a inserir
                    }
                );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ESTADO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.estado         //valor a inserir
                }
);
            //executar comando insert
            bd.executaSQL(sql, parametros);
        }

        public override string ToString()
        {
            return id + $" - {titulo}";
        }

        public void apagar()
        {
            string sql = "DELETE FROM Livros WHERE id="+id;
            bd.executaSQL(sql);
        }
        public void listar(int id)
        {
            string sql = "SELECT * FROM Livros WHERE id=" + id;
            DataTable dados= bd.consultaSQL(sql);
            if (dados.Rows.Count == 0)
                return;
            this.id = id;
            this.isbn = dados.Rows[0][1].ToString();
            this.titulo = dados.Rows[0][2].ToString();
            this.autor = dados.Rows[0][3].ToString();
            this.tipo = dados.Rows[0][4].ToString();
            this.data_entrada = DateTime.Parse(dados.Rows[0][5].ToString());
            this.estado = dados.Rows[0][6].ToString();
            this.disponivel = bool.Parse(dados.Rows[0][7].ToString());
        }
    }
}
