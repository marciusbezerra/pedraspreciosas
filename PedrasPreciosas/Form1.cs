using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Configuration;
using PedrasPreciosas.Properties;
using System.IO;

namespace PedrasPreciosas
{
    public partial class Form1 : Form
    {

        private DataSet ds;
        private OleDbDataAdapter da;
        private BindingManagerBase bm;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.Listagem' table. You can move, or remove it, as needed.
            this.listagemTableAdapter.Fill(this.dataSet1.Listagem);
            ds = new DataSet();

            string selectCmd = "SELECT Codigo, Titulo, Descricao, DescricaoFoto, Foto FROM Listagem order by Titulo";
            da = new OleDbDataAdapter(selectCmd, Settings.Default.acessoBD);
            da.FillSchema(ds, SchemaType.Source, "Listagem");
            da.Fill(ds, "Listagem");

            txCodigo.DataBindings.Add("Text", ds, "Listagem.Codigo");
            txTitulo.DataBindings.Add("Text", ds, "Listagem.Titulo");
            txDescricao.DataBindings.Add("Text", ds, "Listagem.Descricao");
            txDescFoto.DataBindings.Add("Text", ds, "Listagem.DescricaoFoto");

            bm = this.BindingContext[ds, ds.Tables[0].TableName];

            bm.PositionChanged += new EventHandler(bm_PositionChanged);
            bm_PositionChanged(null, null);
        }

        void bm_PositionChanged(object sender, EventArgs e)
        {
            int codigo = 0;
            int.TryParse(ds.Tables["Listagem"].Rows[bm.Position]["Codigo"].ToString(), out codigo);

            string arq = Application.StartupPath + "\\Imagens\\" + codigo.ToString() + ".jpg";

            if (File.Exists(arq))
            {
                picFoto.Image = Image.FromFile(arq);
            }
            else
                picFoto.Image = null;
        }

        private void btPri_Click(object sender, EventArgs e)
        {
            bm.Position = 0;
        }

        private void btAnt_Click(object sender, EventArgs e)
        {
            bm.Position -= 1;
        }

        private void btPro_Click(object sender, EventArgs e)
        {
            bm.Position += 1;
        }

        private void btUlt_Click(object sender, EventArgs e)
        {
            bm.Position = bm.Count - 1;
        }

        private void btFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void listagemBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.listagemBindingSource.EndEdit();
            this.listagemTableAdapter.Update(this.dataSet1.Listagem);

        }

        private void btGerar_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">");
            sb.AppendLine("<html xmlns=\"http://www.w3.org/1999/xhtml\">");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=iso-8859-1\" />");
            sb.AppendLine("<title>Untitled Document</title>");
            sb.AppendLine("<style type=\"text/css\">");
            sb.AppendLine("<!--");
            sb.AppendLine(".TituloRelatorio {");
            sb.AppendLine("	font-family: Verdana, Arial, Helvetica, sans-serif;");
            sb.AppendLine("	font-weight: bold;");
            sb.AppendLine("	font-size: 12px;");
            sb.AppendLine("}");
            sb.AppendLine(".TituloPedra {");
            sb.AppendLine("	font-family: Verdana, Arial, Helvetica, sans-serif;");
            sb.AppendLine("	font-weight: bold;");
            sb.AppendLine("	font-size: 10px;");
            sb.AppendLine("}");
            sb.AppendLine(".Descricao {");
            sb.AppendLine("	font-family: Verdana, Arial, Helvetica, sans-serif;");
            sb.AppendLine("	font-weight: normal;");
            sb.AppendLine("	font-size: 10px;");
            sb.AppendLine("}");
            sb.AppendLine(".DescricaoFoto {");
            sb.AppendLine("	font-family: Verdana, Arial, Helvetica, sans-serif;");
            sb.AppendLine("	font-weight: normal;");
            sb.AppendLine("	font-size: 6px;");
            sb.AppendLine("}");
            sb.AppendLine("-->");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<p class=\"TituloRelatorio\">PEDRAS PRECIOSAS / MIN&Eacute;RIOS</p>");

            for (int i = 0; i < bm.Count; i++)
            {
                bm.Position = i;
                sb.AppendFormat("<table width=\"100%\">\n");
                sb.AppendFormat("  <tr>\n");
                sb.AppendFormat("    <td colspan=\"2\" class=\"TituloPedra\" bgcolor=\"#A6CAF0\">{0}</td>\n", ds.Tables["Listagem"].Rows[bm.Position]["Titulo"].ToString().ToUpper());
                sb.AppendFormat("  </tr>\n");
                sb.AppendFormat("  <tr>");
                if (picFoto.Image != null)
                {
                    sb.AppendFormat("    <td><table width=\"10%\">\n");
                    sb.AppendFormat("      <tr>\n");
                    sb.AppendFormat("        <td><img src=\"{0}.jpg\" width=\"150\" align=\"absmiddle\" /></td>\n", ds.Tables["Listagem"].Rows[bm.Position]["Codigo"].ToString());
                    sb.AppendFormat("      </tr>\n");
                    sb.AppendFormat("      <tr>\n");
                    sb.AppendFormat("        <td class=\"DescricaoFoto\">{0}</td>\n", ds.Tables["Listagem"].Rows[bm.Position]["DescricaoFoto"].ToString());
                    sb.AppendFormat("      </tr>\n");
                    sb.AppendFormat("    </table>\n");
                    sb.AppendFormat("      </td>\n");
                }
                sb.AppendFormat("    <td width=\"100%\"><span class=\"Descricao\">{0}</span></td>\n", ds.Tables["Listagem"].Rows[bm.Position]["Descricao"].ToString().Replace("\n","<br />"));
                sb.AppendFormat("  </tr>\n");
                sb.AppendFormat("</table>\n");                
            }

            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            txHtml.Text = sb.ToString();
        }
    }
}