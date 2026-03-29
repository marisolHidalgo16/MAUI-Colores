namespace Colores
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            var rojo = sldRojo.Value;
            var verde = sldVerde.Value;
            var azul = sldAzul.Value;

            Color color = Color.FromRgb(rojo, verde, azul);

            SetColor(color);
        }

        private void SetColor(Color color)
        {
            Container.Background = color;
            lblHex.Text = "HEX Valor " + color.ToHex();
            btnRandom.Background = color;
        }

        private void btnRandom_Clicked(object sender, EventArgs e)
        {
            var random = new Random();

            var colorRandom = Color.FromRgb(
                random.Next(0,256),
                random.Next(0, 256),
                random.Next(0, 256)
                );

            SetColor(colorRandom);

            sldRojo.Value = colorRandom.Red;
            sldVerde.Value = colorRandom.Green;
            sldAzul.Value = colorRandom.Blue;
        }
    }
}
