namespace M17A_ProjetoModelo_12H_2026_27.Livros
{
    partial class f_editar_livro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ckb_disponivel = new System.Windows.Forms.CheckBox();
            this.dtp_data_entrada = new System.Windows.Forms.DateTimePicker();
            this.cmb_tipo = new System.Windows.Forms.ComboBox();
            this.txt_estado = new System.Windows.Forms.TextBox();
            this.txt_autor = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_titulo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_isbn = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ckb_disponivel
            // 
            this.ckb_disponivel.AutoSize = true;
            this.ckb_disponivel.Checked = true;
            this.ckb_disponivel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_disponivel.Location = new System.Drawing.Point(206, 288);
            this.ckb_disponivel.Name = "ckb_disponivel";
            this.ckb_disponivel.Size = new System.Drawing.Size(77, 17);
            this.ckb_disponivel.TabIndex = 17;
            this.ckb_disponivel.Text = "Disponível";
            this.ckb_disponivel.UseVisualStyleBackColor = true;
            // 
            // dtp_data_entrada
            // 
            this.dtp_data_entrada.Location = new System.Drawing.Point(206, 187);
            this.dtp_data_entrada.Name = "dtp_data_entrada";
            this.dtp_data_entrada.Size = new System.Drawing.Size(199, 20);
            this.dtp_data_entrada.TabIndex = 16;
            // 
            // cmb_tipo
            // 
            this.cmb_tipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_tipo.FormattingEnabled = true;
            this.cmb_tipo.Items.AddRange(new object[] {
            "Manual Escolar",
            "Romance",
            "BD",
            "Ação",
            "Outros"});
            this.cmb_tipo.Location = new System.Drawing.Point(206, 146);
            this.cmb_tipo.Name = "cmb_tipo";
            this.cmb_tipo.Size = new System.Drawing.Size(192, 21);
            this.cmb_tipo.TabIndex = 15;
            // 
            // txt_estado
            // 
            this.txt_estado.Location = new System.Drawing.Point(206, 231);
            this.txt_estado.MaxLength = 50;
            this.txt_estado.Multiline = true;
            this.txt_estado.Name = "txt_estado";
            this.txt_estado.Size = new System.Drawing.Size(210, 51);
            this.txt_estado.TabIndex = 11;
            // 
            // txt_autor
            // 
            this.txt_autor.Location = new System.Drawing.Point(206, 106);
            this.txt_autor.MaxLength = 40;
            this.txt_autor.Name = "txt_autor";
            this.txt_autor.Size = new System.Drawing.Size(176, 20);
            this.txt_autor.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(112, 231);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Estado";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(112, 190);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Data Entrada";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(112, 149);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tipo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(112, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Autor";
            // 
            // txt_titulo
            // 
            this.txt_titulo.Location = new System.Drawing.Point(206, 66);
            this.txt_titulo.MaxLength = 30;
            this.txt_titulo.Name = "txt_titulo";
            this.txt_titulo.Size = new System.Drawing.Size(176, 20);
            this.txt_titulo.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(112, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Título";
            // 
            // txt_isbn
            // 
            this.txt_isbn.Location = new System.Drawing.Point(206, 26);
            this.txt_isbn.MaxLength = 20;
            this.txt_isbn.Name = "txt_isbn";
            this.txt_isbn.Size = new System.Drawing.Size(176, 20);
            this.txt_isbn.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(112, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "ISBN";
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.button1.Location = new System.Drawing.Point(43, 331);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 83);
            this.button1.TabIndex = 18;
            this.button1.Text = "Guardar";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Location = new System.Drawing.Point(259, 331);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 83);
            this.button2.TabIndex = 19;
            this.button2.Text = "Cancelar";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // f_editar_livro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ckb_disponivel);
            this.Controls.Add(this.dtp_data_entrada);
            this.Controls.Add(this.cmb_tipo);
            this.Controls.Add(this.txt_estado);
            this.Controls.Add(this.txt_autor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_titulo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_isbn);
            this.Controls.Add(this.label1);
            this.Name = "f_editar_livro";
            this.Text = "f_editar_livro";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.CheckBox ckb_disponivel;
        public System.Windows.Forms.DateTimePicker dtp_data_entrada;
        public System.Windows.Forms.ComboBox cmb_tipo;
        public System.Windows.Forms.TextBox txt_estado;
        public System.Windows.Forms.TextBox txt_autor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txt_titulo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        public System.Windows.Forms.TextBox txt_isbn;
    }
}