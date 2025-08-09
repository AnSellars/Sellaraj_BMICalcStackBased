namespace Sellaraj_BMICalculatorStackBased;

public partial class HealthRecPage : ContentPage
{
    string category;
    double height;
    double weight;
    string gender;

    public HealthRecPage(string category, double height, double weight, string gender)
    {

        InitializeComponent();
        this.category = category;
        this.height = height;
        this.weight = weight;
        this.gender = gender;
        string recs = "";
        if (category == "underweight")
        {
            recs = "Increase calorie intake with nutrient-rich foods. Incorporate strength training to build muscle mass. Consult a nutritionist if needed.";
        }
        else if (category == "normal weight")
        {
            recs = "Maintain a balanced diet with proteins, healthy fats, and fiber. Stay physically active with at least 150 minutes of exercise per week. Keep regular check-ups to monitor overall health.";
        }
        else if (category == "overweight")
        {
            recs = "Reduce processed foods and focus on portion control. Engage in regular aerobic exercises and strength training. Drink plenty of water and track your progress.";
        }
        else
        {
            recs = "Consult a doctor for personalized guidance. Start with low-impact exercises. Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes. Avoid sugary drinks and maintain a consistent sleep schedule.";
        }

        RecsLabel.Text = recs;

    }


    private void BtnCalculateBMI_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new BMIPage(height, weight, gender));
    }
    private void InputBtn_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new InputPage(height, weight, gender));
    }
}
