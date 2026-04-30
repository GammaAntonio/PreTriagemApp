using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PreTriagemApp.Pages;

public class IndexModel : PageModel
{
    [BindProperty] public int Age { get; set; }
    [BindProperty] public string Fever { get; set; } = "Não";
    [BindProperty] public int Pain { get; set; }
    [BindProperty] public string? BloodPressure { get; set; }
    [BindProperty] public string? Gender { get; set; }
    [BindProperty] public string? ChronicDisease { get; set; }
    [BindProperty] public string? ContinuousMedication { get; set; }

    [BindProperty] public bool Headache { get; set; }
    [BindProperty] public bool StuffyNose { get; set; }
    [BindProperty] public bool RunnyNose { get; set; }
    [BindProperty] public bool Sneezing { get; set; }
    [BindProperty] public bool SoreThroat { get; set; }
    [BindProperty] public bool Hoarseness { get; set; }
    [BindProperty] public bool Cough { get; set; }
    [BindProperty] public bool Wheezing { get; set; }
    [BindProperty] public bool EarPain { get; set; }
    [BindProperty] public bool FacialPain { get; set; }
    [BindProperty] public bool ShortnessOfBreath { get; set; }
    [BindProperty] public bool ChestPain { get; set; }

    [BindProperty] public bool Nausea { get; set; }
    [BindProperty] public bool Vomiting { get; set; }
    [BindProperty] public bool Diarrhea { get; set; }
    [BindProperty] public bool AbdominalPain { get; set; }

    [BindProperty] public bool BurningUrination { get; set; }
    [BindProperty] public bool FrequentUrination { get; set; }

    [BindProperty] public bool SkinRash { get; set; }
    [BindProperty] public bool Itching { get; set; }
    [BindProperty] public bool SwellingFaceLips { get; set; }

    [BindProperty] public bool BackPain { get; set; }
    [BindProperty] public bool JointPain { get; set; }

    [BindProperty] public bool BlurredVision { get; set; }
    [BindProperty] public bool EyePain { get; set; }

    [BindProperty] public bool Dizziness { get; set; }
    [BindProperty] public bool Fainting { get; set; }
    [BindProperty] public bool Confusion { get; set; }
    [BindProperty] public bool WeaknessOneSide { get; set; }

    [BindProperty] public string? SelectedAddress { get; set; }
    [BindProperty] public string? Latitude { get; set; }
    [BindProperty] public string? Longitude { get; set; }

    public IActionResult OnPost()
    {
        string topic = "geral";
        string specialty = "Clínica Geral";
        string urgency = (Fever == "Alta" || Pain >= 7) ? "MODERADA" : "BAIXA";
        string hint = "Sem sinais de alerta. Comece por clínica geral.";

        bool emergency =
            Fainting ||
            Confusion ||
            WeaknessOneSide ||
            SwellingFaceLips;

        if (emergency)
        {
            specialty = "Pronto-socorro";
            urgency = "ALTA";
            topic = "emergencia";
            hint = "Você marcou um sinal de alerta. Procure atendimento imediato.";
        }
        else if (ChestPain)
        {
            specialty = "Cardiologia";
            urgency = "ALTA";
            topic = "cardio";
            hint = "Dor no peito exige avaliação urgente, principalmente se for forte ou acompanhada de falta de ar.";
        }
        else if (ShortnessOfBreath || Wheezing)
        {
            specialty = "Pneumologia";
            urgency = "MODERADA";
            topic = "respiratorio";
            hint = "Falta de ar ou chiado no peito pode exigir avaliação respiratória.";
        }
        else if (BurningUrination || FrequentUrination)
        {
            specialty = "Urologia";
            topic = "urinario";
            hint = "Sintomas urinários podem precisar de avaliação com urologia.";
        }
        else if (SkinRash || Itching)
        {
            specialty = "Dermatologia";
            topic = "pele";
            hint = "Sintomas de pele/alergia. Observe gatilhos e evolução.";
        }
        else if (BlurredVision || EyePain)
        {
            specialty = "Oftalmologia";
            urgency = "MODERADA";
            topic = "olhos";
            hint = "Sintomas oculares merecem avaliação, especialmente se forem novos.";
        }
        else if (BackPain || JointPain)
        {
            specialty = "Ortopedia";
            topic = "ortopedia";
            hint = "Dor musculoesquelética. Avalie esforço, postura e duração.";
        }
        else if (Nausea || Vomiting || Diarrhea || AbdominalPain)
        {
            specialty = "Gastroenterologia";
            topic = "gastro";
            hint = "Sintomas gastrointestinais. Observe hidratação e evolução.";
        }
        else if (StuffyNose || RunnyNose || Sneezing || SoreThroat || Hoarseness || EarPain || FacialPain)
        {
            specialty = "Otorrino";
            topic = "respiratorio";
            hint = "Sintomas respiratórios/otorrino. Se persistir ou piorar, procure avaliação.";
        }
        else if (Headache || Dizziness)
        {
            specialty = "Clínica Geral";
            topic = "neuro";
            hint = "Observe evolução. Se persistir ou piorar, procure clínica geral.";
        }

        if (BloodPressure == "Alta" && specialty == "Clínica Geral")
        {
            specialty = "Cardiologia";
            urgency = "MODERADA";
            topic = "cardio";
            hint = "Pressão alta pode exigir avaliação, principalmente se vier com dor, falta de ar ou visão alterada.";
        }

        if (ChronicDisease == "DoencaCardiaca" && specialty == "Clínica Geral")
        {
            specialty = "Cardiologia";
            urgency = "MODERADA";
            topic = "cardio";
            hint = "Histórico de doença cardíaca aumenta a necessidade de avaliação médica.";
        }

        string clinicSuggestion = GetClinicSuggestion(specialty);

        return RedirectToPage("/Result", new
        {
            urgency,
            specialty,
            topic,
            hint,
            clinicSuggestion
        });
    }

    private string GetClinicSuggestion(string specialty)
    {
        Dictionary<string, string> clinics = new()
        {
            ["Pronto-socorro"] = "Santa Casa de Lins - Rua Pedro de Toledo, 486 - Centro, Lins/SP",
            ["Clínica Geral"] = "Dr. Mais Saúde - Rua Pedro de Toledo, 550 - Centro, Lins/SP",
            ["Cardiologia"] = "Dr. Caio Fraga Cardiologista - Rua Pedro de Toledo, 594 - Centro, Lins/SP",
            ["Pneumologia"] = "Hospital Unimed Lins - Rua Luiz Gama, 1677 - Jardim Arapua, Lins/SP",
            ["Gastroenterologia"] = "Clínica do Aparelho Digestivo - Avenida Nicolau Zarvos, 1670 - Jardim Aeroporto, Lins/SP",
            ["Urologia"] = "Hospital Unimed Lins - Rua Luiz Gama, 1677 - Jardim Arapua, Lins/SP",
            ["Dermatologia"] = "Dra. Alessandra Cavicchioli Serra - Rua São Vito, 7 - Labate, Lins/SP",
            ["Oftalmologia"] = "Clínica Kamei Oftalmologia - Rua Luiz Gama, 840 - Centro, Lins/SP",
            ["Ortopedia"] = "Dr. Ramon Moraes - Avenida dos Coroados, 254 - Lins/SP",
            ["Otorrino"] = "Dr. Mais Saúde - Rua Pedro de Toledo, 550 - Centro, Lins/SP"
        };

        return clinics.ContainsKey(specialty)
            ? clinics[specialty]
            : "Procure uma unidade de saúde ou clínica geral em Lins/SP.";
    }
}