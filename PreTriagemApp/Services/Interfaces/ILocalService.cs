using PreTriagemApp.Models.Entities;
using PreTriagemApp.Models.Enums;

namespace PreTriagemApp.Services.Interfaces;

public interface ILocalService
{
    UnidadeSaude? ObterUnidadePorTopico(TopicType topic);
}