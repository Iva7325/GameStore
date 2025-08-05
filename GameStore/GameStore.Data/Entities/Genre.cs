using System.ComponentModel.DataAnnotations;

namespace GameStore.Data.Entities;
public class Genre
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    public Guid? ParentGenreId { get; set; }

    public Genre? ParentGenre { get; set; }

    public ICollection<Genre> SubGenres { get; set; } =
        [];

    public ICollection<GameGenre> GameGenres { get; set; } =
        [];
}