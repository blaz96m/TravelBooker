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

    public virtual DbSet<AppSectionEntity> AppSections { get; set; }

    public virtual DbSet<UserAccountLoginEntity> UserAccountLogins { get; set; }

    public virtual DbSet<UserAccountLoginRoleEntity> UserAccountLoginRoles { get; set; }

    public virtual DbSet<UserAccountPermissionEntity> UserAccountPermissions { get; set; }

    public virtual DbSet<UserAccountRoleEntity> UserAccountRoles { get; set; }

    public virtual DbSet<UserAccountRolePermissionSectionEntity> UserAccountRolePermissionSections { get; set; }

    public virtual DbSet<UserAccountTokenEntity> UserAccountTokens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("User ID=postgres;Host=localhost;Database=travelBooker;Password=postgresql;Port=5432;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSectionEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("app_section_pkey");

            entity.ToTable("app_section");

            entity.HasIndex(e => e.Name, "app_section_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");
            entity.Property(e => e.Name)
                .HasMaxLength(300)
                .HasColumnName("name");
        });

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

        modelBuilder.Entity<UserAccountLoginRoleEntity>(entity =>
        {
            entity.HasKey(e => new { e.UserAccountLoginId, e.UserAccountRoleId }).HasName("user_account_login_role_pkey");

            entity.ToTable("user_account_login_role");

            entity.Property(e => e.UserAccountLoginId).HasColumnName("user_account_login_id");
            entity.Property(e => e.UserAccountRoleId).HasColumnName("user_account_role_id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");

            entity.HasOne(d => d.UserAccountLogin).WithMany(p => p.UserAccountLoginRoles)
                .HasForeignKey(d => d.UserAccountLoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_login");

            entity.HasOne(d => d.UserAccountRole).WithMany(p => p.UserAccountLoginRoles)
                .HasForeignKey(d => d.UserAccountRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_role");
        });

        modelBuilder.Entity<UserAccountPermissionEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_account_permission_pkey");

            entity.ToTable("user_account_permission");

            entity.HasIndex(e => e.Name, "user_account_permission_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");
            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<UserAccountRoleEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_account_role_pkey");

            entity.ToTable("user_account_role");

            entity.HasIndex(e => e.Name, "user_account_role_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<UserAccountRolePermissionSectionEntity>(entity =>
        {
            entity.HasKey(e => new { e.UserAccountRoleId, e.UserAccountPermissionId, e.AppSectionId }).HasName("user_account_role_permission_section_pkey");

            entity.ToTable("user_account_role_permission_section");

            entity.Property(e => e.UserAccountRoleId).HasColumnName("user_account_role_id");
            entity.Property(e => e.UserAccountPermissionId).HasColumnName("user_account_permission_id");
            entity.Property(e => e.AppSectionId).HasColumnName("app_section_id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");

            entity.HasOne(d => d.AppSection).WithMany(p => p.UserAccountRolePermissionSections)
                .HasForeignKey(d => d.AppSectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_app_section");

            entity.HasOne(d => d.UserAccountPermission).WithMany(p => p.UserAccountRolePermissionSections)
                .HasForeignKey(d => d.UserAccountPermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_permission");

            entity.HasOne(d => d.UserAccountRole).WithMany(p => p.UserAccountRolePermissionSections)
                .HasForeignKey(d => d.UserAccountRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_role");
        });

        modelBuilder.Entity<UserAccountTokenEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_account_token_pkey");

            entity.ToTable("user_account_token");

            entity.HasIndex(e => new { e.UserAccountLoginId, e.TokenType }, "uq_account_login_id_and_token_type").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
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
