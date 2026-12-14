using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using SEMOCTOM.Data;
using SEMOCTOM.Models;

namespace SEMOCTOM.Services;

public class ImportCsv
{
    private readonly SemoctomContext db;
    private static readonly string[] Ordre =
    {
        "COMMUNAUTE", "COMMUNE", "TYPE_PAV", "TYPE_DECHET", "DECHETTERIE",
        "SOCLE", "EMPLACEMENT", "LEVEE_DECHETTERIE", "LEVEE_PAV"
    };
    private readonly CultureInfo culture = CultureInfo.GetCultureInfo("fr-FR");

    public ImportCsv(SemoctomContext db) => this.db = db;

    public bool Importer(string chemin)
    {
        var bilan = Ordre.ToDictionary(t => t, _ => new Compteur());
        var lignes = Ordre.ToDictionary(t => t, _ => new List<Ligne>());
        var erreurs = new List<string>();
        int numero = 1;

        // 1. Lecture physique ligne par ligne et regroupement par type.
        using (var lecteur = new StreamReader(chemin, new UTF8Encoding(false, true), true))
        {
            string? entete = lecteur.ReadLine();
            if (entete != "entite;champ1;champ2;champ3;champ4;champ5")
                throw new InvalidDataException("En-tête CSV invalide.");

            string? texte;
            while ((texte = lecteur.ReadLine()) != null)
            {
                numero++;
                string type = texte.Split(';', 2)[0].Trim();
                if (!bilan.ContainsKey(type)) bilan[type] = new Compteur();
                bilan[type].Lues++;
                try
                {
                    string[] champs = LireChamps(texte);
                    if (champs.Length != 6)
                        throw new InvalidDataException("6 colonnes attendues.");
                    if (!lignes.ContainsKey(type) || champs[0] != type)
                        throw new InvalidDataException($"Type de ligne inconnu ou invalide : {type}.");
                    lignes[type].Add(new Ligne(numero, champs));
                }
                catch (Exception ex) when (ex is InvalidDataException or MalformedLineException)
                {
                    bilan[type].Rejetees++;
                    erreurs.Add($"Ligne {numero} [{type}] : {ex.Message}");
                }
            }
        }

        // 2. Traitement dans l'ordre des dependances, meme si le CSV est melange.
        // Chaque enregistrement est sauvegarde seul : une erreur ne bloque pas les suivants.
        foreach (string type in Ordre)
        {
            foreach (Ligne ligne in lignes[type])
            {
                try
                {
                    if (Traiter(type, ligne.Champs)) bilan[type].Importees++;
                    else bilan[type].DejaPresentes++;
                }
                catch (Exception ex) when (ex is InvalidDataException or DbUpdateException)
                {
                    bilan[type].Rejetees++;
                    erreurs.Add($"Ligne {ligne.Numero} [{type}] : {ex.GetBaseException().Message}");
                }
                finally
                {
                    db.ChangeTracker.Clear();
                }
            }
        }

        // 3. Compte rendu avec les doublons separes des vrais rejets.
        Console.WriteLine("\nMISSION 3 - COMPTE RENDU D'IMPORT");
        Console.WriteLine(new string('-', 77));
        Console.WriteLine($"{"Type",-23} {"Lues",8} {"Importées",10} {"Présentes",10} {"Rejetées",10}");
        foreach (var (type, c) in bilan)
            Console.WriteLine($"{(type.Length == 0 ? "(vide)" : type),-23} {c.Lues,8} {c.Importees,10} {c.DejaPresentes,10} {c.Rejetees,10}");
        Console.WriteLine(new string('-', 77));
        Console.WriteLine($"{"TOTAL",-23} {bilan.Values.Sum(c => c.Lues),8} {bilan.Values.Sum(c => c.Importees),10} {bilan.Values.Sum(c => c.DejaPresentes),10} {bilan.Values.Sum(c => c.Rejetees),10}");
        if (erreurs.Count > 0)
        {
            Console.WriteLine("\nDétail des rejets :");
            foreach (string erreur in erreurs) Console.WriteLine(erreur);
        }
        return erreurs.Count == 0;
    }

    private static string[] LireChamps(string texte)
    {
        // TextFieldParser preserve les accents et les espaces et gere les champs entre guillemets.
        using var parser = new TextFieldParser(new StringReader(texte));
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(";");
        parser.HasFieldsEnclosedInQuotes = true;
        parser.TrimWhiteSpace = false;
        return parser.ReadFields() ?? Array.Empty<string>();
    }

