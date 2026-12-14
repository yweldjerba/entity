namespace SEMOCTOM.Models;

public class Communaute
{
    public string Code { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public ICollection<Commune> Communes { get; set; } = new List<Commune>();
}
