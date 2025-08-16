namespace ConversorTextoNumero
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            int numero;

            try
            {
                numero = int.Parse(txtEntrada.Text);
                lblResultado.Text = "Resultado: " + numero.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro: Digite apenas números inteiros.",
                                "Erro de Formato",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro inesperado: " + ex.Message,
                                "Erro",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            finally
            {
                MessageBox.Show("Conversão encerrada.",
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }
    }
    
}
