using Microsoft.EntityFrameworkCore;
using Task_Manager.Infrastructure.Services.Entity;

namespace Task_Manager.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaskEntity> Tasks { get; set; }
    public DbSet<UserEntity> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<UserEntity>()
            .HasKey(x => x.Id);


        modelBuilder.Entity<TaskEntity>()
            .HasKey(x => x.Id);


        modelBuilder.Entity<UserEntity>()
            .HasIndex(x => x.Email)
            .IsUnique();


        modelBuilder.Entity<TaskEntity>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}