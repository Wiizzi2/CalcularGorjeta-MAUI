using System.Diagnostics;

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
            try
            {
                double refeicao = Double.Parse(RefeicaoEntry.Text);
                double gorjetaporcent = Double.Parse(GorjetaPorcentEntry.Text);
                int pessoas = Int32.Parse(QtdPessoasEntry.Text);
                double gorjeta = refeicao * (gorjetaporcent / 100);
                double valorTotal = refeicao + gorjeta;
                double ValorPorPessoa = valorTotal / pessoas;

                Calculadora calculadora = new Calculadora();
                calculadora.DividirPorPessoa();


                GorjetaEntry.Text = gorjeta.ToString("C");
                ValorTotalEntry.Text = valorTotal.ToString("C");
                ValorPorPessoaEntry.Text = ValorPorPessoa.ToString("C");
            }
            catch (Exception ex) 
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            double novoValor = e.NewValue;
            int valor_grojeta = (int)Math.Round(novoValor);
            GorjetaPorcentEntry.Text = valor_grojeta.ToString();
        }
    }
}
