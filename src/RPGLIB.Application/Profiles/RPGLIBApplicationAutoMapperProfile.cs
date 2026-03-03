using AutoMapper;
using RPGLIB.Entities;   
using RPGLIB.FichaDadosBasicos.Dto;

namespace RPGLIB.Application  
{
    public class FichaDadosBasicosAutoMapperProfile : Profile
    {
        public FichaDadosBasicosAutoMapperProfile()
        {
             
            CreateMap<Entities.FichaDadosBasicos, FichaDadosBasicosDto>();
            CreateMap<FichaDadosBasicosDto, Entities.FichaDadosBasicos>();

           
            CreateMap<CreateFichaDadosBasicosDto, Entities.FichaDadosBasicos>();

           
            CreateMap<UpdateFichaDadosBasicosDto, Entities.FichaDadosBasicos>();
        }
    }
}