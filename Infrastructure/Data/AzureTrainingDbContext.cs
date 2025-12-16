using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OAuth2Demo.Infrastructure.Data
{
    public partial class AzureTrainingDbContext : DbContext
    {
        public AzureTrainingDbContext()
        {
        }

        public AzureTrainingDbContext(DbContextOptions<AzureTrainingDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TblMstRole> TblMstRoles { get; set; }
        public virtual DbSet<TblMstUser> TblMstUsers { get; set; }
        public virtual DbSet<TblProduct> TblProducts { get; set; }
        public virtual DbSet<TblUserRolesAssoc> TblUserRolesAssocs { get; set; }

        // Removed OnConfiguring to ensure DbContext uses configuration from Program.cs
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Leave empty. Configuration is handled in Program.cs via DI.
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TblMstRole>(entity =>
            {
                entity.HasKey(e => e.RoleId).HasName("PK__tblMstRo__8AFACE1AA24F8DC2");
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<TblMstUser>(entity =>
            {
                entity.HasKey(e => e.UserId).HasName("PK__tblMstUs__1788CC4CBB604634");
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblProduct>(entity =>
            {
                entity.HasKey(e => e.ProductId).HasName("PK__tblProdu__B40CC6CDF6F1C53A");
            });

            modelBuilder.Entity<TblUserRolesAssoc>(entity =>
            {
                entity.HasKey(e => e.UserRoleId).HasName("PK__tblUserR__3D978A352130CA7D");
                entity.Property(e => e.AssignedOn).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.Role)
                      .WithMany(p => p.TblUserRolesAssocs)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_UserRoles_Role");

                entity.HasOne(d => d.User)
                      .WithMany(p => p.TblUserRolesAssocs)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_UserRoles_User");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
