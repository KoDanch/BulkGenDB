#nullable disable
namespace ServerKoDan.Models;

public partial class MyUser
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Surname { get; set; }

    public int? Yearold { get; set; }

    public string City { get; set; }
}