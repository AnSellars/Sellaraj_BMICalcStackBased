
namespace Sellaraj_BMICalculatorStackBased;

public partial class BMIPage : ContentPage
{
    double height;
    double weight;
    double BMI = 0;
    string gender;
    string category = "";

    public BMIPage(double height, double weight, string gender)
    {
        InitializeComponent();
        this.height = height;
        this.weight = weight;
        this.gender = gender;
        this.category = category;

        BMI = (weight * 703) / (height * height);
        if (gender == "male")
        {
            if (BMI < 18.5)
            {
                category = "underweight";
            }
            else if (25 > BMI && BMI >= 18.5)
            {
                category = "normal weight";
            }
            else if (30 > BMI && BMI >= 25)
            {
                category = "overweight";
            }
            else
            {
                category = "obese";
            }
        }
        else
        {
            if (BMI < 18)
            {
                category = "underweight";
            }
            else if (24 > BMI && BMI >= 18)
            {
                category = "normal weight";
            }
            else if (29 > BMI && BMI >= 24)
            {
                category = "overweight";
            }
            else
            {
                category = "obese";
            }
        }
        BMILabel.Text = category;
        CalcLabel.Text = BMI.ToString();
    }
    
    //private void CalcBtn_clicked(object sender, EventArgs e)
    //{
        
    //}
    private void InputBtn_Clicked(object sender, EventArgs e)
    {
        //   DisplayAlert("The Area of Rectangle is: ", area.ToString() + " inches", "Ok");
        Navigation.PushAsync(new InputPage(height, weight, gender));
    }
    private void RecomendationsBtn_Clicked(object sender, EventArgs e)
    {
        //   DisplayAlert("The Area of Rectangle is: ", area.ToString() + " inches", "Ok");
        Navigation.PushAsync(new HealthRecPage(category, height, weight, gender));
    }
}