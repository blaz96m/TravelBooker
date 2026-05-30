using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.Context;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<UserAccountLoginEntity> UserAccountLogins { get; set; }

    public virtual DbSet<UserAccountTokenEntity> UserAccountTokens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("User ID=postgres;Host=localhost;Database=travelBooker;Password=postgresql;Port=5432;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccountLoginEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_login_pkey");

            entity.ToTable("user_account_login");

            entity.HasIndex(e => e.Email, "uq_email").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated).HasColumnName("date_created");
            entity.Property(e => e.DateUpdated).HasColumnName("date_updated");
            entity.Property(e => e.Email)
                .HasMaxLength(320)
                .HasColumnName("email");
            entity.Property(e => e.IsDeactivationNotificationSent).HasColumnName("is_deactivation_notification_sent");
            entity.Property(e => e.IsVerified).HasColumnName("is_verified");
            entity.Property(e => e.Password)
                .HasMaxLength(256)
                .HasColumnName("password");
        });

        modelBuilder.Entity<UserAccountTokenEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_account_token_pkey");

            entity.ToTable("user_account_token");

            entity.HasIndex(e => new { e.UserAccountLoginId, e.TokenType }, "uq_account_login_id_and_token_type").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated).HasColumnName("date_created");
            entity.Property(e => e.DateUpdated).HasColumnName("date_updated");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.Token).HasColumnName("token");
            entity.Property(e => e.TokenType).HasColumnName("token_type");
            entity.Property(e => e.UserAccountLoginId).HasColumnName("user_account_login_id");

            entity.HasOne(d => d.UserAccountLogin).WithMany(p => p.UserAccountTokens)
                .HasForeignKey(d => d.UserAccountLoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
