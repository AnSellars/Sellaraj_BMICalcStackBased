using Sellaraj_BMICalculatorStackBased;

namespace Sellaraj_BMICalcStackBased
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            double weight = 90;
            double height = 50;
            string gender = "";
            MainPage = new NavigationPage(new InputPage(height, weight, gender));
        }

     
    }
}