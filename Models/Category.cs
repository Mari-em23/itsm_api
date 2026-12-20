namespace Itsmi.Api.Entities;

public class Category 
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Description { get; set; }
}