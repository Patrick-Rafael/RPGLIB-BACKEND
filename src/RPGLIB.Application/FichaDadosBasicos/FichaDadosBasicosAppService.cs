using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using RPGLIB.FichaDadosBasicos.Dto;
using System;

namespace RPGLIB.FichaDadosBasicos
{
    public class FichaDadosBasicosAppService
        : AsyncCrudAppService<
            Entities.FichaDadosBasicos,                   
            FichaDadosBasicosDto,              
            Guid,                                
            PagedAndSortedResultRequestDto,      
            CreateFichaDadosBasicosDto,         
            UpdateFichaDadosBasicosDto           
        >,
        IFichaDadosBasicosAppService
    {
        public FichaDadosBasicosAppService(IRepository<Entities.FichaDadosBasicos, Guid> repository)
            : base(repository)
        {
        }

         
    }
}