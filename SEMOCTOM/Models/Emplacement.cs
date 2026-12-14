namespace SEMOCTOM.Models;

public class Emplacement
{
    public string CodeSocle { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string CodeTypePAV { get; set; } = string.Empty;
    public int FrequenceLevee { get; set; }
    public DateTime DateProchaineLevee { get; set; }

    public Socle Socle { get; set; } = null!;
    public TypePAV TypePAV { get; set; } = null!;
    public ICollection<LeveePAV> Levees { get; set; } = new List<LeveePAV>();

    // A utiliser lors de la saisie d'une nouvelle levee, pas lors de l'import historique.
    public DateTime CalculerProchaineLevee(DateTime dateLevee) =>
        dateLevee.Date.AddDays(FrequenceLevee);
}
