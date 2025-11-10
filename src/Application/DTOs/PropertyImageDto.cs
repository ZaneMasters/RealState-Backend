namespace Application.DTOs;

public class PropertyImageDto
{
    public string? IdPropertyImage { get; set; }
    public string IdProperty { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
}
