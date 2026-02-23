using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;

namespace BMI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty] private string heightText = "";
    [ObservableProperty] private string weightText = "";
    [ObservableProperty] private string bmiValue = "";
    [ObservableProperty] private string category = "";
    [ObservableProperty] private bool isResultVisible;

    [RelayCommand]
    private void Calculate()
    {
        if (!double.TryParse(HeightText, NumberStyles.Float, CultureInfo.InvariantCulture, out double height) ||
            !double.TryParse(WeightText, NumberStyles.Float, CultureInfo.InvariantCulture, out double weight) ||
            height <= 0 || weight <= 0)
        {
            BmiValue = "Invalid input";
            Category = "";
            IsResultVisible = true;
            return;
        }

        double bmi = weight / Math.Pow(height, 2);
        BmiValue = bmi.ToString("F1", CultureInfo.InvariantCulture);
        Category = GetCategory(bmi);
        IsResultVisible = true;
    }

    private string GetCategory(double bmi) => bmi switch
    {
        < 18.5 => "Underweight",
        < 25 => "Healthy",
        < 30 => "Overweight",
        <= 34.9 => "Obesity Class I",
        <= 39.9 => "Obesity Class II",
        _ => "Obesity Class III"
    };
}