using Abp.Auditing;
using Abp.AutoMapper;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPGLIB.Entities
{
    [Table("FichaDadosBasicos")]
    [Audited]
    public class FichaDadosBasicos: FullAuditedEntity<Guid>
    {
        public string NomeJogador { get; set; }
        public string NomePersonagem { get; set; }
        public string Classe { get; set; }
        public string UrlFotoPersonagem { get; set; }
        public int NivelPersonagem { get; set; }


    }
}
