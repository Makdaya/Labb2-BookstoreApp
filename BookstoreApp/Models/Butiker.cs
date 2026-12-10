using System;
using System.Collections.Generic;

namespace BookstoreApp.Models;

public partial class Butiker
{
    public int Id { get; set; }

    public string Namn { get; set; } = null!;

    public string Gatuadress { get; set; } = null!;

    public string Postnummer { get; set; } = null!;

    public string Ort { get; set; } = null!;

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();
}
