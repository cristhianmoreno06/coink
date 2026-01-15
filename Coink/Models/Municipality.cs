namespace Coink.Models;

public sealed class Municipality
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
}