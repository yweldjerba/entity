namespace SEMOCTOM.Models;

public class LeveeDechetterie
{
    public int Id { get; set; }
    public string CodeDechetterie { get; set; } = string.Empty;
    public string CodeTypeDechet { get; set; } = string.Empty;
    public DateTime DateLevee { get; set; }
    public decimal Quantite { get; set; }

    public Dechetterie Dechetterie { get; set; } = null!;
    public TypeDechet TypeDechet { get; set; } = null!;
}
