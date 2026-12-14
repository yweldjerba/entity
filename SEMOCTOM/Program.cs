using System.Text;
using Microsoft.EntityFrameworkCore;
using SEMOCTOM.Data;
using SEMOCTOM.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("SEMOCTOM - Gestion des collectes");
Console.WriteLine("BTS SIO SLAM - Entity Framework Core\n");

try
{
    using var db = new ContextFactory().CreateDbContext(args);
    // Mission 2 : applique les migrations, et non EnsureCreated().
    db.Database.Migrate();
    Console.WriteLine("Base de données et migrations : OK.");

    if (args.Contains("--migration-seule")) return 0;
    bool importOk = true;
    if (!args.Contains("--verifier"))
    {
        string? fichier = args.FirstOrDefault(a => !a.StartsWith("--"));
        fichier ??= Path.Combine(AppContext.BaseDirectory, "semoctom_donnees.csv");
        importOk = new ImportCsv(db).Importer(fichier);
    }

    var verification = new Verification(db);
    bool effectifsOk = verification.Effectifs();
    verification.RepondreAuxQuestions();
    return importOk && effectifsOk ? 0 : 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine("Erreur : " + ex.GetBaseException().Message);
    Console.Error.WriteLine("Vérifier que MySQL est démarré dans XAMPP, que la connexion dans appsettings.json est correcte et que le fichier CSV est accessible.");
    return 1;
}
