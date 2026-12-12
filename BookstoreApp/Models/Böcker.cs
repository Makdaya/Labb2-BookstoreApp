using System;
using System.Collections.Generic;

namespace BookstoreApp.Models;

public partial class Böcker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Språk { get; set; } = null!;

    public decimal Pris { get; set; }
    public int? AntalSidor { get; set; }

    public DateOnly Utgivningsdatum { get; set; }

    public int KategoriId { get; set; }

    public int FörlagId { get; set; }

    public int? LandId { get; set; }

    public virtual Förlag Förlag { get; set; } = null!;

    public virtual Kategorier Kategori { get; set; } = null!;

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual Land? Land { get; set; }

    public virtual ICollection<Författare> Författares { get; set; } = new List<Författare>();

    public virtual ICollection<Målgrupper> Målgrupps { get; set; } = new List<Målgrupper>();
}
