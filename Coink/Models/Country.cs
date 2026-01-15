namespace Coink.Models;

public sealed class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public List<Department> Departments { get; set; } = new();
}