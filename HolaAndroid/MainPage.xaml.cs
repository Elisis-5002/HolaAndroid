namespace HolaAndroid
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        

        
        /*private void Reinciar(object? sender, EventArgs e)
        {
            count = -1;
            OnCounterClicked(null, null);
        }
        */

        private void OnCalcularClick(object? sender, EventArgs e)
        {
            try
            {
                int num1 = int.Parse(Numero1.Text);
                int num2 = int.Parse(Numero2.Text);

                int res = num1 + num2;
                ResultadoLabel.Text = res.ToString(); 
            }catch(FormatException )
            {
                ResultadoLabel.Text = "Error, ingrese solo numeros enteros"; 

            }
        }

    }
}