    private bool Traiter(string type, string[] c)
    {
        switch (type)
        {
            case "COMMUNAUTE":
            {
                Inutilises(c, 3);
                var x = new Communaute { Code = Texte(c[1], 12), Nom = Texte(c[2], 150) };
                return Ajouter(x, x.Code);
            }
            case "COMMUNE":
            {
                var x = new Commune
                {
                    Code = Texte(c[1], 12), Nom = Texte(c[2], 150), Population = Entier(c[3], 0),
                    NombreFoyers = Entier(c[4], 0), CodeCommunaute = Texte(c[5], 12)
                };
                Exiger<Communaute>(x.CodeCommunaute);
                return Ajouter(x, x.Code);
            }
            case "TYPE_PAV":
            {
                Inutilises(c, 4);
                var x = new TypePAV { Code = Texte(c[1], 12), Libelle = Texte(c[2], 100), Couleur = Texte(c[3], 30) };
                return Ajouter(x, x.Code);
            }
            case "TYPE_DECHET":
            {
                Inutilises(c, 4);
                var x = new TypeDechet
                {
                    Code = Texte(c[1], 12), Libelle = Texte(c[2], 100),
                    CodeTypePAV = c[3].Length == 0 ? null : Texte(c[3], 12)
                };
                if (x.CodeTypePAV != null) Exiger<TypePAV>(x.CodeTypePAV);
                return Ajouter(x, x.Code);
            }
            case "DECHETTERIE":
            {
                var x = new Dechetterie
                {
                    Code = Texte(c[1], 12), Adresse = Texte(c[2], 255), Telephone = Texte(c[3], 30),
                    Horaires = Texte(c[4], 150), Responsable = Texte(c[5], 100)
                };
                return Ajouter(x, x.Code);
            }
            case "SOCLE":
            {
                Inutilises(c, 4);
                var x = new Socle { Code = Texte(c[1], 20), Localisation = Texte(c[2], 255), CodeCommune = Texte(c[3], 12) };
                Exiger<Commune>(x.CodeCommune);
                return Ajouter(x, x.Code);
            }
            case "EMPLACEMENT":
            {
                var x = new Emplacement
                {
                    CodeSocle = Texte(c[1], 20), Numero = Entier(c[2], 1), CodeTypePAV = Texte(c[3], 12),
                    FrequenceLevee = Entier(c[4], 1), DateProchaineLevee = Date(c[5])
                };
                Exiger<Socle>(x.CodeSocle);
                Exiger<TypePAV>(x.CodeTypePAV);
                return Ajouter(x, x.CodeSocle, x.Numero);
            }
            case "LEVEE_DECHETTERIE":
            {
                var x = new LeveeDechetterie
                {
                    Id = Entier(c[1], 1), CodeDechetterie = Texte(c[2], 12), CodeTypeDechet = Texte(c[3], 12),
                    DateLevee = Date(c[4]), Quantite = Kg(c[5])
                };
                Exiger<Dechetterie>(x.CodeDechetterie);
                Exiger<TypeDechet>(x.CodeTypeDechet);
                return Ajouter(x, x.Id);
            }
            case "LEVEE_PAV":
            {
                var x = new LeveePAV
                {
                    Id = Entier(c[1], 1), CodeSocle = Texte(c[2], 20), NumeroEmplacement = Entier(c[3], 1),
                    DateLevee = Date(c[4]), PoidsNet = Kg(c[5])
                };
                Exiger<Emplacement>(x.CodeSocle, x.NumeroEmplacement);
                return Ajouter(x, x.Id);
            }
            default: throw new InvalidDataException("Type de ligne inconnu.");
        }
    }

    // Les identifiants sont lus dans le CSV ; aucun nouvel identifiant n'est genere.
    private bool Ajouter<T>(T objet, params object[] cles) where T : class
    {
        var existant = db.Set<T>().Find(cles);
        if (existant != null)
        {
            var valeurs = db.Entry(existant).CurrentValues;
            // Une ligne identique est ignoree. Une meme cle avec d'autres valeurs est rejetee.
            foreach (var prop in valeurs.Properties)
            {
                if (prop.PropertyInfo != null && !Equals(valeurs[prop], prop.PropertyInfo.GetValue(objet)))
                    throw new InvalidDataException($"Clé déjà utilisée avec des données différentes : {string.Join(" / ", cles)}.");
            }
            return false;
        }
        db.Set<T>().Add(objet);
        db.SaveChanges();
        return true;
    }

    private void Exiger<T>(params object[] cles) where T : class
    {
        if (db.Set<T>().Find(cles) == null)
            throw new InvalidDataException($"Référence {typeof(T).Name} inconnue : {string.Join(" / ", cles)}.");
    }

    private static string Texte(string valeur, int max)
    {
        if (string.IsNullOrWhiteSpace(valeur) || valeur.Length > max)
            throw new InvalidDataException($"Texte obligatoire, {max} caractères maximum : '{valeur}'.");
        return valeur;
    }

    private static int Entier(string valeur, int min)
    {
        if (!int.TryParse(valeur, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) || n < min)
            throw new InvalidDataException($"Entier invalide : '{valeur}' (minimum {min}).");
        return n;
    }

    private DateTime Date(string valeur)
    {
        if (!DateTime.TryParseExact(valeur, "dd/MM/yyyy", culture, DateTimeStyles.None, out DateTime date) || date.Year < 1000)
            throw new InvalidDataException($"Date invalide : '{valeur}' (jj/mm/aaaa attendu).");
        return date.Date;
    }

    private static decimal Kg(string valeur)
    {
        string normalise = valeur.Replace(',', '.');
        if (!decimal.TryParse(normalise, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out decimal n) || n < 0 || n > 99999999.99m || decimal.Round(n, 2) != n)
            throw new InvalidDataException($"Poids ou quantité invalide : '{valeur}'.");
        return n;
    }

    private static void Inutilises(string[] champs, int debut)
    {
        if (champs.Skip(debut).Any(x => x.Length != 0))
            throw new InvalidDataException("Colonnes inutilisées non vides.");
    }

    private record Ligne(int Numero, string[] Champs);
    private class Compteur
    {
        public int Lues;
        public int Importees;
        public int DejaPresentes;
        public int Rejetees;
    }
}
