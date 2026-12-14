using Microsoft.EntityFrameworkCore;
using SEMOCTOM.Models;

namespace SEMOCTOM.Data;

public class SemoctomContext : DbContext
{
    public SemoctomContext(DbContextOptions<SemoctomContext> options) : base(options) { }

    public DbSet<Communaute> Communautes => Set<Communaute>();
    public DbSet<Commune> Communes => Set<Commune>();
    public DbSet<TypePAV> TypesPAV => Set<TypePAV>();
    public DbSet<TypeDechet> TypesDechets => Set<TypeDechet>();
    public DbSet<Dechetterie> Dechetteries => Set<Dechetterie>();
    public DbSet<Socle> Socles => Set<Socle>();
    public DbSet<Emplacement> Emplacements => Set<Emplacement>();
    public DbSet<LeveeDechetterie> LeveesDechetterie => Set<LeveeDechetterie>();
    public DbSet<LeveePAV> LeveesPAV => Set<LeveePAV>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasCharSet("utf8mb4");

        modelBuilder.Entity<Communaute>(entity =>
        {
            entity.ToTable("Communaute");
            entity.HasKey(x => x.Code);
            entity.Property(x => x.Code).ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.Nom).IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
        });

        modelBuilder.Entity<Commune>(entity =>
        {
            entity.ToTable("Commune", table =>
            {
                table.HasCheckConstraint("CK_Commune_Population", "`Population` >= 0");
                table.HasCheckConstraint("CK_Commune_Foyers", "`NombreFoyers` >= 0");
            });
            entity.HasKey(x => x.Code);
            entity.Property(x => x.Code).ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.Nom).IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
            entity.Property(x => x.Population).HasColumnType("int");
            entity.Property(x => x.NombreFoyers).HasColumnType("int");
            entity.Property(x => x.CodeCommunaute).IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.HasOne(x => x.Communaute).WithMany(x => x.Communes)
                .HasForeignKey(x => x.CodeCommunaute).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CodeCommunaute);
        });

        modelBuilder.Entity<TypePAV>(entity =>
        {
            entity.ToTable("TypePAV");
            entity.HasKey(x => x.Code);
            entity.Property(x => x.Code).ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.Libelle).IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            entity.Property(x => x.Couleur).IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
        });

        modelBuilder.Entity<TypeDechet>(entity =>
        {
            entity.ToTable("TypeDechet");
            entity.HasKey(x => x.Code);
            entity.Property(x => x.Code).ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.Libelle).IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            entity.Property(x => x.CodeTypePAV).IsRequired(false).HasMaxLength(12).HasColumnType("varchar(12)");
            entity.HasOne(x => x.TypePAV).WithMany(x => x.TypesDechets)
                .HasForeignKey(x => x.CodeTypePAV).IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CodeTypePAV);
        });

        modelBuilder.Entity<Dechetterie>(entity =>
        {
            entity.ToTable("Dechetterie");
            entity.HasKey(x => x.Code);
            entity.Property(x => x.Code).ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.Adresse).IsRequired().HasMaxLength(255).HasColumnType("varchar(255)");
            entity.Property(x => x.Telephone).IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            entity.Property(x => x.Horaires).IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
            entity.Property(x => x.Responsable).IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
        });

        modelBuilder.Entity<Socle>(entity =>
        {
            entity.ToTable("Socle");
            entity.HasKey(x => x.Code);
            entity.Property(x => x.Code).ValueGeneratedNever().IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
            entity.Property(x => x.Localisation).IsRequired().HasMaxLength(255).HasColumnType("varchar(255)");
            entity.Property(x => x.CodeCommune).IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.HasOne(x => x.Commune).WithMany(x => x.Socles)
                .HasForeignKey(x => x.CodeCommune).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CodeCommune);
        });

        modelBuilder.Entity<Emplacement>(entity =>
        {
            entity.ToTable("Emplacement", table =>
            {
                table.HasCheckConstraint("CK_Emplacement_Numero", "`Numero` > 0");
                table.HasCheckConstraint("CK_Emplacement_Frequence", "`FrequenceLevee` > 0");
            });
            entity.HasKey(x => new { x.CodeSocle, x.Numero });
            entity.Property(x => x.CodeSocle).ValueGeneratedNever().IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
            entity.Property(x => x.Numero).ValueGeneratedNever().HasColumnType("int");
            entity.Property(x => x.CodeTypePAV).IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.FrequenceLevee).HasColumnType("int");
            entity.Property(x => x.DateProchaineLevee).HasColumnType("date");
            entity.HasOne(x => x.Socle).WithMany(x => x.Emplacements)
                .HasForeignKey(x => x.CodeSocle).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TypePAV).WithMany(x => x.Emplacements)
                .HasForeignKey(x => x.CodeTypePAV).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CodeTypePAV);
            entity.HasIndex(x => x.DateProchaineLevee);
        });

        modelBuilder.Entity<LeveeDechetterie>(entity =>
        {
            entity.ToTable("LeveeDechetterie", table =>
            {
                table.HasCheckConstraint("CK_LeveeDechetterie_Quantite", "`Quantite` >= 0");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever().HasColumnType("int");
            entity.Property(x => x.CodeDechetterie).IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.CodeTypeDechet).IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property(x => x.DateLevee).HasColumnType("date");
            entity.Property(x => x.Quantite).HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            entity.HasOne(x => x.Dechetterie).WithMany(x => x.Levees)
                .HasForeignKey(x => x.CodeDechetterie).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TypeDechet).WithMany(x => x.LeveesDechetterie)
                .HasForeignKey(x => x.CodeTypeDechet).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CodeDechetterie);
            entity.HasIndex(x => x.CodeTypeDechet);
        });

        modelBuilder.Entity<LeveePAV>(entity =>
        {
            entity.ToTable("LeveePAV", table =>
            {
                table.HasCheckConstraint("CK_LeveePAV_PoidsNet", "`PoidsNet` >= 0");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever().HasColumnType("int");
            entity.Property(x => x.CodeSocle).IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
            entity.Property(x => x.NumeroEmplacement).HasColumnType("int");
            entity.Property(x => x.DateLevee).HasColumnType("date");
            entity.Property(x => x.PoidsNet).HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            entity.HasOne(x => x.Emplacement).WithMany(x => x.Levees)
                .HasForeignKey(x => new { x.CodeSocle, x.NumeroEmplacement }).IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.CodeSocle, x.NumeroEmplacement });
        });

    }
}
