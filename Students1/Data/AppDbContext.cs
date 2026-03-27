using Microsoft.EntityFrameworkCore;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Students1.Data
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Group> Group { get; set; }
        public virtual DbSet<LoginPasswordStud> LoginPasswordStud { get; set; }
        public virtual DbSet<Speciality> Speciality { get; set; }
        public virtual DbSet<Students> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=ILNARAKAMAL46A1\\SQLEXPRESS03; Database=12; Trusted_Connection=True; TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(e => e.IdGroup);

                entity.Property(e => e.IdGroup).HasColumnName("ID_Group");

                entity.Property(e => e.IdSpeciality).HasColumnName("ID_Speciality");

                entity.Property(e => e.Number)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsFixedLength();

                entity.HasOne(d => d.IdSpecialityNavigation)
                    .WithMany(p => p.Group)
                    .HasForeignKey(d => d.IdSpeciality)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Group_Speciality");
            });

            modelBuilder.Entity<LoginPasswordStud>(entity =>
            {
                entity.HasKey(e => e.IdLogPassStud);

                entity.ToTable("Login_Password_Stud");

                entity.Property(e => e.IdLogPassStud).HasColumnName("ID_Log_Pass_Stud");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.Password)
                    .HasMaxLength(50)
                    .IsFixedLength();
            });

            modelBuilder.Entity<Speciality>(entity =>
            {
                entity.HasKey(e => e.IdSpeciality);

                entity.Property(e => e.IdSpeciality).HasColumnName("ID_Speciality");

                entity.Property(e => e.NameSpeciality)
                    .IsRequired()
                    .HasColumnName("Name_Speciality")
                    .HasMaxLength(50)
                    .IsFixedLength();
            });

            modelBuilder.Entity<Students>(entity =>
            {
                entity.HasKey(e => e.IdStud);

                entity.Property(e => e.IdStud).HasColumnName("ID_Stud");

                entity.Property(e => e.DateBirthday)
                    .HasColumnName("Date_Birthday")
                    .HasColumnType("date");

                entity.Property(e => e.IdGroup).HasColumnName("ID_Group");

                entity.Property(e => e.IdLogPassStud).HasColumnName("ID_Log_Pass_Stud");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsFixedLength();

                entity.Property(e => e.Patronumic)
                    .HasMaxLength(25)
                    .IsFixedLength();

                entity.Property(e => e.Photo).HasColumnType("image");

                entity.Property(e => e.Surname)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsFixedLength();

                entity.HasOne(d => d.IdGroupNavigation)
                    .WithMany(p => p.Students)
                    .HasForeignKey(d => d.IdGroup)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Students_Group");

                entity.HasOne(d => d.IdLogPassStudNavigation)
                    .WithMany(p => p.Students)
                    .HasForeignKey(d => d.IdLogPassStud)
                    .HasConstraintName("FK_Students_Login_Password_Stud");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
