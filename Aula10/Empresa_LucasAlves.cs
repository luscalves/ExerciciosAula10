using ReaLTaiizor.Forms;

namespace Aula10
{
    public partial class Empresa_LucasAlves : MaterialForm
    {
        public Empresa_LucasAlves()
        {
            InitializeComponent();
        }
        Empresa e1, e2;


        private void btnCadastro_Click(object sender, EventArgs e)
        {
            if (e1 == null)
            {
                e1 = new Empresa();
                e1.Nome = txtEmpresa.Text;
                e1.Valor = double.Parse(txtValor.Text);
                e1.End = txtEnd.Text;
                e1.Cidade = txtCidade.Text;
                e1.Estado = txtEstado.Text;
                e1.QtdFunc = int.Parse(txtFunc.Text);

                txtEmpresa.Clear();
                txtValor.Clear();
                txtEnd.Clear();
                txtCidade.Clear();
                txtEstado.Clear();
                txtFunc.Clear();

            }
            else
            {
                e2 = new Empresa(txtEmpresa.Text, txtEnd.Text, txtCidade.Text, txtCidade.Text, double.Parse(txtValor.Text), int.Parse(txtFunc.Text));
                txtEmpresa.Clear();
                txtValor.Clear();
                txtEnd.Clear();
                txtCidade.Clear();
                txtEstado.Clear();
                txtFunc.Clear();
            }
        }

        private void btnPatrimonio_Click(object sender, EventArgs e)
        {
            if (e1.Valor > e2.Valor)
            {
                MessageBox.Show (e1.imprimir(), "Informações da Empresa: ");
            }else
            {
                MessageBox.Show(e2.imprimir(), "Informações da Empresa: ");
            }
        }
    }
}
