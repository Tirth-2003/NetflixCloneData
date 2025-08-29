using System;
using System.Collections.Generic;

namespace NetflixCloneData.Models;

public partial class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Genre { get; set; }

    public int? ReleasedYear { get; set; }

    public decimal? Rating { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }
}
