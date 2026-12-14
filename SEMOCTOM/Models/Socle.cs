namespace SEMOCTOM.Models;

public class Socle
{
    public string Code { get; set; } = string.Empty;
    public string Localisation { get; set; } = string.Empty;
    public string CodeCommune { get; set; } = string.Empty;

    public Commune Commune { get; set; } = null!;
    public ICollection<Emplacement> Emplacements { get; set; } = new List<Emplacement>();
}
