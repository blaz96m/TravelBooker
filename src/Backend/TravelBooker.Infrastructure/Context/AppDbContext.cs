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

    public virtual DbSet<UserRefreshTokenEntity> UserRefreshTokens { get; set; }

    public virtual DbSet<UserSessionEntity> UserSessions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=ConnectionStrings:Postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSectionEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("app_section_pkey");

            entity.ToTable("app_section", "lookup");

            entity.HasIndex(e => e.Abrv, "uq_abrv").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Abrv).HasColumnName("abrv");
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
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");

            entity.HasOne(d => d.UserAccountLogin).WithMany(p => p.UserAccountLoginRoles)
                .HasForeignKey(d => d.UserAccountLoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_login");

            entity.HasOne(d => d.UserAccountRole).WithMany()
                .HasForeignKey(d => d.UserAccountRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_role");
        });

        modelBuilder.Entity<UserAccountPermissionEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_account_permission_pkey");

            entity.ToTable("user_account_permission", "lookup");

            entity.HasIndex(e => e.Abrv, "user_account_permission_abrv_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Abrv).HasColumnName("abrv");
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

            entity.ToTable("user_account_role", "lookup");

            entity.HasIndex(e => e.Abrv, "uq_user_account_role_abrv").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Abrv).HasColumnName("abrv");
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

            entity.ToTable("user_account_role_permission_section", "lookup");

            entity.Property(e => e.UserAccountRoleId).HasColumnName("user_account_role_id");
            entity.Property(e => e.UserAccountPermissionId).HasColumnName("user_account_permission_id");
            entity.Property(e => e.AppSectionId).HasColumnName("app_section_id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");

            entity.HasOne(d => d.AppSection).WithMany()
                .HasForeignKey(d => d.AppSectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_app_section");

            entity.HasOne(d => d.UserAccountPermission).WithMany()
                .HasForeignKey(d => d.UserAccountPermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account_permission");

            entity.HasOne(d => d.UserAccountRole).WithMany()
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

            entity.HasOne(d => d.UserAccountLogin).WithMany()
                .HasForeignKey(d => d.UserAccountLoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_account");
        });

        modelBuilder.Entity<UserRefreshTokenEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_refresh_token_pkey");

            entity.ToTable("user_refresh_token");

            entity.HasIndex(e => e.TokenHash, "uq_token_hash").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.LastActivityAt).HasColumnName("last_activity_at");
            entity.Property(e => e.TokenHash)
                .HasMaxLength(44)
                .HasColumnName("token_hash");
            entity.Property(e => e.UserSessionId).HasColumnName("user_session_id");

            entity.HasOne(d => d.UserSession).WithMany(p => p.UserRefreshTokens)
                .HasForeignKey(d => d.UserSessionId)
                .HasConstraintName("fk_user_session_id");
        });

        modelBuilder.Entity<UserSessionEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_session_pkey");

            entity.ToTable("user_session");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.DateUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_updated");
            entity.Property(e => e.Device).HasColumnName("device");
            entity.Property(e => e.Ip).HasColumnName("ip");
            entity.Property(e => e.UserAccountLoginId).HasColumnName("user_account_login_id");

            entity.HasOne(d => d.UserAccountLogin).WithMany()
                .HasForeignKey(d => d.UserAccountLoginId)
                .HasConstraintName("fk_user_account_login_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
