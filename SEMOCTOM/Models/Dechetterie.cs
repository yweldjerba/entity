namespace SEMOCTOM.Models;

public class Dechetterie
{
    public string Code { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Horaires { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public ICollection<LeveeDechetterie> Levees { get; set; } = new List<LeveeDechetterie>();
}
