using PreTriagemApp.Models.Entities;
using PreTriagemApp.Models.Enums;
using PreTriagemApp.Services.Interfaces;

namespace PreTriagemApp.Services;

public class LocalService : ILocalService
{
    public UnidadeSaude? ObterUnidadePorTopico(TopicType topic)
    {
        return topic switch
        {
            TopicType.Olhos => new UnidadeSaude
            {
                Nome = "Unidade de referência oftalmológica",
                Endereco = "Adicionar endereço real aqui",
                Especialidade = "Oftalmologia",
                Telefone = "(00) 0000-0000"
            },

            TopicType.Emergencia => new UnidadeSaude
            {
                Nome = "Pronto-socorro",
                Endereco = "Adicionar endereço real aqui",
                Especialidade = "Emergência"
            },

            _ => new UnidadeSaude
            {
                Nome = "UBS mais próxima",
                Endereco = "Adicionar endereço real aqui",
                Especialidade = "Clínica geral"
            }
        };
    }
}