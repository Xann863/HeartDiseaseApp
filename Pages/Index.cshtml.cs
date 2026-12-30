using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HeartDiseaseApp.Pages;

public sealed class IndexModel : PageModel
{
    private static readonly string[] Columns =
    [
        "Age",
        "Gender",
        "Blood Pressure",
        "Cholesterol Level",
        "Exercise Habits",
        "Smoking",
        "Family Heart Disease",
        "Diabetes",
        "BMI",
        "High Blood Pressure",
        "Low HDL Cholesterol",
        "High LDL Cholesterol",
        "Alcohol Consumption",
        "Stress Level",
        "Sleep Hours",
        "Sugar Consumption",
        "Triglyceride Level",
        "Fasting Blood Sugar",
        "CRP Level",
        "Homocysteine Level"
    ];

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<IndexModel> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    [BindProperty]
    public HeartRiskInput Input { get; set; } = new();

    public PredictionResult? Result { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var endpointUrl = _configuration["AzureMl:EndpointUrl"];
        var apiKey = _configuration["AzureMl:ApiKey"];
        var deploymentName = _configuration["AzureMl:DeploymentName"];

        if (string.IsNullOrWhiteSpace(endpointUrl) || string.IsNullOrWhiteSpace(apiKey))
        {
            Result = new PredictionResult
            {
                Success = false,
                ErrorMessage = "Не задано AzureMl:EndpointUrl або AzureMl:ApiKey у конфігурації."
            };
            return Page();
        }

        object[] row =
        [
            Input.Age,
            Input.Gender,
            Input.BloodPressure,
            Input.CholesterolLevel,
            Input.ExerciseHabits,
            Input.Smoking,
            Input.FamilyHeartDisease,
            Input.Diabetes,
            Input.Bmi,
            Input.HighBloodPressure,
            Input.LowHdlCholesterol,
            Input.HighLdlCholesterol,
            Input.AlcoholConsumption,
            Input.StressLevel,
            Input.SleepHours,
            Input.SugarConsumption,
            Input.TriglycerideLevel,
            Input.FastingBloodSugar,
            Input.CrpLevel,
            Input.HomocysteineLevel
        ];

        var payload = new
        {
            input_data = new
            {
                columns = Columns,
                index = new[] { 0 },
                data = new[] { row }
            },
            @params = new { }
        };

        var jsonBody = JsonSerializer.Serialize(payload);
        var client = _httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(30);

        using var request = new HttpRequestMessage(HttpMethod.Post, endpointUrl)
        {
            Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        if (!string.IsNullOrWhiteSpace(deploymentName))
        {
            request.Headers.Add("azureml-model-deployment", deploymentName);
        }

        try
        {
            using var response = await client.SendAsync(request, cancellationToken);
            var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Azure ML повернув {StatusCode}: {Body}",
                    response.StatusCode,
                    responseText);

                Result = new PredictionResult
                {
                    Success = false,
                    RawJson = responseText,
                    ErrorMessage = $"Помилка запиту до Azure ML ({(int)response.StatusCode} {response.ReasonPhrase})."
                };
                return Page();
            }

            Result = new PredictionResult
            {
                Success = true,
                PredictedLabel = TryExtractLabel(responseText),
                RawJson = FormatJson(responseText)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка під час виклику Azure ML Endpoint");
            Result = new PredictionResult
            {
                Success = false,
                ErrorMessage = $"Не вдалося отримати відповідь від Azure ML: {ex.Message}"
            };
        }

        return Page();
    }

    private static string? TryExtractLabel(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
            {
                var first = root[0];
                if (first.ValueKind == JsonValueKind.Object)
                {
                    foreach (var key in new[] { "Scored Labels", "scored_label", "prediction", "label", "class" })
                    {
                        if (first.TryGetProperty(key, out var prop))
                        {
                            return prop.ToString();
                        }
                    }
                }
                return first.ToString();
            }

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var key in new[] { "Results", "results", "predictions" })
                {
                    if (root.TryGetProperty(key, out var arr) &&
                        arr.ValueKind == JsonValueKind.Array &&
                        arr.GetArrayLength() > 0)
                    {
                        return arr[0].ToString();
                    }
                }
            }
        }
        catch (JsonException)
        {
            return null;
        }

        return null;
    }

    private static string FormatJson(string rawJson)
    {
        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            return JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (JsonException)
        {
            return rawJson;
        }
    }

    public sealed class HeartRiskInput
    {
        [Range(0, 120)]
        [Display(Name = "Вік (Age)")]
        public double Age { get; set; } = 45;

        [Required]
        [Display(Name = "Стать (Gender)")]
        public string Gender { get; set; } = "Male";

        [Range(40, 300)]
        [Display(Name = "Артеріальний тиск (Blood Pressure)")]
        public double BloodPressure { get; set; } = 120;

        [Range(50, 600)]
        [Display(Name = "Рівень холестерину (Cholesterol Level)")]
        public double CholesterolLevel { get; set; } = 200;

        [Required]
        [Display(Name = "Звички тренувань (Exercise Habits)")]
        public string ExerciseHabits { get; set; } = "Moderate";

        [Required]
        [Display(Name = "Куріння (Smoking)")]
        public string Smoking { get; set; } = "No";

        [Required]
        [Display(Name = "Спадкові хвороби серця (Family Heart Disease)")]
        public string FamilyHeartDisease { get; set; } = "No";

        [Required]
        [Display(Name = "Діабет (Diabetes)")]
        public string Diabetes { get; set; } = "No";

        [Range(10, 80)]
        [Display(Name = "Індекс маси тіла (BMI)")]
        public double Bmi { get; set; } = 24.5;

        [Required]
        [Display(Name = "Високий тиск (High Blood Pressure)")]
        public string HighBloodPressure { get; set; } = "No";

        [Required]
        [Display(Name = "Низький HDL (Low HDL Cholesterol)")]
        public string LowHdlCholesterol { get; set; } = "No";

        [Required]
        [Display(Name = "Високий LDL (High LDL Cholesterol)")]
        public string HighLdlCholesterol { get; set; } = "No";

        [Required]
        [Display(Name = "Вживання алкоголю (Alcohol Consumption)")]
        public string AlcoholConsumption { get; set; } = "Low";

        [Required]
        [Display(Name = "Рівень стресу (Stress Level)")]
        public string StressLevel { get; set; } = "Medium";

        [Range(0, 24)]
        [Display(Name = "Години сну (Sleep Hours)")]
        public double SleepHours { get; set; } = 7.0;

        [Required]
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

    public sealed class PredictionResult
    {
        public bool Success { get; init; }
        public string? PredictedLabel { get; init; }
        public string RawJson { get; init; } = string.Empty;
        public string? ErrorMessage { get; init; }
    }
}
