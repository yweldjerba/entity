namespace SEMOCTOM.Models;

public class LeveePAV
{
    public int Id { get; set; }
    public string CodeSocle { get; set; } = string.Empty;
    public int NumeroEmplacement { get; set; }
    public DateTime DateLevee { get; set; }
    public decimal PoidsNet { get; set; }

    public Emplacement Emplacement { get; set; } = null!;
}
