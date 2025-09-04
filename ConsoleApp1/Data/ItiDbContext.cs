using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;


namespace ConsoleApp1.Data
{
    internal class ItiDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-MQ1MBCB ; Database=Iti ; Trusted_connection=True");
        }

        #region by convention
        //public DbSet<Student> Students { get; set; }
        //public DbSet<Course> courses { get; set; }
        //public DbSet<Course_Inst> instructorCourses { get; set; }
        //public DbSet<Department> departments { get; set; }
        //public DbSet<Instructor> instructors { get; set; }
        //public DbSet<Stud_Course> studentsCourses { get; set; }
        //public DbSet<Topic> topics { get; set; }
        #endregion

        #region Fluent Apis
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entityBuider =>
            {


                entityBuider
                     .Property<string>("FName")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();

                entityBuider
                    .Property<string>("LName")
                   .HasColumnType("varchar(50)")
                   .HasMaxLength(50)
                   .IsRequired();

                entityBuider
                    .Property<int>("Age")
                   .IsRequired();
                   

                entityBuider.HasKey(s => s.Id);  

            });

            modelBuilder.Entity<Course>(entityBuider =>
            {

                entityBuider
                     .Property<string>("Name")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();

                
                entityBuider
                    .Property<int>("Duration")
                   .IsRequired();


                entityBuider.HasKey(c => c.Id);

            });

            modelBuilder.Entity<Instructor>(entityBuider =>
            {

                entityBuider
                     .Property<string>("Name")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();


                entityBuider.HasKey(i => i.Id);

            });

            modelBuilder.Entity<Stud_Course>(entityBuider =>
            {

                

                entityBuider.HasKey(p => new { p.Stud_ID, p.Course_Id });//Composite PK 

            });

            modelBuilder.Entity<Course_Inst>(entityBuider =>
            {



                entityBuider.HasKey(p => new { p.Inst_Id, p.Course_Id });//Composite PK 

            });

            modelBuilder.Entity<Department>(entityBuider =>
            {

                entityBuider
                     .Property<string>("Name")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();


                entityBuider.HasKey(d => d.Id);

            });

            modelBuilder.Entity<Topic>(entityBuider =>
            {

                entityBuider
                     .Property<string>("Name")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();


                entityBuider.HasKey(t =>t.Id);

            });
        }

        #endregion
    }
}
