namespace Bhaskara
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void CalcularRaizes(object? sender, EventArgs e)
        {
            double a;
            double b;
            double c;

            bool valorAValido = double.TryParse(entradaA.Text, out a);
            bool valorBValido = double.TryParse(entradaB.Text, out b);
            bool valorCValido = double.TryParse(entradaC.Text, out c);

            if (valorAValido == false ||
                valorBValido == false ||
                valorCValido == false)
            {
                resultadoDelta.Text = "";
                resultadoRaizes.Text = "Preencha todos os campos com números.";
                return;
            }

            if (a == 0)
            {
                resultadoDelta.Text = "";
                resultadoRaizes.Text = "O valor de A deve ser diferente de zero.";
                return;
            }

            double delta = (b * b) - (4 * a * c);

            resultadoDelta.Text = "Delta = " + delta;

            if (delta < 0)
            {
                resultadoRaizes.Text = "A equação não possui raízes reais.";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);

                resultadoRaizes.Text = "X = " + x;
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                resultadoRaizes.Text = "X1 = " + x1 +
                                       "\nX2 = " + x2;
            }
        }
    }
}