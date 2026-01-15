namespace Coink.Models;

public sealed class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public List<Municipality> Municipalities { get; set; } = new();
}