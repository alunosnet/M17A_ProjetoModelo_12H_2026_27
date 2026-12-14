using M17A_ProjetoModelo_12T_2026_27;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace M17A_ProjetoModelo_12H_2026_27.Livros
{
    //TODO: capa dos livros
    public partial class f_livros : Form
    {
        c_basedados bd;
        public f_livros(c_basedados bd)
        {
            InitializeComponent();
            this.bd = bd;
            //preencher a grid
            AtualizarGrid();
            cmb_campo.SelectedIndex = 0;    //escolhe o primeiro valor da combo
        }

        private void AtualizarGrid()
        {
            c_livros l = new c_livros(bd);
            dgv_livros.DataSource = l.listar();
        }

        /// <summary>
        /// Botão para adicionar um livro novo à base de dados
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            c_livros novo = new c_livros(bd);
            
            //recolher dados do form
            novo.titulo = txt_titulo.Text;
            novo.isbn=txt_isbn.Text;
            novo.autor=txt_autor.Text;
            novo.tipo = cmb_tipo.Text;
            novo.data_entrada = dtp_data_entrada.Value;
            novo.estado= txt_estado.Text;
            novo.disponivel=ckb_disponivel.Checked;
            //validar os dados
            string erros = novo.validar();
            if (erros != "")
            {
                MessageBox.Show(erros, "Verifique os dados do form.");
                return;
            }

            //inserir o registo na base dados
            novo.adicionar();
            //feedback ao utilizador (sucesso/erro)
            AtualizarGrid();
            LimparForm();
        }

        private void LimparForm()
        {
            txt_autor.Clear();
            txt_estado.Clear();
            txt_isbn.Clear();
            txt_titulo.Clear();
            cmb_tipo.SelectedIndex = 0;
            dtp_data_entrada.Value = DateTime.Now;
        }
        //Menu de contexto -> Editar
        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            editar();
        }
        //Menu de contexto -> Apagar
        private void apagarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            apagar();
        }
        //Botão apagar
        private void btn_apagar_Click(object sender, EventArgs e)
        {
            apagar();
        }
        //Função para remover o livro selecionado na grid
        private void apagar()
        {
            if (dgv_livros.SelectedRows.Count==0)
            {
                MessageBox.Show("Tem de selecionar um livro para o apagar.");
                return;
            }
            //id -> recolher da grid
            int id = int.Parse(dgv_livros.SelectedRows[0].Cells[0].Value.ToString());
            //Confirmar que o utilizador quer apagar
            if (MessageBox.Show("Tem a certeza que pretende remover o livro com o id " + id,
                "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            //Apagar
            c_livros apagar = new c_livros(bd);
            apagar.id = id;
            apagar.apagar();
            //Atualizar a grid
            AtualizarGrid();
        }
        //botão editar
        private void btn_editar_Click(object sender, EventArgs e)
        {
            editar();
        }
        private void editar()
        {
            if (dgv_livros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Tem de selecionar um livro para o editar.");
                return;
            }
            //id -> recolher da grid
            int id = int.Parse(dgv_livros.SelectedRows[0].Cells[0].Value.ToString());
            mostrar_dados(id);
        }
        //A partir do id do livro, recolhe da bd os dados e mostra no formulário editar
        private void mostrar_dados(int id)
        {
            c_livros livro_editar= new c_livros(bd);
            livro_editar.listar(id);
            f_editar_livro f_editar = new f_editar_livro();

            f_editar.txt_isbn.Text = livro_editar.isbn;
            f_editar.txt_autor.Text = livro_editar.autor;
            f_editar.txt_titulo.Text = livro_editar.titulo;
            f_editar.txt_estado.Text = livro_editar.estado;
            f_editar.dtp_data_entrada.Value = livro_editar.data_entrada;
            f_editar.ckb_disponivel.Checked = livro_editar.disponivel;
            f_editar.cmb_tipo.Text = livro_editar.tipo;

            if (f_editar.ShowDialog() == DialogResult.OK)  //abre o formulário como MODAL
                guardar_dados(f_editar,id);
        }
        private void guardar_dados(f_editar_livro f,int id)
        {
            c_livros livro = new c_livros(bd);
            livro.id = id;
            livro.isbn = f.txt_isbn.Text;
            livro.titulo=f.txt_titulo.Text;
            livro.autor= f.txt_autor.Text;
            livro.data_entrada = f.dtp_data_entrada.Value;
            livro.disponivel = f.ckb_disponivel.Checked;
            livro.estado=f.txt_estado.Text;
            livro.tipo = cmb_tipo.Text;
            string erros = livro.validar();
            if(erros!="")
            {
                MessageBox.Show(erros);
                return;
            }
            livro.atualizar();
            AtualizarGrid();
        }

        private void btn_pesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }

        private void Pesquisar()
        {
            //pesquisar livro com base no campo indicado e o texto inserido
            if (cmb_campo.SelectedIndex == -1)
            {
                MessageBox.Show("Deve selecionar o campo da pesquisa");
                return;
            }
            string campo = cmb_campo.Text;
            string texto = txt_texto.Text;
            //c_livros l = new c_livros(bd);
            dgv_livros.DataSource = new c_livros(bd).Pesquisar(campo, texto);
        }

        private void txt_texto_TextChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        //Função chamada por cada página a imprimir
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Impressora imprime = new Impressora();
            imprime.imprimeGrelha(printDocument1,e, dgv_livros);
        }

        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            printDocument1.DefaultPageSettings.Landscape = true;
            printPreviewDialog1.ShowDialog();
        }
    }
}
