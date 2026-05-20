using System.Text.Json.Serialization;

namespace AngularSPA.Models;

public class Activity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Company> Companies { get; set; } = new List<Company>();
}
