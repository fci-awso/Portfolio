using System;
using Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace BL
{
    public partial class PortfolioContext : IdentityDbContext<IdentityUser>
    {
        public PortfolioContext()
        {
        }

        public PortfolioContext(DbContextOptions<PortfolioContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Tbabout> Tbabouts { get; set; }
        public virtual DbSet<Tbcontact> Tbcontacts { get; set; }
        public virtual DbSet<Tbeducation> Tbeducations { get; set; }
        public virtual DbSet<Tbexperience> Tbexperiences { get; set; }
        public virtual DbSet<TbexperienceDetail> TbexperienceDetails { get; set; }
        public virtual DbSet<Tbfield> Tbfields { get; set; }
        public virtual DbSet<Tbproject> Tbprojects { get; set; }
        public virtual DbSet<TbprojectImage> TbprojectImages { get; set; }
        public virtual DbSet<Tbservice> Tbservices { get; set; }
        public virtual DbSet<Tbsetting> Tbsettings { get; set; }
        public virtual DbSet<Tbskill> Tbskills { get; set; }
        public virtual DbSet<Tbuser> Tbusers { get; set; }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            if (!optionsBuilder.IsConfigured)
//            {
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
//                optionsBuilder.UseSqlServer("Server=.\\SQL;Database=Portfolio;Trusted_Connection=True;");
//            }
//        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasAnnotation("Relational:Collation", "Arabic_100_CI_AS");

            modelBuilder.Entity<Tbabout>(entity =>
            {
                entity.ToTable("TBAbout");

                entity.Property(e => e.BirthDate).HasColumnType("date");

                entity.Property(e => e.City)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Degree)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Details)
                    .IsRequired()
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.JobDetails)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.JobTitle)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbcontact>(entity =>
            {
                entity.ToTable("TBContact");

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(150)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Facebook)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Gmail)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Instagram)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Linkedin)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Skype)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Twitter)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.YouTube)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbeducation>(entity =>
            {
                entity.HasKey(e => e.EducationId);

                entity.ToTable("TBEducation");

                entity.HasIndex(e => e.EducationTitle, "uk_EducationTitle")
                    .IsUnique();

                entity.Property(e => e.EducationDescription)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.EducationDetails).UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.EducationEndDate).HasColumnType("date");

                entity.Property(e => e.EducationStartDate).HasColumnType("date");

                entity.Property(e => e.EducationTitle)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbexperience>(entity =>
            {
                entity.HasKey(e => e.ExperienceId);

                entity.ToTable("TBExperience");

                entity.HasIndex(e => e.ExperienceTitle, "uk_ExperienceTitle")
                    .IsUnique();

                entity.Property(e => e.ExperienceDescription)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.ExperienceEndDate).HasColumnType("date");

                entity.Property(e => e.ExperienceStartDate).HasColumnType("date");

                entity.Property(e => e.ExperienceTitle)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<TbexperienceDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TBExperienceDetail");

                entity.Property(e => e.ExperienceDetails)
                    .IsRequired()
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.HasOne(d => d.Experience)
                    .WithMany()
                    .HasForeignKey(d => d.ExperienceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TBExperienceDetail_TBExperience");
            });

            modelBuilder.Entity<Tbfield>(entity =>
            {
                entity.HasKey(e => e.FieldId);

                entity.ToTable("TBField");

                entity.HasIndex(e => e.FieldName, "uk_FieldName")
                    .IsUnique();

                entity.Property(e => e.FieldName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbproject>(entity =>
            {
                entity.HasKey(e => e.ProjectId);

                entity.ToTable("TBProject");

                entity.HasIndex(e => e.ProjectTitle, "uk_ProjectTitle")
                    .IsUnique();

                entity.Property(e => e.ProjectDescription)
                    .IsRequired()
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.ProjectEndDate).HasColumnType("date");

                entity.Property(e => e.ProjectImage)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.ProjectStartDate).HasColumnType("date");

                entity.Property(e => e.ProjectTitle)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.Tbprojects)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TBProject_TBField");
            });

            modelBuilder.Entity<TbprojectImage>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TBProjectImage");

                entity.Property(e => e.ProjectImage)
                    .IsRequired()
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.HasOne(d => d.Project)
                    .WithMany()
                    .HasForeignKey(d => d.ProjectId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TBProjectImage_TBProject");
            });

            modelBuilder.Entity<Tbservice>(entity =>
            {
                entity.HasKey(e => e.ServiceId);

                entity.ToTable("TBService");

                entity.HasIndex(e => e.ServiceTitle, "uk_ServiceTitle")
                    .IsUnique();

                entity.Property(e => e.ServiceDescription)
                    .IsRequired()
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.ServiceImage)
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.ServiceTitle)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbsetting>(entity =>
            {
                entity.ToTable("TBSetting");

                entity.Property(e => e.BackgroundImage)
                    .IsRequired()
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Cv)
                    .HasMaxLength(500)
                    .HasColumnName("CV")
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Logo)
                    .IsRequired()
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.PersonalImage)
                    .IsRequired()
                    .HasMaxLength(500)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.ShortName)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.WebsiteName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbskill>(entity =>
            {
                entity.HasKey(e => e.SkillId);

                entity.ToTable("TBSkill");

                entity.HasIndex(e => e.SkillTitle, "uk_SkillTitle")
                    .IsUnique();

                entity.Property(e => e.SkillTitle)
                    .IsRequired()
                    .HasMaxLength(150)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            modelBuilder.Entity<Tbuser>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.ToTable("TBUser");

                entity.HasIndex(e => e.Username, "uk_Username")
                    .IsUnique();

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
