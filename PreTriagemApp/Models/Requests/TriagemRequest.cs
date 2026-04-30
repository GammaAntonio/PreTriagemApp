namespace PreTriagemApp.Models.Requests;

public class TriagemRequest
{
    public int Age { get; set; }
    public string Fever { get; set; } = "Não";
    public int Pain { get; set; }
    public string? BloodPressure { get; set; }
    public string? Gender { get; set; }
    public string? ChronicDisease { get; set; }
    public string? ContinuousMedication { get; set; }

    public bool Headache { get; set; }
    public bool StuffyNose { get; set; }
    public bool RunnyNose { get; set; }
    public bool Sneezing { get; set; }
    public bool SoreThroat { get; set; }
    public bool Hoarseness { get; set; }
    public bool Cough { get; set; }
    public bool Wheezing { get; set; }
    public bool EarPain { get; set; }
    public bool FacialPain { get; set; }
    public bool ShortnessOfBreath { get; set; }
    public bool ChestPain { get; set; }

    public bool Nausea { get; set; }
    public bool Vomiting { get; set; }
    public bool Diarrhea { get; set; }
    public bool AbdominalPain { get; set; }

    public bool BurningUrination { get; set; }
    public bool FrequentUrination { get; set; }

    public bool SkinRash { get; set; }
    public bool Itching { get; set; }
    public bool SwellingFaceLips { get; set; }

    public bool BackPain { get; set; }
    public bool JointPain { get; set; }

    public bool BlurredVision { get; set; }
    public bool EyePain { get; set; }

    public bool Dizziness { get; set; }
    public bool Fainting { get; set; }
    public bool Confusion { get; set; }
    public bool WeaknessOneSide { get; set; }

}