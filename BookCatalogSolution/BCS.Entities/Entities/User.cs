using System.ComponentModel.DataAnnotations;

namespace BCS.Entities.Entities;

public class User : BaseEntities
{
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

}
