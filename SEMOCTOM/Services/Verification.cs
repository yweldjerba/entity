using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SEMOCTOM.Data;

namespace SEMOCTOM.Services;

public class Verification
{
    private readonly SemoctomContext db;
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");
    public Verification(SemoctomContext db) => this.db = db;

    public bool Effectifs()
    {
        var resultats = new (string Table, int Attendu, int Reel)[]
        {
            ("Communaute", 4, db.Communautes.Count()),
            ("Commune", 13, db.Communes.Count()),
            ("TypePAV", 4, db.TypesPAV.Count()),
            ("TypeDechet", 11, db.TypesDechets.Count()),
            ("Dechetterie", 2, db.Dechetteries.Count()),
            ("LeveeDechetterie", 10, db.LeveesDechetterie.Count()),
            ("Socle", 15, db.Socles.Count()),
            ("Emplacement", 20, db.Emplacements.Count()),
            ("LeveePAV", 21, db.LeveesPAV.Count())
        };
        Console.WriteLine("\nMISSION 4 - VÉRIFICATION DES EFFECTIFS");
        Console.WriteLine($"{"Table",-23} {"Attendu",9} {"Réel",9}   État");
        foreach (var r in resultats)
            Console.WriteLine($"{r.Table,-23} {r.Attendu,9} {r.Reel,9}   {(r.Attendu == r.Reel ? "OK" : "ÉCART")}");
        Console.WriteLine($"TOTAL : {resultats.Sum(r => r.Reel)} / {resultats.Sum(r => r.Attendu)}");
        return resultats.All(r => r.Attendu == r.Reel);
    }

    public void RepondreAuxQuestions()
    {
        Console.WriteLine("\n1. Habitants par communauté de communes");
        var q1 = db.Communautes.AsNoTracking().OrderBy(c => c.Code)
            .Select(c => new { c.Code, c.Nom, Habitants = c.Communes.Sum(x => (int?)x.Population) ?? 0 });
        foreach (var r in q1) Console.WriteLine($"{r.Code} | {r.Nom} | {r.Habitants} habitants");

        Console.WriteLine("\n2. Quantité totale enlevée par déchetterie");
        var q2 = db.Dechetteries.AsNoTracking().OrderBy(d => d.Code)
            .Select(d => new { d.Code, d.Adresse, Quantite = d.Levees.Sum(x => (decimal?)x.Quantite) ?? 0m });
        foreach (var r in q2) Console.WriteLine($"{r.Code} | {r.Adresse} | {r.Quantite.ToString("0.##", Fr)} kg");

        Console.WriteLine("\n3. Fiche de parcours du 17/09/2014");
        DateTime jour = new DateTime(2014, 9, 17);
        var q3 = db.Emplacements.AsNoTracking().Where(e => e.DateProchaineLevee == jour)
            .OrderBy(e => e.Socle.Commune.Nom).ThenBy(e => e.CodeSocle).ThenBy(e => e.Numero)
            .Select(e => new { Commune = e.Socle.Commune.Nom, e.CodeSocle, e.Socle.Localisation, e.Numero,
                e.CodeTypePAV, e.TypePAV.Libelle, e.TypePAV.Couleur });
        foreach (var r in q3)
            Console.WriteLine($"{r.Commune} | {r.CodeSocle} | {r.Localisation} | N°{r.Numero} | {r.CodeTypePAV} ({r.Libelle}, {r.Couleur})");

        Console.WriteLine("\n4. Poids net moyen par type de PAV");
        var moyennes = db.LeveesPAV.AsNoTracking()
            .GroupBy(l => l.Emplacement.CodeTypePAV)
            .Select(g => new { Code = g.Key, Moyenne = g.Average(l => l.PoidsNet) })
            .ToDictionary(r => r.Code, r => r.Moyenne);
        foreach (var t in db.TypesPAV.AsNoTracking().OrderBy(t => t.Code))
        {
            string moyenne = moyennes.TryGetValue(t.Code, out decimal kg)
                ? kg.ToString("0.00", Fr) + " kg" : "Aucune levée";
            Console.WriteLine($"{t.Code} | {t.Libelle} | {moyenne}");
        }

        Console.WriteLine("\n5. Communes ne possédant aucun PAV de verre");
        var q5 = db.Communes.AsNoTracking()
            .Where(c => !c.Socles.Any(s => s.Emplacements.Any(e => e.CodeTypePAV == "VR")))
            .OrderBy(c => c.Nom).Select(c => new { c.Code, c.Nom });
        foreach (var r in q5) Console.WriteLine($"{r.Code} | {r.Nom}");
    }
}
