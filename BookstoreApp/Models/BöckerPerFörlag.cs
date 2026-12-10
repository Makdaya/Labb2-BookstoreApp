using System;
using System.Collections.Generic;

namespace BookstoreApp.Models;

public partial class BöckerPerFörlag
{
    public string Förlagsnamn { get; set; } = null!;

    public string Kategorinamn { get; set; } = null!;

    public int? AntalTitlar { get; set; }

    public decimal? Lagervärde { get; set; }
}
