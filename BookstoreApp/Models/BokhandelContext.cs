using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApp.Models;

public partial class BokhandelContext : DbContext
{
    public BokhandelContext()
    {
    }

    public BokhandelContext(DbContextOptions<BokhandelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Butiker> Butikers { get; set; }

    public virtual DbSet<Böcker> Böckers { get; set; }

    public virtual DbSet<BöckerPerFörlag> BöckerPerFörlags { get; set; }

    public virtual DbSet<Författare> Författares { get; set; }

    public virtual DbSet<Förlag> Förlags { get; set; }

    public virtual DbSet<Kategorier> Kategoriers { get; set; }

    public virtual DbSet<LagerSaldo> LagerSaldos { get; set; }

    public virtual DbSet<Land> Lands { get; set; }

    public virtual DbSet<Målgrupper> Målgruppers { get; set; }

    public virtual DbSet<TitlarPerFörfattare> TitlarPerFörfattares { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Bokhandel;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Butiker>(entity =>
        {
            entity.ToTable("Butiker");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Gatuadress).HasMaxLength(100);
            entity.Property(e => e.Namn).HasMaxLength(100);
            entity.Property(e => e.Ort).HasMaxLength(100);
            entity.Property(e => e.Postnummer).HasMaxLength(10);
        });

        modelBuilder.Entity<Böcker>(entity =>
        {
            entity.HasKey(e => e.Isbn13);

            entity.ToTable("Böcker");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.FörlagId).HasColumnName("FörlagID");
            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.LandId).HasColumnName("LandID");
            entity.Property(e => e.Pris).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Språk).HasMaxLength(50);
            entity.Property(e => e.Titel).HasMaxLength(200);

            entity.HasOne(d => d.Förlag).WithMany(p => p.Böckers)
                .HasForeignKey(d => d.FörlagId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Böcker_Förlag");

            entity.HasOne(d => d.Kategori).WithMany(p => p.Böckers)
                .HasForeignKey(d => d.KategoriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Böcker_Kategorier");

            entity.HasOne(d => d.Land).WithMany(p => p.Böckers)
                .HasForeignKey(d => d.LandId)
                .HasConstraintName("FK_Böcker_Land");

            entity.HasMany(d => d.Författares).WithMany(p => p.BokIsbns)
                .UsingEntity<Dictionary<string, object>>(
                    "BokFörfattare",
                    r => r.HasOne<Författare>().WithMany()
                        .HasForeignKey("FörfattareId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BokFörfattare_Författare"),
                    l => l.HasOne<Böcker>().WithMany()
                        .HasForeignKey("BokIsbn")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BokFörfattare_Böcker"),
                    j =>
                    {
                        j.HasKey("BokIsbn", "FörfattareId");
                        j.ToTable("BokFörfattare");
                        j.IndexerProperty<string>("BokIsbn")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("BokISBN");
                        j.IndexerProperty<int>("FörfattareId").HasColumnName("FörfattareID");
                    });

            entity.HasMany(d => d.Målgrupps).WithMany(p => p.BokIsbns)
                .UsingEntity<Dictionary<string, object>>(
                    "BokMålgrupp",
                    r => r.HasOne<Målgrupper>().WithMany()
                        .HasForeignKey("MålgruppId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BokMålgrupp_Målgrupper"),
                    l => l.HasOne<Böcker>().WithMany()
                        .HasForeignKey("BokIsbn")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BokMålgrupp_Böcker"),
                    j =>
                    {
                        j.HasKey("BokIsbn", "MålgruppId");
                        j.ToTable("BokMålgrupp");
                        j.IndexerProperty<string>("BokIsbn")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("BokISBN");
                        j.IndexerProperty<int>("MålgruppId").HasColumnName("MålgruppID");
                    });
        });

        modelBuilder.Entity<BöckerPerFörlag>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BöckerPerFörlag");

            entity.Property(e => e.Förlagsnamn).HasMaxLength(150);
            entity.Property(e => e.Kategorinamn).HasMaxLength(100);
            entity.Property(e => e.Lagervärde).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<Författare>(entity =>
        {
            entity.ToTable("Författare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
        });

        modelBuilder.Entity<Förlag>(entity =>
        {
            entity.ToTable("Förlag");

            entity.Property(e => e.Adress).HasMaxLength(150);
            entity.Property(e => e.Namn).HasMaxLength(150);
            entity.Property(e => e.Webbplats).HasMaxLength(200);
        });

        modelBuilder.Entity<Kategorier>(entity =>
        {
            entity.ToTable("Kategorier");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Beskrivning).HasMaxLength(250);
            entity.Property(e => e.Namn).HasMaxLength(100);
        });

        modelBuilder.Entity<LagerSaldo>(entity =>
        {
            entity.HasKey(e => new { e.ButikId, e.Isbn });

            entity.ToTable("LagerSaldo");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Isbn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN");

            entity.HasOne(d => d.Butik).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LagerSaldo_Butiker");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.Isbn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LagerSaldo_Böcker");
        });

        modelBuilder.Entity<Land>(entity =>
        {
            entity.ToTable("Land");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Landskod)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Namn).HasMaxLength(100);
        });

        modelBuilder.Entity<Målgrupper>(entity =>
        {
            entity.ToTable("Målgrupper");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Namn).HasMaxLength(100);
        });

        modelBuilder.Entity<TitlarPerFörfattare>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlarPerFörfattare");

            entity.Property(e => e.Lagervärde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Namn).HasMaxLength(101);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
