using System;
using System.Collections.Generic;

namespace BookstoreApp.Models;

public partial class Förlag
{
    public int Id { get; set; }

    public string Namn { get; set; } = null!;

    public string? Adress { get; set; }

    public string? Webbplats { get; set; }

    public virtual ICollection<Böcker> Böckers { get; set; } = new List<Böcker>();
}
