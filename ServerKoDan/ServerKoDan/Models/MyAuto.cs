#nullable disable
namespace ServerKoDan.Models;

public partial class MyAuto
{
    public int Id { get; set; }

    public string Stamp { get; set; }

    public string Model { get; set; }

    public int? Yearofman { get; set; }

    public string Cityofman { get; set; }

    public string Engine { get; set; }
}