using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using SEMOCTOM.Data;

namespace SEMOCTOM.Migrations;

[DbContext(typeof(SemoctomContext))]
public partial class SemoctomContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) =>
        InitialModel20261214.Build(modelBuilder);
}

// Modele fige de la migration initiale. Ne pas modifier apres application.
internal static class InitialModel20261214
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "7.0.20")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);
        modelBuilder.HasCharSet("utf8mb4");

        modelBuilder.Entity("SEMOCTOM.Models.Communaute", entity =>
        {
            entity.Property<string>("Code").ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<string>("Nom").IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
            entity.HasKey("Code");
            entity.ToTable("Communaute");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Commune", entity =>
        {
            entity.Property<string>("Code").ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<string>("Nom").IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
            entity.Property<int>("Population").HasColumnType("int");
            entity.Property<int>("NombreFoyers").HasColumnType("int");
            entity.Property<string>("CodeCommunaute").IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.HasKey("Code");
            entity.HasIndex("CodeCommunaute");
            entity.ToTable("Commune", table =>
            {
                table.HasCheckConstraint("CK_Commune_Population", "`Population` >= 0");
                table.HasCheckConstraint("CK_Commune_Foyers", "`NombreFoyers` >= 0");
            });
        });

        modelBuilder.Entity("SEMOCTOM.Models.TypePAV", entity =>
        {
            entity.Property<string>("Code").ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<string>("Libelle").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            entity.Property<string>("Couleur").IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            entity.HasKey("Code");
            entity.ToTable("TypePAV");
        });

        modelBuilder.Entity("SEMOCTOM.Models.TypeDechet", entity =>
        {
            entity.Property<string>("Code").ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<string>("Libelle").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            entity.Property<string>("CodeTypePAV").HasMaxLength(12).HasColumnType("varchar(12)");
            entity.HasKey("Code");
            entity.HasIndex("CodeTypePAV");
            entity.ToTable("TypeDechet");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Dechetterie", entity =>
        {
            entity.Property<string>("Code").ValueGeneratedNever().IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<string>("Adresse").IsRequired().HasMaxLength(255).HasColumnType("varchar(255)");
            entity.Property<string>("Telephone").IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            entity.Property<string>("Horaires").IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
            entity.Property<string>("Responsable").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            entity.HasKey("Code");
            entity.ToTable("Dechetterie");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Socle", entity =>
        {
            entity.Property<string>("Code").ValueGeneratedNever().IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
            entity.Property<string>("Localisation").IsRequired().HasMaxLength(255).HasColumnType("varchar(255)");
            entity.Property<string>("CodeCommune").IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.HasKey("Code");
            entity.HasIndex("CodeCommune");
            entity.ToTable("Socle");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Emplacement", entity =>
        {
            entity.Property<string>("CodeSocle").ValueGeneratedNever().IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
            entity.Property<int>("Numero").ValueGeneratedNever().HasColumnType("int");
            entity.Property<string>("CodeTypePAV").IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<int>("FrequenceLevee").HasColumnType("int");
            entity.Property<DateTime>("DateProchaineLevee").HasColumnType("date");
            entity.HasKey("CodeSocle", "Numero");
            entity.HasIndex("CodeTypePAV");
            entity.HasIndex("DateProchaineLevee");
            entity.ToTable("Emplacement", table =>
            {
                table.HasCheckConstraint("CK_Emplacement_Numero", "`Numero` > 0");
                table.HasCheckConstraint("CK_Emplacement_Frequence", "`FrequenceLevee` > 0");
            });
        });

        modelBuilder.Entity("SEMOCTOM.Models.LeveeDechetterie", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            entity.Property<string>("CodeDechetterie").IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<string>("CodeTypeDechet").IsRequired().HasMaxLength(12).HasColumnType("varchar(12)");
            entity.Property<DateTime>("DateLevee").HasColumnType("date");
            entity.Property<decimal>("Quantite").HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            entity.HasKey("Id");
            entity.HasIndex("CodeDechetterie");
            entity.HasIndex("CodeTypeDechet");
            entity.ToTable("LeveeDechetterie", table =>
            {
                table.HasCheckConstraint("CK_LeveeDechetterie_Quantite", "`Quantite` >= 0");
            });
        });

        modelBuilder.Entity("SEMOCTOM.Models.LeveePAV", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            entity.Property<string>("CodeSocle").IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
            entity.Property<int>("NumeroEmplacement").HasColumnType("int");
            entity.Property<DateTime>("DateLevee").HasColumnType("date");
            entity.Property<decimal>("PoidsNet").HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            entity.HasKey("Id");
            entity.HasIndex("CodeSocle", "NumeroEmplacement");
            entity.ToTable("LeveePAV", table =>
            {
                table.HasCheckConstraint("CK_LeveePAV_PoidsNet", "`PoidsNet` >= 0");
            });
        });

        modelBuilder.Entity("SEMOCTOM.Models.Commune", entity =>
        {
            entity.HasOne("SEMOCTOM.Models.Communaute", "Communaute").WithMany("Communes")
                .HasForeignKey("CodeCommunaute").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("Communaute");
        });

        modelBuilder.Entity("SEMOCTOM.Models.TypeDechet", entity =>
        {
            entity.HasOne("SEMOCTOM.Models.TypePAV", "TypePAV").WithMany("TypesDechets")
                .HasForeignKey("CodeTypePAV").OnDelete(DeleteBehavior.Restrict);
            entity.Navigation("TypePAV");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Socle", entity =>
        {
            entity.HasOne("SEMOCTOM.Models.Commune", "Commune").WithMany("Socles")
                .HasForeignKey("CodeCommune").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("Commune");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Emplacement", entity =>
        {
            entity.HasOne("SEMOCTOM.Models.Socle", "Socle").WithMany("Emplacements")
                .HasForeignKey("CodeSocle").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("Socle");
            entity.HasOne("SEMOCTOM.Models.TypePAV", "TypePAV").WithMany("Emplacements")
                .HasForeignKey("CodeTypePAV").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("TypePAV");
        });

        modelBuilder.Entity("SEMOCTOM.Models.LeveeDechetterie", entity =>
        {
            entity.HasOne("SEMOCTOM.Models.Dechetterie", "Dechetterie").WithMany("Levees")
                .HasForeignKey("CodeDechetterie").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("Dechetterie");
            entity.HasOne("SEMOCTOM.Models.TypeDechet", "TypeDechet").WithMany("LeveesDechetterie")
                .HasForeignKey("CodeTypeDechet").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("TypeDechet");
        });

        modelBuilder.Entity("SEMOCTOM.Models.LeveePAV", entity =>
        {
            entity.HasOne("SEMOCTOM.Models.Emplacement", "Emplacement").WithMany("Levees")
                .HasForeignKey("CodeSocle", "NumeroEmplacement").OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.Navigation("Emplacement");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Communaute", entity =>
        {
            entity.Navigation("Communes");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Commune", entity =>
        {
            entity.Navigation("Socles");
        });

        modelBuilder.Entity("SEMOCTOM.Models.TypePAV", entity =>
        {
            entity.Navigation("TypesDechets");
            entity.Navigation("Emplacements");
        });

        modelBuilder.Entity("SEMOCTOM.Models.TypeDechet", entity =>
        {
            entity.Navigation("LeveesDechetterie");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Dechetterie", entity =>
        {
            entity.Navigation("Levees");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Socle", entity =>
        {
            entity.Navigation("Emplacements");
        });

        modelBuilder.Entity("SEMOCTOM.Models.Emplacement", entity =>
        {
            entity.Navigation("Levees");
        });

    }
}
