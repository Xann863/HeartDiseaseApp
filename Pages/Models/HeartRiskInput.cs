using System.ComponentModel.DataAnnotations;

namespace AzureMlClientWeb.Models;

public sealed class HeartRiskInput
{
    [Range(0, 120)]
    [Display(Name = "Вік (Age)")]
    public double Age { get; set; } = 45;

    [Display(Name = "Стать (Gender)")]
    public string Gender { get; set; } = "Male";

    [Display(Name = "Артеріальний тиск (Blood Pressure)")]
    public string BloodPressure { get; set; } = "Normal";

    [Display(Name = "Рівень холестерину (Cholesterol Level)")]
    public string CholesterolLevel { get; set; } = "Normal";

    [Display(Name = "Звички тренувань (Exercise Habits)")]
    public string ExerciseHabits { get; set; } = "Moderate";

    [Display(Name = "Куріння (Smoking)")]
    public string Smoking { get; set; } = "No";

    [Display(Name = "Спадкові хвороби серця (Family Heart Disease)")]
    public string FamilyHeartDisease { get; set; } = "No";

    [Display(Name = "Діабет (Diabetes)")]
    public string Diabetes { get; set; } = "No";

    [Range(10, 80)]
    [Display(Name = "Індекс маси тіла (BMI)")]
    public double Bmi { get; set; } = 24.5;

    [Display(Name = "Високий тиск (High Blood Pressure)")]
    public string HighBloodPressure { get; set; } = "No";

    [Display(Name = "Низький HDL (Low HDL Cholesterol)")]
    public string LowHdlCholesterol { get; set; } = "No";

    [Display(Name = "Високий LDL (High LDL Cholesterol)")]
    public string HighLdlCholesterol { get; set; } = "No";

    [Display(Name = "Вживання алкоголю (Alcohol Consumption)")]
    public string AlcoholConsumption { get; set; } = "Low";

    [Display(Name = "Рівень стресу (Stress Level)")]
    public string StressLevel { get; set; } = "Medium";

    [Range(0, 24)]
    [Display(Name = "Години сну (Sleep Hours)")]
    public double SleepHours { get; set; } = 7.0;

    [Display(Name = "Споживання цукру (Sugar Consumption)")]
    public string SugarConsumption { get; set; } = "Medium";

    [Range(0, 2000)]
    [Display(Name = "Тригліцериди (Triglyceride Level)")]
    public double TriglycerideLevel { get; set; } = 150;

    [Range(0, 500)]
    [Display(Name = "Глюкоза натщесерце (Fasting Blood Sugar)")]
    public double FastingBloodSugar { get; set; } = 95;

    [Range(0, 200)]
    [Display(Name = "Рівень CRP (CRP Level)")]
    public double CrpLevel { get; set; } = 2.5;

    [Range(0, 200)]
    [Display(Name = "Гомоцистеїн (Homocysteine Level)")]
    public double HomocysteineLevel { get; set; } = 10.0;
}
