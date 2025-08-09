using Microsoft.Maui.Controls.Platform;

namespace Sellaraj_BMICalculatorStackBased
{
    public partial class InputPage : ContentPage
    {
        double weight = 90;
        double height = 50;
        string gender = "";


        public InputPage(double height, double weight, string gender)
        {
            InitializeComponent();
            this.height = height;
            this.weight = weight;
            this.gender = gender;
        }

        private void MaleTapped(object sender, TappedEventArgs args)
        {
            gender = "male";
        }

        private void FemaleTapped(object sender, TappedEventArgs args)
        {
            gender = "female";
        }



        private void OnWeightSliderChanged(object sender, EventArgs e)
        {
            weight = ((Slider)sender).Value;
        }

        private void OnHeightSliderChanged(object sender, EventArgs e)
        {
            height = ((Slider)sender).Value;
        }

        private void BtnCalculateBMI_Clicked(object sender, EventArgs e)
        {
            //   DisplayAlert("The Area of Rectangle is: ", area.ToString() + " inches", "Ok");
            Navigation.PushAsync(new BMIPage(height, weight, gender));
        }

        //public async Task DisplayPopupAsync(string category, string recs)
        //{
        //    await DisplayAlert("Your calculated BMI results are:", "Gender: " + gender + "\nBMI: " + BMI + "\nHealth Status: " + category + "\nReccomendations: \n" + recs, "OK");

        //}
    }
}
