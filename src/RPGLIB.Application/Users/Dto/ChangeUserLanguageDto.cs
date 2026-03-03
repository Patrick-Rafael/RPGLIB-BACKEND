using System.ComponentModel.DataAnnotations;

namespace RPGLIB.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}