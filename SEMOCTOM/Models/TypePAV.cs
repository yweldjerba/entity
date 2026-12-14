namespace SEMOCTOM.Models;

public class TypePAV
{
    public string Code { get; set; } = string.Empty;
    public string Libelle { get; set; } = string.Empty;
    public string Couleur { get; set; } = string.Empty;
    public ICollection<TypeDechet> TypesDechets { get; set; } = new List<TypeDechet>();
    public ICollection<Emplacement> Emplacements { get; set; } = new List<Emplacement>();
}
