namespace SEMOCTOM.Models;

public class TypeDechet
{
    public string Code { get; set; } = string.Empty;
    public string Libelle { get; set; } = string.Empty;
    public string? CodeTypePAV { get; set; }

    public TypePAV? TypePAV { get; set; }
    public ICollection<LeveeDechetterie> LeveesDechetterie { get; set; } = new List<LeveeDechetterie>();
}
