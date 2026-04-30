using PreTriagemApp.Models.Enums;
using PreTriagemApp.Models.Requests;
using PreTriagemApp.Models.Responses;
using PreTriagemApp.Services.Interfaces;

namespace PreTriagemApp.Services;

public class TriagemService : ITriagemService
{
    private readonly ILocalService _localService;

    public TriagemService(ILocalService localService)
    {
        _localService = localService;
    }

    public TriagemResult Avaliar(TriagemRequest request)
    {
        var result = new TriagemResult
        {
            Urgency = (request.Fever == "Alta" || request.Pain >= 7)
                ? UrgencyLevel.Moderada
                : UrgencyLevel.Baixa,
            Specialty = "Clínica geral / UBS",
            Topic = TopicType.Geral,
            Hint = "Sem sinais de alerta. Comece por clínica geral/UBS.",
            WarningSigns = new List<string>
            {
                "Dor no peito forte ou falta de ar importante.",
                "Desmaio, confusão ou fraqueza em um lado do corpo.",
                "Febre alta persistente ou piora rápida."
            }
        };

        bool redFlag =
            request.ShortnessOfBreath ||
            request.ChestPain ||
            request.Fainting ||
            request.Confusion ||
            request.WeaknessOneSide ||
            request.SwellingFaceLips;

        if (redFlag)
        {
            result.Urgency = UrgencyLevel.Alta;
            result.Specialty = "Pronto-socorro / emergência";
            result.Topic = TopicType.Emergencia;
            result.Hint = "Você marcou um sinal de alerta. Procure atendimento imediato.";
            result.SpecificTips = new List<string>
            {
                "Evite esperar os sintomas passarem sozinhos.",
                "Procure ajuda imediatamente.",
                "Se possível, vá acompanhado."
            };
            return result;
        }

        bool respiratory =
            request.StuffyNose || request.RunnyNose || request.Sneezing ||
            request.SoreThroat || request.Cough || request.Hoarseness ||
            request.FacialPain || request.EarPain;

        if (respiratory)
        {
            result.Topic = TopicType.Respiratorio;
            result.Specialty = "Clínica geral / Otorrino";
            result.Hint = "Sintomas respiratórios/otorrino. Se persistir ou piorar, procure avaliação.";
            result.SpecificTips = new List<string>
            {
                "Mantenha repouso e hidratação.",
                "Evite fumaça, poeira e ar muito seco.",
                "Procure avaliação se durar muitos dias."
            };
        }

        if (request.Wheezing)
        {
            result.Topic = TopicType.Respiratorio;
            result.Specialty = "Clínica geral / Pneumologia";
            result.Urgency = UrgencyLevel.Moderada;
            result.Hint = "Chiado pode precisar de avaliação, especialmente se voltar com frequência.";
        }

        if (request.Nausea || request.Vomiting || request.Diarrhea || request.AbdominalPain)
        {
            result.Topic = TopicType.Gastro;
            result.Specialty = "Clínica geral / Gastroenterologia";
            result.Hint = "Sintomas gastrointestinais. Observe hidratação e evolução.";
            result.SpecificTips = new List<string>
            {
                "Hidratação é essencial.",
                "Prefira alimentos leves.",
                "Observe sinais de desidratação."
            };
        }

        if (request.BurningUrination || request.FrequentUrination)
        {
            result.Topic = TopicType.Urinario;
            result.Specialty = "Clínica geral / Urologia";
            result.Hint = "Sintomas urinários. Avaliação pode ser necessária para investigar irritação ou infecção.";
            result.SpecificTips = new List<string>
            {
                "Beba água regularmente.",
                "Observe ardor, cheiro forte ou sangue.",
                "Procure avaliação se persistir."
            };
        }

        if (request.SkinRash || request.Itching)
        {
            result.Topic = TopicType.Pele;
            result.Specialty = "Clínica geral / Dermatologia";
            result.Hint = "Sintomas de pele/alergia. Observe gatilhos e evolução.";
            result.SpecificTips = new List<string>
            {
                "Evite coçar a região.",
                "Evite produtos que irritem a pele.",
                "Observe se está se espalhando."
            };
        }

        if (request.BlurredVision || request.EyePain)
        {
            result.Topic = TopicType.Olhos;
            result.Specialty = "Oftalmologia";
            result.Urgency = UrgencyLevel.Moderada;
            result.Hint = "Sintomas oculares merecem avaliação, especialmente se forem novos.";
            result.SpecificTips = new List<string>
            {
                "Evite esforço visual excessivo.",
                "Não use colírios sem orientação.",
                "Procure avaliação se houver piora."
            };
        }

        if (request.BackPain || request.JointPain)
        {
            result.Topic = TopicType.Ortopedia;
            result.Specialty = "Clínica geral / Ortopedia";
            result.Hint = "Dor musculoesquelética. Avalie esforço, postura e duração.";
            result.SpecificTips = new List<string>
            {
                "Evite esforço excessivo.",
                "Observe postura e movimentos repetitivos.",
                "Procure avaliação se persistir."
            };
        }

        if (request.Headache || request.Dizziness)
        {
            if (result.Topic == TopicType.Geral)
            {
                result.Topic = TopicType.Neuro;
            }

            result.Hint = "Observe evolução. Se persistir ou piorar, procure clínica geral.";
        }

        result.SuggestedUnit = _localService.ObterUnidadePorTopico(result.Topic);

        return result;
    }
}