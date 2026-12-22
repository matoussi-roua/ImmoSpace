namespace ImmoSpace.Domain.Entities;
public class Agency
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public string? LogoUrl { get; set; }
    public AgencyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}