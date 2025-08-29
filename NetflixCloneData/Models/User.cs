
namespace NetflixCloneData.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string Emailid { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;
}
