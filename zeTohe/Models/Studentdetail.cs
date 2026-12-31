using System;
using System.Collections.Generic;

namespace zeTohe.Models;

public partial class Studentdetail
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Standard { get; set; }

    public string Phonenumber { get; set; } = null!;
}
