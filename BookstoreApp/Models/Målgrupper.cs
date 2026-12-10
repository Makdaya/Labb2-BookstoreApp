using System;
using System.Collections.Generic;

namespace BookstoreApp.Models;

public partial class Målgrupper
{
    public int Id { get; set; }

    public string Namn { get; set; } = null!;

    public virtual ICollection<Böcker> BokIsbns { get; set; } = new List<Böcker>();
}
