using Abp.Application.Services.Dto;
using System;

namespace RPGLIB.FichaDadosBasicos.Dto
{
    public class UpdateFichaDadosBasicosDto : EntityDto<Guid>
    {
        public string NomeJogador { get; set; }
        public string NomePersonagem { get; set; }
        public string Classe { get; set; }
        public string UrlFotoPersonagem { get; set; }
        public int NivelPersonagem { get; set; }
    }
}
