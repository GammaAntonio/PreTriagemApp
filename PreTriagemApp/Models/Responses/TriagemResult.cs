using PreTriagemApp.Models.Entities;
using PreTriagemApp.Models.Enums;

namespace PreTriagemApp.Models.Responses;

public class TriagemResult
{
    public UrgencyLevel Urgency { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public TopicType Topic { get; set; }
    public string Hint { get; set; } = string.Empty;
    public List<string> SpecificTips { get; set; } = new();
    public List<string> WarningSigns { get; set; } = new();
    public UnidadeSaude? SuggestedUnit { get; set; }
}