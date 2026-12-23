using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using WebApiHiSpeak.Entities;

namespace WebApiHiSpeak.Context;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CallHistory> CallHistories { get; set; }

    public virtual DbSet<Friend> Friends { get; set; }

    public virtual DbSet<StatusCall> StatusCalls { get; set; }

    public virtual DbSet<StatusFriendShip> StatusFriendShips { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("YourDataBase", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.46-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<CallHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("CallHistory");

            entity.HasIndex(e => e.StatusId, "CallHistory_StatusCall_FK");

            entity.HasIndex(e => e.UserCallOneId, "CallHistory_Users_FK");

            entity.HasIndex(e => e.UserCallTwoId, "CallHistory_Users_FK_1");

            entity.Property(e => e.DateStartCall).HasColumnType("datetime");

            entity.HasOne(d => d.Status).WithMany(p => p.CallHistories)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CallHistory_StatusCall_FK");

            entity.HasOne(d => d.UserCallOne).WithMany(p => p.CallHistoryUserCallOnes)
                .HasForeignKey(d => d.UserCallOneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CallHistory_Users_FK");

            entity.HasOne(d => d.UserCallTwo).WithMany(p => p.CallHistoryUserCallTwos)
                .HasForeignKey(d => d.UserCallTwoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CallHistory_Users_FK_1");
        });

        modelBuilder.Entity<Friend>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.StatusFriendShipId, "Friends_StatusFriendShip_FK");

            entity.HasIndex(e => e.UserOneId, "Friends_Users_FK");

            entity.HasIndex(e => e.UserTwoId, "Friends_Users_FK_1");

            entity.Property(e => e.DateFriendShip).HasColumnType("datetime");

            entity.HasOne(d => d.StatusFriendShip).WithMany(p => p.Friends)
                .HasForeignKey(d => d.StatusFriendShipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Friends_StatusFriendShip_FK");

            entity.HasOne(d => d.UserOne).WithMany(p => p.FriendUserOnes)
                .HasForeignKey(d => d.UserOneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Friends_Users_FK");

            entity.HasOne(d => d.UserTwo).WithMany(p => p.FriendUserTwos)
                .HasForeignKey(d => d.UserTwoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Friends_Users_FK_1");
        });

        modelBuilder.Entity<StatusCall>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("StatusCall");

            entity.Property(e => e.StatusName).HasMaxLength(100);
        });

        modelBuilder.Entity<StatusFriendShip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("StatusFriendShip");

            entity.Property(e => e.FriendShipName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.DateRegistration).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(100);
            entity.Property(e => e.Username).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
