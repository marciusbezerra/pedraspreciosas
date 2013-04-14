namespace PedrasPreciosas
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txTitulo = new System.Windows.Forms.TextBox();
            this.txDescricao = new System.Windows.Forms.TextBox();
            this.txDescFoto = new System.Windows.Forms.TextBox();
            this.btPri = new System.Windows.Forms.Button();
            this.btAnt = new System.Windows.Forms.Button();
            this.btPro = new System.Windows.Forms.Button();
            this.btUlt = new System.Windows.Forms.Button();
            this.btFechar = new System.Windows.Forms.Button();
            this.picFoto = new System.Windows.Forms.PictureBox();
            this.txCodigo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dataSet1 = new PedrasPreciosas.DataSet1();
            this.listagemBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.listagemTableAdapter = new PedrasPreciosas.DataSet1TableAdapters.ListagemTableAdapter();
            this.btGerar = new System.Windows.Forms.Button();
            this.txHtml = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.listagemBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Título";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Descrição";
            // 
            // txTitulo
            // 
            this.txTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txTitulo.Location = new System.Drawing.Point(100, 39);
            this.txTitulo.Name = "txTitulo";
            this.txTitulo.ReadOnly = true;
            this.txTitulo.Size = new System.Drawing.Size(270, 20);
            this.txTitulo.TabIndex = 3;
            // 
            // txDescricao
            // 
            this.txDescricao.Location = new System.Drawing.Point(100, 65);
            this.txDescricao.Multiline = true;
            this.txDescricao.Name = "txDescricao";
            this.txDescricao.ReadOnly = true;
            this.txDescricao.Size = new System.Drawing.Size(270, 223);
            this.txDescricao.TabIndex = 4;
            // 
            // txDescFoto
            // 
            this.txDescFoto.Location = new System.Drawing.Point(376, 268);
            this.txDescFoto.Name = "txDescFoto";
            this.txDescFoto.ReadOnly = true;
            this.txDescFoto.Size = new System.Drawing.Size(288, 20);
            this.txDescFoto.TabIndex = 5;
            // 
            // btPri
            // 
            this.btPri.Location = new System.Drawing.Point(176, 294);
            this.btPri.Name = "btPri";
            this.btPri.Size = new System.Drawing.Size(75, 23);
            this.btPri.TabIndex = 6;
            this.btPri.Text = "|<<";
            this.btPri.UseVisualStyleBackColor = true;
            this.btPri.Click += new System.EventHandler(this.btPri_Click);
            // 
            // btAnt
            // 
            this.btAnt.Location = new System.Drawing.Point(257, 294);
            this.btAnt.Name = "btAnt";
            this.btAnt.Size = new System.Drawing.Size(75, 23);
            this.btAnt.TabIndex = 7;
            this.btAnt.Text = "<<";
            this.btAnt.UseVisualStyleBackColor = true;
            this.btAnt.Click += new System.EventHandler(this.btAnt_Click);
            // 
            // btPro
            // 
            this.btPro.Location = new System.Drawing.Point(338, 294);
            this.btPro.Name = "btPro";
            this.btPro.Size = new System.Drawing.Size(75, 23);
            this.btPro.TabIndex = 8;
            this.btPro.Text = ">>";
            this.btPro.UseVisualStyleBackColor = true;
            this.btPro.Click += new System.EventHandler(this.btPro_Click);
            // 
            // btUlt
            // 
            this.btUlt.Location = new System.Drawing.Point(419, 294);
            this.btUlt.Name = "btUlt";
            this.btUlt.Size = new System.Drawing.Size(75, 23);
            this.btUlt.TabIndex = 9;
            this.btUlt.Text = ">>|";
            this.btUlt.UseVisualStyleBackColor = true;
            this.btUlt.Click += new System.EventHandler(this.btUlt_Click);
            // 
            // btFechar
            // 
            this.btFechar.Location = new System.Drawing.Point(523, 294);
            this.btFechar.Name = "btFechar";
            this.btFechar.Size = new System.Drawing.Size(75, 23);
            this.btFechar.TabIndex = 10;
            this.btFechar.Text = "Fechar";
            this.btFechar.UseVisualStyleBackColor = true;
            this.btFechar.Click += new System.EventHandler(this.btFechar_Click);
            // 
            // picFoto
            // 
            this.picFoto.Location = new System.Drawing.Point(376, 12);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(288, 250);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 11;
            this.picFoto.TabStop = false;
            // 
            // txCodigo
            // 
            this.txCodigo.Location = new System.Drawing.Point(100, 12);
            this.txCodigo.Name = "txCodigo";
            this.txCodigo.ReadOnly = true;
            this.txCodigo.Size = new System.Drawing.Size(31, 20);
            this.txCodigo.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(46, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Código";
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // listagemBindingSource
            // 
            this.listagemBindingSource.DataMember = "Listagem";
            this.listagemBindingSource.DataSource = this.dataSet1;
            // 
            // listagemTableAdapter
            // 
            this.listagemTableAdapter.ClearBeforeFill = true;
            // 
            // btGerar
            // 
            this.btGerar.Location = new System.Drawing.Point(13, 294);
            this.btGerar.Name = "btGerar";
            this.btGerar.Size = new System.Drawing.Size(75, 23);
            this.btGerar.TabIndex = 14;
            this.btGerar.Text = "Gerar...";
            this.btGerar.UseVisualStyleBackColor = true;
            this.btGerar.Click += new System.EventHandler(this.btGerar_Click);
            // 
            // txHtml
            // 
            this.txHtml.Location = new System.Drawing.Point(13, 324);
            this.txHtml.Multiline = true;
            this.txHtml.Name = "txHtml";
            this.txHtml.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txHtml.Size = new System.Drawing.Size(647, 410);
            this.txHtml.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 746);
            this.Controls.Add(this.txHtml);
            this.Controls.Add(this.btGerar);
            this.Controls.Add(this.txCodigo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.picFoto);
            this.Controls.Add(this.btFechar);
            this.Controls.Add(this.btUlt);
            this.Controls.Add(this.btPro);
            this.Controls.Add(this.btAnt);
            this.Controls.Add(this.btPri);
            this.Controls.Add(this.txDescFoto);
            this.Controls.Add(this.txDescricao);
            this.Controls.Add(this.txTitulo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(680, 780);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.listagemBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txTitulo;
        private System.Windows.Forms.TextBox txDescricao;
        private System.Windows.Forms.TextBox txDescFoto;
        private System.Windows.Forms.Button btPri;
        private System.Windows.Forms.Button btAnt;
        private System.Windows.Forms.Button btPro;
        private System.Windows.Forms.Button btUlt;
        private System.Windows.Forms.Button btFechar;
        private System.Windows.Forms.PictureBox picFoto;
        private System.Windows.Forms.TextBox txCodigo;
        private System.Windows.Forms.Label label4;
        private DataSet1 dataSet1;
        private System.Windows.Forms.BindingSource listagemBindingSource;
        private PedrasPreciosas.DataSet1TableAdapters.ListagemTableAdapter listagemTableAdapter;
        private System.Windows.Forms.Button btGerar;
        private System.Windows.Forms.TextBox txHtml;
    }
}

