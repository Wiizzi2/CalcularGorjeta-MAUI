namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void CalcularGorjetaButton_Clicked(object sender, EventArgs e)
        {
            double refeicao = Double.Parse(RefeicaoEntry.Text);
            double gorjetaporcent = Double.Parse(GorjetaPorcentEntry.Text);
            int pessoas = Int32.Parse(QtdPessoasEntry.Text);
            double gorjeta = refeicao * (gorjetaporcent / 100);
            double valorTotal = refeicao + gorjeta;
            double ValorPorPessoa = valorTotal / pessoas;
            GorjetaEntry.Text = gorjeta.ToString();
            ValorTotalEntry.Text = valorTotal.ToString();
            ValorPorPessoaEntry.Text = ValorPorPessoa.ToString();
        }
    }
}
