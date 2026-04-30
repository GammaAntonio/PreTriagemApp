using PreTriagemApp.Models.Requests;
using PreTriagemApp.Models.Responses;

namespace PreTriagemApp.Services.Interfaces;

public interface ITriagemService
{
    TriagemResult Avaliar(TriagemRequest request);
}