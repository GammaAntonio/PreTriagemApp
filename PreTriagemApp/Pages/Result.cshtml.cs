using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PreTriagemApp.Pages;

public class ResultModel : PageModel
{
    public string Urgency { get; set; } = "BAIXA";
    public string Specialty { get; set; } = "Clínica Geral";
    public string Hint { get; set; } = "";
    public string Topic { get; set; } = "geral";
    public string ClinicSuggestion { get; set; } = "";

    public List<string> SpecificTips { get; set; } = new();
    public List<string> WhenToSeekCare { get; set; } = new();

    public void OnGet(string urgency, string specialty, string topic, string hint, string clinicSuggestion)
    {
        Urgency = string.IsNullOrWhiteSpace(urgency) ? "BAIXA" : urgency;
        Specialty = string.IsNullOrWhiteSpace(specialty) ? "Clínica Geral" : specialty;
        Hint = hint ?? "";
        Topic = string.IsNullOrWhiteSpace(topic) ? "geral" : topic;
        ClinicSuggestion = clinicSuggestion ?? "";

        BuildTips();
    }

    private void BuildTips()
    {
        WhenToSeekCare = new()
        {
            "Dor no peito forte ou falta de ar importante.",
            "Desmaio, confusão ou fraqueza em um lado do corpo.",
            "Febre alta persistente ou piora rápida."
        };

        SpecificTips = Topic switch
        {
            "emergencia" => new()
            {
                "Procure atendimento imediato.",
                "Evite se deslocar sozinho se estiver muito mal.",
                "Leve documentos e informe sintomas principais."
            },

            "cardio" => new()
            {
                "Evite esforço físico até avaliação.",
                "Observe se há dor no peito, falta de ar ou palpitações.",
                "Pressão alta persistente deve ser avaliada."
            },

            "respiratorio" => new()
            {
                "Descanso e hidratação ajudam.",
                "Evite fumaça, poeira e cheiros fortes.",
                "Procure avaliação se durar muitos dias ou piorar."
            },

            "gastro" => new()
            {
                "Hidratação é essencial.",
                "Prefira alimentos leves.",
                "Observe sinais de desidratação."
            },

            "urinario" => new()
            {
                "Beba água ao longo do dia, se não houver restrição médica.",
                "Observe ardor, dor ou aumento da frequência urinária.",
                "Procure avaliação se houver febre ou piora."
            },

            "pele" => new()
            {
                "Evite produtos irritantes.",
                "Não coce a região.",
                "Observe se a irritação se espalha."
            },

            "olhos" => new()
            {
                "Evite coçar os olhos.",
                "Reduza esforço visual se houver desconforto.",
                "Alteração visual nova merece avaliação."
            },

            "ortopedia" => new()
            {
                "Evite esforço excessivo.",
                "Observe se a dor tem relação com postura ou impacto.",
                "Procure avaliação se houver limitação de movimento."
            },

            "neuro" => new()
            {
                "Observe duração e intensidade dos sintomas.",
                "Hidratação e descanso podem ajudar em queixas leves.",
                "Procure avaliação se houver piora ou sintomas novos."
            },

            _ => new()
            {
                "Observe evolução dos sintomas.",
                "Procure clínica geral se persistir."
            }
        };
    }
}