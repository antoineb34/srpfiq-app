using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Infrastructure.Data
{
    public class SRPFIQContext(DbContextOptions<SRPFIQContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Resources> Resources { get; set; }
        public DbSet<ResourceCategories> ResourceCategories { get; set; }
        public DbSet<ResourceBusinessHours> ResourceBuinessHours { get; set; }
        public DbSet<ResourceCities> ResourceCities { get; set; }
        public DbSet<Request> Request { get; set; }
        public DbSet<RequestNote> RequestNote { get; set; }
        public DbSet<Questionnaires> Questionnaires { get; set; }
        public DbSet<QuestionnaireQuestions> QuestionnaireQuestions { get; set; }
        public DbSet<QuestionnaireDataSources> QuestionnaireDataSources { get; set; }
        public DbSet<QuestionnaireDataSourceOptions> QuestionnaireDataSourceOptions { get; set; }
        public DbSet<QuestionnaireAnswers> QuestionnaireAnswers { get; set; }
        public DbSet<QuestionnaireAnswerResults> QuestionnaireAnswerResults { get; set; }
        public DbSet<Meetings> Meetings { get; set; }
        public DbSet<MaternalExperiences> MaternalExperiences { get; set; }
        public DbSet<MaternalExperiencesThemes> MaternalExperiencesThemes { get; set; }
        public DbSet<MaternalExperiences_MaternalExperiencesThemes> MaternalExperiences_MaternalExperiencesThemes { get; set; }

        public DbSet<MedicalNotes> MedicalNotes { get; set; }
        public DbSet<MedicalTransferReasons> MedicalTransferReasons { get; set; }
        public DbSet<BirthPlaces> BirthPlaces { get; set; }

        public override int SaveChanges()
        {
            StampAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            StampAuditFields();
            return base.SaveChangesAsync(ct);
        }

        private void StampAuditFields()
        {
            var now = DateTime.UtcNow;

            foreach (var e in ChangeTracker.Entries<IHasCreated>())
                if (e.State == EntityState.Added)
                    e.Entity.CreatedDate = e.Entity.CreatedDate == default ? now : e.Entity.CreatedDate;

            foreach (var e in ChangeTracker.Entries<IHasLastModified>())
                if (e.State is EntityState.Added or EntityState.Modified)
                    e.Entity.LastModifiedDate = now;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var et in modelBuilder.Model.GetEntityTypes())
            {
                var clr = et.ClrType;

                if (typeof(IHasCreated).IsAssignableFrom(clr))
                    modelBuilder.Entity(clr)
                        .Property<DateTime>(nameof(IHasCreated.CreatedDate))
                        .HasColumnType("datetime2")
                        .HasDefaultValueSql("SYSUTCDATETIME()")
                        .ValueGeneratedOnAdd();

                if (typeof(IHasLastModified).IsAssignableFrom(clr))
                    modelBuilder.Entity(clr)
                        .Property<DateTime>(nameof(IHasLastModified.LastModifiedDate))
                        .HasColumnType("datetime2")
                        .HasDefaultValueSql("SYSUTCDATETIME()")
                        .ValueGeneratedOnAdd();
            }

            modelBuilder.Entity<MaternalExperiencesThemes>().HasData(
                new MaternalExperiencesThemes { ID = 1, Code = "A1", Name = "Grossesse(s) antérieure(s)", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 2, Code = "B2", Name = "Rôle de l'accompagnante", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 3, Code = "C3", Name = "Plan de naissance", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 4, Code = "D4", Name = "Droits des parents", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 5, Code = "E5", Name = "Santé physique et mentale", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 6, Code = "F6", Name = "Situation familiale", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 7, Code = "G7", Name = "Sexualité", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 8, Code = "H8", Name = "Ressources pré et postnatales", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 9, Code = "I9", Name = "Interventions médicales", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 10, Code = "A1", Name = "Bilan", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 11, Code = "B2", Name = "Santé physique et mentale", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 12, Code = "C3", Name = "Situation familiale", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 13, Code = "D4", Name = "Sexualité", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 14, Code = "E5", Name = "Ressources postnatales et références", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 15, Code = "F6", Name = "Interventions médicales", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 16, Code = "G7", Name = "Soins du bébé", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 17, Code = "H8", Name = "Fratrie", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 18, Code = "I9", Name = "Adaptation à la venue de bébé", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 19, Code = "J10", Name = "Allaitement", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 20, Code = "K11", Name = "Lien avec autres intervenants", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 21, Code = "L12", Name = "Deuil", IsPrenatal = false },
                new MaternalExperiencesThemes { ID = 22, Code = "J10", Name = "Déclenchement naturel", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 23, Code = "K11", Name = "Gestion de la douleur", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 24, Code = "L12", Name = "AVAC", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 25, Code = "M13", Name = "Césarienne", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 26, Code = "N14", Name = "Soins du bébé", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 27, Code = "O15", Name = "Adaptation à la venue de bébé", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 28, Code = "P16", Name = "Allaitement", IsPrenatal = true },
                new MaternalExperiencesThemes { ID = 29, Code = "Q17", Name = "Lien avec autres intervenants", IsPrenatal = true }
            );

            modelBuilder.Entity<BirthPlaces>().HasData(
                  new BirthPlaces { ID = 1, Name = "CHUL", Active = true },
                  new BirthPlaces { ID = 2, Name = "Hôpital St-François ", Active = true },
                  new BirthPlaces { ID = 3, Name = "CHAU de Lévis ", Active = true },
                  new BirthPlaces { ID = 4, Name = "M.d.N de la Capitale", Active = true },
                  new BirthPlaces { ID = 5, Name = "M.d.N MIMOSA ", Active = true },
                  new BirthPlaces { ID = 6, Name = "Domicile ", Active = true },
                  new BirthPlaces { ID = 7, Name = "Autre (Précision dans Notes)", Active = true }
            );

            modelBuilder.Entity<MedicalTransferReasons>().HasData(
                new MedicalTransferReasons { ID = 1, Code = "A1", Name = "Santé de la mère" },
                new MedicalTransferReasons { ID = 2, Code = "B2", Name = "Santé du bébé" },
                new MedicalTransferReasons { ID = 3, Code = "C3", Name = "Péridurale" },
                new MedicalTransferReasons { ID = 4, Code = "D4", Name = "Césarienne" },
                new MedicalTransferReasons { ID = 5, Code = "E5", Name = "Placenta" },
                new MedicalTransferReasons { ID = 6, Code = "F6", Name = "Hémorragie" }
            );
            modelBuilder.Entity<ResourceCities>().HasData(
                new ResourceCities { ID = 1, Name = "Sainte-Foy", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 2, Name = "D’Youville", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 3, Name = "Limoilou", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 4, Name = "Beauport", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 5, Name = "Charlesbourg", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 6, Name = "St-Roch", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 7, Name = "St-Sauveur", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 8, Name = "Les Rivières", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 9, Name = "Lebourgneuf", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 10, Name = "Saint-Sacrement", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 11, Name = "Les Saules", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 12, Name = "Loretteville", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCities { ID = 13, Name = "Val-Bélair", Active = true, CreatedDate = DateTime.Now.Date }
                );

            modelBuilder.Entity<ResourceCategories>().HasData(
                new ResourceCategories { ID = 1, Name = "Friperie", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCategories { ID = 2, Name = "Banque alimentaire", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCategories { ID = 3, Name = "Épicerie communautaire", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCategories { ID = 4, Name = "Ressourcerie", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCategories { ID = 5, Name = "Services sociaux", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCategories { ID = 6, Name = "Magasins d'articles d'occasion", Active = true, CreatedDate = DateTime.Now.Date },
                new ResourceCategories { ID = 7, Name = "Magasin de vêtements pour enfants", Active = true, CreatedDate = DateTime.Now.Date }
                );

            modelBuilder.Entity<Resources>().HasData(
                new Resources { ID = 1, Name = "La fripe.com", PhoneNumber = "(418) 688-5162", IdResourceCity = 1, Address = "2120 rue Boivin, Québec, G1V 1N7", BusNearby = "807" },
                new Resources { ID = 2, Name = "Friperie la commode", PhoneNumber = "(418) 692-1762", IdResourceCity = 2, Address = "745 Av. Honoré-Mercier, Québec, G1R 1H8", BusNearby = "801" },
                new Resources { ID = 3, Name = "Bouchée généreuse", PhoneNumber = "(418) 648-8588", IdResourceCity = 3, Address = "145 Bd Wilfrid-Hamel, Québec, G1L 4H8 ", BusNearby = "802" },
                new Resources { ID = 4, Name = "Friperie du pavois", PhoneNumber = "(418) 522-4341 poste 799", IdResourceCity = 3, Address = "799 4e avenue, Québec, G1J 5L3 ", BusNearby = "800" },
                new Resources { ID = 5, Name = "Comptoir Louise et Frédéric", PhoneNumber = "(418) 651-3393", IdResourceCity = 1, Address = "2901 Ch Ste-Foy, Québec, G1V 1W4 ", BusNearby = "800;807" },
                new Resources { ID = 6, Name = "Ressourcerie Entraide Agapé", PhoneNumber = "(418) 661-7485", IdResourceCity = 4, Address = "3275 Chem. Royal, Québec, G1E 1V8 ", BusNearby = "800" },
                new Resources { ID = 7, Name = "Friperie ressourcerie du Quartier; Le Pivot", PhoneNumber = "(418) 666-2328", IdResourceCity = 4, Address = "35 rue Vachon, Québec, G1C 2V3 ", BusNearby = "800" },
                new Resources { ID = 8, Name = "Le comptoir St-Pierre", PhoneNumber = "(581) 300-4550", IdResourceCity = 5, Address = "4205 A Rue des Roses, Québec, G1G 1N9 ", BusNearby = "801" },
                new Resources { ID = 9, Name = "Patro de Roc Amadour Friperie Le Sous-Solde", PhoneNumber = "(418) 529-4996", IdResourceCity = 3, Address = "2301 1ere avenue, Québec, G1L 3M9 ", BusNearby = "801" },
                new Resources { ID = 10, Name = "La boite à fripe", PhoneNumber = "(418) 529-6889", IdResourceCity = 3, Address = "155 av. du Sacré-Cœur, Québec, G1N 2W3 ", BusNearby = "802;19" },
                new Resources { ID = 11, Name = "Comptoir de la Société St-Vincent-de-Paul", PhoneNumber = "(418) 667-4565", IdResourceCity = 4, Address = "200 rue Seigneuriale, Québec, G1E 4V6 ", BusNearby = "55" },
                new Resources { ID = 12, Name = "Ozanam", PhoneNumber = "(418) 522-0880", IdResourceCity = 6, Address = "860 rue du Roi, Québec, G1K 2Y2 ", BusNearby = "800" },
                new Resources { ID = 13, Name = "Comptoir Emmaüs", PhoneNumber = "(418) 692-0385", IdResourceCity = 7, Address = "915 rue Saint-Vallier E, Québec, G1K 3P9 ", BusNearby = "800" },
                new Resources { ID = 14, Name = "Armé du salut", PhoneNumber = "(418) 641-0050 poste 227 pour possibilité vêtement gratuit", IdResourceCity = 8, Address = "815 Bd Wilfrid-Hamel, Québec, G1M 2R6 ", BusNearby = "802" },
                new Resources { ID = 15, Name = "Village des valeurs", PhoneNumber = "(418) 266-0356", IdResourceCity = 9, Address = "5600 boul. des Gradins, Québec, G2J 1R7 ", BusNearby = "802" },
                new Resources { ID = 16, Name = "La friperie du Café-Rencontre", PhoneNumber = "(418) 266-0261", IdResourceCity = 6, Address = "810 Rue Saint-Joseph E, Québec, G1K 3C3 ", BusNearby = "800;801" },
                new Resources { ID = 17, Name = "Friperie Babelou", PhoneNumber = "(418) 523-2145", IdResourceCity = 6, Address = "217 Rue Saint-Joseph E, Québec, G1K 3A8 ", BusNearby = "800;801" },
                new Resources { ID = 18, Name = "Friperie du père-Lelièvre", PhoneNumber = "(581) 741-1919", IdResourceCity = 11, Address = "2364 boulevard Père-Lelièvre, Québec, G1P 2X4 ", BusNearby = "800" },
                new Resources { ID = 19, Name = "Bébé d’famille", PhoneNumber = "(418) 872-2552", IdResourceCity = 11, Address = "6100 Boul de l’Ormière, Québec, G1P 1K7 ", BusNearby = "804" },
                new Resources { ID = 20, Name = "Partage communautaire : Friperie le chiffonnier", PhoneNumber = "(418) 997-0558", IdResourceCity = 11, Address = "3750 Boulevard Masson, Québec, G1P 1K1 ", BusNearby = "800" },
                new Resources { ID = 21, Name = "Vestiaire Saint-Vincent de Paul de Saint-Ambroise", PhoneNumber = "(418) 842-1176", IdResourceCity = 12, Address = "277 rue Racine (Sous-sol), Québec, G2B 1E7 ", BusNearby = "804;70;75;72;84" },
                new Resources { ID = 22, Name = "Vestiaire Saint-Vincent de Paul de Val-Bélair", PhoneNumber = "(418) 843-8172", IdResourceCity = 13, Address = "3320 route de l’Aéroport, Québec, G3K 1B7 ", BusNearby = "77;84" }
            );


            modelBuilder.Entity<Resources>()
                .HasMany(r => r.ResourceCategories)
                .WithMany(c => c.Resources)
                .UsingEntity<Dictionary<string, object>>(
                    "Resources_ResourceCategories", j =>
                    {
                        j.Property<int>("ID").UseIdentityColumn();
                        j.Property<int>("ResourcesID").HasColumnName("IdResource");
                        j.Property<int>("ResourceCategoriesID").HasColumnName("IdResourceCategory");


                        j.HasData(
                            new { ID = 1, ResourcesID = 1, ResourceCategoriesID = 1 },
                            new { ID = 2, ResourcesID = 2, ResourceCategoriesID = 1 },
                            new { ID = 3, ResourcesID = 3, ResourceCategoriesID = 1 },
                            new { ID = 4, ResourcesID = 3, ResourceCategoriesID = 2 },
                            new { ID = 5, ResourcesID = 3, ResourceCategoriesID = 3 },
                            new { ID = 6, ResourcesID = 4, ResourceCategoriesID = 1 },
                            new { ID = 7, ResourcesID = 5, ResourceCategoriesID = 4 },
                            new { ID = 8, ResourcesID = 6, ResourceCategoriesID = 1 },
                            new { ID = 9, ResourcesID = 6, ResourceCategoriesID = 2 },
                            new { ID = 10, ResourcesID = 6, ResourceCategoriesID = 4 },
                            new { ID = 11, ResourcesID = 7, ResourceCategoriesID = 1 },
                            new { ID = 12, ResourcesID = 7, ResourceCategoriesID = 4 },
                            new { ID = 13, ResourcesID = 8, ResourceCategoriesID = 1 },
                            new { ID = 14, ResourcesID = 8, ResourceCategoriesID = 4 },
                            new { ID = 15, ResourcesID = 9, ResourceCategoriesID = 1 },
                            new { ID = 16, ResourcesID = 10, ResourceCategoriesID = 1 },
                            new { ID = 17, ResourcesID = 11, ResourceCategoriesID = 4 },
                            new { ID = 18, ResourcesID = 12, ResourceCategoriesID = 4 },
                            new { ID = 19, ResourcesID = 13, ResourceCategoriesID = 4 },
                            new { ID = 20, ResourcesID = 14, ResourceCategoriesID = 5 },
                            new { ID = 21, ResourcesID = 15, ResourceCategoriesID = 6 },
                            new { ID = 22, ResourcesID = 16, ResourceCategoriesID = 1 },
                            new { ID = 23, ResourcesID = 17, ResourceCategoriesID = 1 },
                            new { ID = 24, ResourcesID = 18, ResourceCategoriesID = 1 },
                            new { ID = 25, ResourcesID = 19, ResourceCategoriesID = 7 },
                            new { ID = 26, ResourcesID = 20, ResourceCategoriesID = 1 },
                            new { ID = 27, ResourcesID = 21, ResourceCategoriesID = 1 },
                            new { ID = 28, ResourcesID = 22, ResourceCategoriesID = 1 }
                            );
                    }
                );



            modelBuilder.Entity<ResourceBusinessHours>().HasData(
                new ResourceBusinessHours { ID = 1, IdResource = 1, DayOfWeek = 2, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 2, IdResource = 1, DayOfWeek = 3, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 3, IdResource = 1, DayOfWeek = 4, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 4, IdResource = 1, DayOfWeek = 5, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 5, IdResource = 1, DayOfWeek = 6, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 6, IdResource = 2, DayOfWeek = 2, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 7, IdResource = 2, DayOfWeek = 3, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 8, IdResource = 2, DayOfWeek = 4, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 9, IdResource = 2, DayOfWeek = 5, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 10, IdResource = 2, DayOfWeek = 6, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 11, IdResource = 3, DayOfWeek = 1, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 12, IdResource = 3, DayOfWeek = 2, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 13, IdResource = 3, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 14, IdResource = 3, DayOfWeek = 4, OpeningTime = new TimeOnly(8, 30), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 15, IdResource = 3, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 16, IdResource = 4, DayOfWeek = 2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 17, IdResource = 4, DayOfWeek = 3, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 18, IdResource = 4, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 19, IdResource = 4, DayOfWeek = 5, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 20, IdResource = 4, DayOfWeek = 6, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 21, IdResource = 5, DayOfWeek = 1, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 22, IdResource = 5, DayOfWeek = 2, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 23, IdResource = 5, DayOfWeek = 3, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 24, IdResource = 5, DayOfWeek = 4, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 25, IdResource = 5, DayOfWeek = 5, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 26, IdResource = 6, DayOfWeek = 1, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 27, IdResource = 6, DayOfWeek = 2, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 28, IdResource = 6, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 29, IdResource = 6, DayOfWeek = 4, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 30, IdResource = 6, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 31, IdResource = 6, DayOfWeek = 6, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 32, IdResource = 7, DayOfWeek = 2, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 33, IdResource = 7, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 34, IdResource = 7, DayOfWeek = 4, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 35, IdResource = 7, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 36, IdResource = 7, DayOfWeek = 6, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 37, IdResource = 8, DayOfWeek = 3, OpeningTime = new TimeOnly(13, 0), ClosingTime = new TimeOnly(15, 30) },
                new ResourceBusinessHours { ID = 38, IdResource = 8, DayOfWeek = 3, OpeningTime = new TimeOnly(19, 0), ClosingTime = new TimeOnly(20, 0) },
                new ResourceBusinessHours { ID = 39, IdResource = 8, DayOfWeek = 6, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(12, 0) },
                new ResourceBusinessHours { ID = 40, IdResource = 9, DayOfWeek = 1, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 41, IdResource = 9, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 42, IdResource = 9, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 43, IdResource = 10, DayOfWeek = 2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 44, IdResource = 10, DayOfWeek = 3, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 45, IdResource = 10, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(20, 0) },
                new ResourceBusinessHours { ID = 46, IdResource = 10, DayOfWeek = 5, OpeningTime = new TimeOnly(13, 0), ClosingTime = new TimeOnly(20, 0) },
                new ResourceBusinessHours { ID = 47, IdResource = 10, DayOfWeek = 6, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 48, IdResource = 11, DayOfWeek = 1, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 49, IdResource = 11, DayOfWeek = 2, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 50, IdResource = 11, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 51, IdResource = 11, DayOfWeek = 4, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 52, IdResource = 11, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 53, IdResource = 11, DayOfWeek = 6, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 54, IdResource = 12, DayOfWeek = 1, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 55, IdResource = 12, DayOfWeek = 2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 56, IdResource = 12, DayOfWeek = 3, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 57, IdResource = 12, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 58, IdResource = 12, DayOfWeek = 5, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 59, IdResource = 13, DayOfWeek = 1, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 60, IdResource = 13, DayOfWeek = 2, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 61, IdResource = 13, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 62, IdResource = 13, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(19, 0) },
                new ResourceBusinessHours { ID = 63, IdResource = 13, DayOfWeek = 5, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(19, 0) },
                new ResourceBusinessHours { ID = 64, IdResource = 14, DayOfWeek = 1, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 65, IdResource = 14, DayOfWeek = 2, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 66, IdResource = 14, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 67, IdResource = 14, DayOfWeek = 4, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 68, IdResource = 14, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 69, IdResource = 15, DayOfWeek = 1, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 70, IdResource = 15, DayOfWeek = 2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 71, IdResource = 15, DayOfWeek = 3, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 72, IdResource = 15, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(20, 0) },
                new ResourceBusinessHours { ID = 73, IdResource = 15, DayOfWeek = 5, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(20, 0) },
                new ResourceBusinessHours { ID = 74, IdResource = 15, DayOfWeek = 6, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 75, IdResource = 15, DayOfWeek = 0, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 76, IdResource = 16, DayOfWeek = 1, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 77, IdResource = 16, DayOfWeek = 2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 78, IdResource = 16, DayOfWeek = 3, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 79, IdResource = 16, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 80, IdResource = 16, DayOfWeek = 5, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 81, IdResource = 17, DayOfWeek = 1, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 82, IdResource = 17, DayOfWeek = 2, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 83, IdResource = 17, DayOfWeek = 3, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 84, IdResource = 17, DayOfWeek = 4, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(19, 0) },
                new ResourceBusinessHours { ID = 85, IdResource = 17, DayOfWeek = 5, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(19, 0) },
                new ResourceBusinessHours { ID = 86, IdResource = 17, DayOfWeek = 6, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 87, IdResource = 17, DayOfWeek = 0, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(18, 0) },
                new ResourceBusinessHours { ID = 88, IdResource = 18, DayOfWeek = 2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 89, IdResource = 18, DayOfWeek = 3, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 90, IdResource = 18, DayOfWeek = 4, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 91, IdResource = 18, DayOfWeek = 5, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(17, 0) },
                new ResourceBusinessHours { ID = 92, IdResource = 18, DayOfWeek = 6, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 93, IdResource = 19, DayOfWeek = 3, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 94, IdResource = 19, DayOfWeek = 4, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 95, IdResource = 19, DayOfWeek = 5, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 96, IdResource = 19, DayOfWeek = 6, OpeningTime = new TimeOnly(9, 30), ClosingTime = new TimeOnly(16, 30) },
                new ResourceBusinessHours { ID = 97, IdResource = 19, DayOfWeek = 0, OpeningTime = new TimeOnly(12, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 98, IdResource = 20, DayOfWeek = 4, OpeningTime = new TimeOnly(13, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 99, IdResource = 20, DayOfWeek = 5, OpeningTime = new TimeOnly(13, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 100, IdResource = 20, DayOfWeek = 6, OpeningTime = new TimeOnly(13, 0), ClosingTime = new TimeOnly(16, 0) },
                new ResourceBusinessHours { ID = 101, IdResource = 21, DayOfWeek = 4, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 102, IdResource = 22, DayOfWeek = 3, OpeningTime = new TimeOnly(13, 0), ClosingTime = new TimeOnly(15, 0) },
                new ResourceBusinessHours { ID = 103, IdResource = 22, DayOfWeek = 3, OpeningTime = new TimeOnly(18, 0), ClosingTime = new TimeOnly(20, 0) }
                );


            modelBuilder.Entity<Questionnaires>().HasData(
                new Questionnaires { ID = 1, Name = "Évaluation", Description = "Reproduction du sondage en ligne", Active = true, CreatedDate = DateTime.Now.Date }
                );

            modelBuilder.Entity<QuestionnaireDataSources>().HasData(
                new QuestionnaireDataSources { ID = 1, Name = "Acquis Dimension", Active = true, CreatedDate = DateTime.Now.Date },
                new QuestionnaireDataSources { ID = 2, Name = "Besoins Maman Choix", Active = true, CreatedDate = DateTime.Now.Date },
                new QuestionnaireDataSources { ID = 3, Name = "Besoins Maman Liste", Active = true, CreatedDate = DateTime.Now.Date },
                new QuestionnaireDataSources { ID = 4, Name = "Thèmes liste", Active = true, CreatedDate = DateTime.Now.Date }
                );
            modelBuilder.Entity<QuestionnaireDataSourceOptions>().HasData(
                new QuestionnaireDataSourceOptions { ID = 1, IdQuestionnaireDataSource = 1, Active = true, DisplayText = "Acquis" },
                new QuestionnaireDataSourceOptions { ID = 2, IdQuestionnaireDataSource = 1, Active = true, DisplayText = "En cours" },
                new QuestionnaireDataSourceOptions { ID = 3, IdQuestionnaireDataSource = 1, Active = true, DisplayText = "Fragile" },
                new QuestionnaireDataSourceOptions { ID = 4, IdQuestionnaireDataSource = 1, Active = true, DisplayText = "Poursuivre le support par SRPFIQ" },
                new QuestionnaireDataSourceOptions { ID = 5, IdQuestionnaireDataSource = 2, Active = true, DisplayText = "Nommé" },
                new QuestionnaireDataSourceOptions { ID = 6, IdQuestionnaireDataSource = 2, Active = true, DisplayText = "Comblé" },
                new QuestionnaireDataSourceOptions { ID = 7, IdQuestionnaireDataSource = 3, Active = true, DisplayText = "Isolement" },
                new QuestionnaireDataSourceOptions { ID = 8, IdQuestionnaireDataSource = 3, Active = true, DisplayText = "Droits" },
                new QuestionnaireDataSourceOptions { ID = 9, IdQuestionnaireDataSource = 3, Active = true, DisplayText = "Première grossesse" },
                new QuestionnaireDataSourceOptions { ID = 10, IdQuestionnaireDataSource = 3, Active = true, DisplayText = "Adaptation" },
                new QuestionnaireDataSourceOptions { ID = 11, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Ressources « Accompagnement à la naissance »" },
                new QuestionnaireDataSourceOptions { ID = 12, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Droits à l’accouchement" },
                new QuestionnaireDataSourceOptions { ID = 13, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Droits de la famille" },
                new QuestionnaireDataSourceOptions { ID = 14, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Ressources matérielles" },
                new QuestionnaireDataSourceOptions { ID = 15, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Accueil au Québec" },
                new QuestionnaireDataSourceOptions { ID = 16, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Organisme « Les relevailles »" },
                new QuestionnaireDataSourceOptions { ID = 17, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Clinique spot" },
                new QuestionnaireDataSourceOptions { ID = 18, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Soutien administratif" },
                new QuestionnaireDataSourceOptions { ID = 19, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Ressources en post-natal" },
                new QuestionnaireDataSourceOptions { ID = 20, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Emploi" },
                new QuestionnaireDataSourceOptions { ID = 21, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Retour aux études" },
                new QuestionnaireDataSourceOptions { ID = 22, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Soutien au papa" },
                new QuestionnaireDataSourceOptions { ID = 23, IdQuestionnaireDataSource = 4, Active = true, DisplayText = "Sortir de l’isolement" }
                );

            modelBuilder.Entity<QuestionnaireQuestions>().HasData(
                new QuestionnaireQuestions { ID = 1, IdQuestionnaire = 1, Active = true, Order = 1, Name = "Besoins Mamans ", Title = "Besoins de la maman ", ShortTitle = "Besoins ", Instructions = "Sélectionnez les besoins nommés et/ou comblés ", IdMainDataType = 6, IdMainDataSource = 3, IdSubDataType = 3, IdSubDataSource = 2 },
                new QuestionnaireQuestions { ID = 2, IdQuestionnaire = 1, Active = true, Order = 2, Name = "Besoins Hors Mandat ", Title = "Besoins de la maman – Hors mandat ", ShortTitle = "Besoins Hors mandat ", Instructions = "Je connais les limites de mon rôle ", IdMainDataType = 7 },
                new QuestionnaireQuestions { ID = 3, IdQuestionnaire = 1, Active = true, Order = 3, Name = "Thèmes ", Title = "Thèmes abordés ", ShortTitle = "Thèmes ", Instructions = "Sélectionnez les thèmes ", IdMainDataType = 5, IdMainDataSource = 4 },
                new QuestionnaireQuestions { ID = 4, IdQuestionnaire = 1, Active = true, Order = 4, Name = "Immigration ", Title = "Immigration ", ShortTitle = "Immigration ", Instructions = "Dimension AVOIR (Ressources, accès aux services et situation personnelle) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 5, IdQuestionnaire = 1, Active = true, Order = 5, Name = "Gestion finance ", Title = "Gestion Finance ", ShortTitle = "Finance ", Instructions = "Dimension AVOIR (Ressources, accès aux services et situation personnelle) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 6, IdQuestionnaire = 1, Active = true, Order = 6, Name = "Accès services ", Title = "Compréhension – Accès aux services ", ShortTitle = "Accès services ", Instructions = "Dimension AVOIR (Ressources, accès aux services et situation personnelle) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 7, IdQuestionnaire = 1, Active = true, Order = 7, Name = "Décisions ", Title = "Désir de prendre des décisions éclairées ", ShortTitle = "Décisions éclairées ", Instructions = "Dimension SAVOIR (Bagages, Connaissances, compétences, conscience critique) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 8, IdQuestionnaire = 1, Active = true, Order = 8, Name = "Communication ", Title = "Communique des besoins et attentes, donne les limites aux intervenants ", ShortTitle = "Communication ", Instructions = "Dimension SAVOIR (Bagages, Connaissances, compétences, conscience critique) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 9, IdQuestionnaire = 1, Active = true, Order = 9, Name = "Savoir ", Title = "Active son savoir, son bagage à son bénéfice ", ShortTitle = "Savoir ", Instructions = "Dimension SAVOIR (Bagages, Connaissances, compétences, conscience critique) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 10, IdQuestionnaire = 1, Active = true, Order = 10, Name = "Conscience ", Title = "Conscience critique collective ", ShortTitle = "Conscience critique ", Instructions = "Dimension POUVOIR (Conscience critique et capacité d’influence collective) ", IdMainDataType = 2, IdMainDataSource = 1 },
                new QuestionnaireQuestions { ID = 11, IdQuestionnaire = 1, Active = true, Order = 11, Name = "Influence ", Title = "Prête à avoir une influence – future maman-relais ? ", ShortTitle = "Influence ", Instructions = "Dimension POUVOIR (Conscience critique et capacité d’influence collective) ", IdMainDataType = 2, IdMainDataSource = 1 }
                );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { ID = 1, Name = "Maman-Relais", Active = true, },
                new UserRole { ID = 2, Name = "Doulas", Active = true, },
                new UserRole { ID = 3, Name = "Gardienne", Active = true, },
                new UserRole { ID = 4, Name = "Navigatrice numérique", Active = true, },
                new UserRole { ID = 5, Name = "Super Maman-Relais", Active = true, }
                );

            modelBuilder.Entity<User>().HasData(
                new User { ID = 1, UserName = "Maman-Relais@srpfiq.ca", Active = true, FirstName = "Marie", LastName = "MacMamaRelais", PasswordHash = "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==" },
                new User { ID = 2, UserName = "Doulas@srpfiq.ca", Active = true, FirstName = "Magdalena", LastName = "Doulasovitch", PasswordHash = "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==" },
                new User { ID = 3, UserName = "Gardienne@srpfiq.ca", Active = true, FirstName = "Émilie", LastName = "Gardienolly", PasswordHash = "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==" },
                new User { ID = 4, UserName = "Super-Maman-Relais@srpfiq.ca", Active = true, FirstName = "Amber", LastName = "Sup Mama", PasswordHash = "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==" }
                );

            // Hard coded request temporary
            modelBuilder.Entity<Request>().HasData(
                new Request
                {
                    ID = 1,
                    FolioNumber = "FOL-0001",
                    FullName = "Alice Tremblay",
                    MedicalCoverage = "RAMQ",
                    ReceivedRequestAt = new DateTime(2025, 8, 1, 14, 30, 0, DateTimeKind.Utc),
                    PhoneNumber = "514-555-0101",
                    Email = "alice.tremblay@example.com",
                    Address = "123 Rue Fictive, Montréal, QC",
                    ZipCode = "H2X 1A4",
                    EstimatedDeliveryDate = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                    NbPregnancy = "2",
                    IsMonoparental = false,
                    SpokenLanguage = "français",
                    ImmigrationStatus = "Résident permanent",
                    NbChilds = 1,
                    ChildsAge = "4",
                    CreatedDate = new DateTime(2025, 8, 1, 14, 31, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 8, 1, 14, 31, 0, DateTimeKind.Utc)
                },
                new Request
                {
                    ID = 2,
                    FolioNumber = "FOL-0002",
                    FullName = "Magalie Lavoie",
                    MedicalCoverage = "Privée",
                    ReceivedRequestAt = new DateTime(2025, 8, 12, 13, 5, 0, DateTimeKind.Utc),
                    PhoneNumber = "418-555-0199",
                    Email = "bob.lavoie@example.com",
                    Address = "456 Avenue Bidon, Laval, QC",
                    ZipCode = "H7N 2B1",
                    EstimatedDeliveryDate = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                    NbPregnancy = "1",
                    IsMonoparental = true,
                    SpokenLanguage = "français, anglais",
                    ImmigrationStatus = "Citoyen canadien",
                    NbChilds = 2,
                    ChildsAge = "2, 6",
                    CreatedDate = new DateTime(2025, 8, 12, 13, 6, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 8, 12, 13, 6, 0, DateTimeKind.Utc)
                },
                new Request
                {
                    ID = 3,
                    FolioNumber = "FOL-0003",
                    FullName = "Chantal Nguyen",
                    MedicalCoverage = null,
                    ReceivedRequestAt = new DateTime(2025, 8, 20, 9, 45, 0, DateTimeKind.Utc),
                    PhoneNumber = null,
                    Email = "chantal.nguyen@example.com",
                    Address = "789 Boulevard Test, Québec, QC",
                    ZipCode = "G1K 3A4",
                    EstimatedDeliveryDate = null,
                    NbPregnancy = "1",
                    IsMonoparental = false,
                    SpokenLanguage = "français",
                    ImmigrationStatus = "Travailleur temporaire",
                    NbChilds = null,
                    ChildsAge = null,
                    CreatedDate = new DateTime(2025, 8, 20, 9, 46, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 8, 20, 9, 46, 0, DateTimeKind.Utc)
                }
            );

            modelBuilder.Entity<MaternalExperiences>()
                .HasOne(me => me.Request)
                .WithMany(r => r.MaternalExperiences)
                .HasForeignKey(me => me.IdRequest);

            modelBuilder.Entity<QuestionnaireAnswers>()
                .HasOne(qa => qa.Request)
                .WithMany(r => r.QuestionnaireAnswers)
                .HasForeignKey(qa => qa.IdRequest);

            modelBuilder.Entity<Meetings>()
                .HasOne(m => m.Request)
                .WithMany(r => r.Meetings)
                .HasForeignKey(m => m.IdRequest);

            modelBuilder.Entity<MaternalExperiences_MaternalExperiencesThemes>()
                .HasKey(x => new { x.IdMaternalExperiences, x.IdMaternalExperiencesThemes });

            modelBuilder.Entity<MaternalExperiences_MaternalExperiencesThemes>()
                .HasOne(x => x.MaternalExperience)
                .WithMany(x => x.MaternalExperiences_MaternalExperiencesThemes)
                .HasForeignKey(x => x.IdMaternalExperiences);

            modelBuilder.Entity<MaternalExperiences_MaternalExperiencesThemes>()
                .HasOne(x => x.MaternalExperiencesThemes)
                .WithMany(x => x.MaternalExperiences_MaternalExperiencesThemes)
                .HasForeignKey(x => x.IdMaternalExperiencesThemes);

            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.FirstName).IsRequired().HasMaxLength(200);
                e.Property(u => u.LastName).IsRequired().HasMaxLength(200);
                e.Property(u => u.UserName).IsRequired().HasMaxLength(255)
                    .UseCollation("Latin1_General_100_CI_AI");
                e.HasIndex(u => u.UserName).IsUnique();
                e.Property(u => u.PasswordHash).IsRequired();
                e.Property(u => u.MustChangePassword).HasDefaultValue(true);
                e.Property(u => u.Active).HasDefaultValue(true);
            });

            modelBuilder.Entity<UserRole>(e =>
            {
                e.Property(r => r.Name).IsRequired().HasMaxLength(200);
            });


            modelBuilder.Entity<User>()
                .HasMany(u => u.UserRoles)
                .WithMany(r => r.User)
                .UsingEntity<Dictionary<string, object>>(
                    "UserPermissions",
                    j => j.HasOne<UserRole>().WithMany().HasForeignKey("IdRole").OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<User>().WithMany().HasForeignKey("IdUser").OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.ToTable("UserPermissions");
                        j.HasKey("IdUser", "IdRole");

                        j.HasData(
                            new { IdUser = 1, IdRole = 1 },
                            new { IdUser = 2, IdRole = 2 },
                            new { IdUser = 3, IdRole = 3 },
                            new { IdUser = 4, IdRole = 4 }
                        );
                    });

            modelBuilder.Entity<User>()
                .HasMany(r => r.Request)
                .WithMany(u => u.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserAssignedRequests", j =>
                    {
                        j.Property<int>("ID").UseIdentityColumn();
                        j.Property<int>("UserID").HasColumnName("IdUser");
                        j.Property<int>("RequestID").HasColumnName("IdRequest");

                        j.HasData(
                            new { ID = 1, RequestID = 1, UserID = 1 },
                            new { ID = 2, RequestID = 1, UserID = 2 },
                            new { ID = 3, RequestID = 1, UserID = 3 },
                            new { ID = 4, RequestID = 1, UserID = 4 }
                        );

                    }
                );
            modelBuilder.Entity<Request>()
            .HasOne(r => r.UserClosedBy)
            .WithMany() // ou .WithMany("RequestsClosed") si l’inverse est défini
            .HasForeignKey(r => r.IdUserClosedBy);
        }
    }
}
