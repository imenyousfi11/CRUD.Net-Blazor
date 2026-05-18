using AutoMapper;
using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Models;

namespace CaisstyManager.Backend.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Etablissement mappings
            CreateMap<Etablissement, EtablissementDTO>();
            CreateMap<CreateEtablissementDTO, Etablissement>()
                .ForMember(dest => dest.DateCreation, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.DateModification, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));
            
            CreateMap<UpdateEtablissementDTO, Etablissement>()
                .ForMember(dest => dest.DateModification, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            // Societe mappings
            CreateMap<Societe, SocieteDTO>();
            CreateMap<CreateSocieteDTO, Societe>()
                .ForMember(dest => dest.DateCreation, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            CreateMap<UpdateSocieteDTO, Societe>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        }
    }
}