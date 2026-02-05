using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Multimidia_24__12_25.Models;

public partial class MultimidiaContext : DbContext
{
    public MultimidiaContext()
    {
    }

    public MultimidiaContext(DbContextOptions<MultimidiaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=YASH; Database=multimidia; Trusted_Connection=True; TrustServerCertificate=True ");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C7FDA84A8");

            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProfilePortfolio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
