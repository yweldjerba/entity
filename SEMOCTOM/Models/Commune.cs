namespace SEMOCTOM.Models;

public class Commune
{
    public string Code { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public int Population { get; set; }
    public int NombreFoyers { get; set; }
    public string CodeCommunaute { get; set; } = string.Empty;

    public Communaute Communaute { get; set; } = null!;
    public ICollection<Socle> Socles { get; set; } = new List<Socle>();
}
