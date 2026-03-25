using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace DataAccessLayer
{
public class AppDbContext : DbContext
{
public DbSet<Book> Books { get; set; } = null!;
public DbSet<Category> Categories { get; set; } = null!;
public DbSet<Member> Members { get; set; } = null!;

public AppDbContext()
{
}

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
if (!optionsBuilder.IsConfigured)
{
optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true");
}
}

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<Book>().Property(b => b.Id).ValueGeneratedNever();
			modelBuilder.Entity<Category>().Property(c => c.Id).ValueGeneratedNever();
			modelBuilder.Entity<Member>().Property(m => m.Id).ValueGeneratedNever();
}
}
}

