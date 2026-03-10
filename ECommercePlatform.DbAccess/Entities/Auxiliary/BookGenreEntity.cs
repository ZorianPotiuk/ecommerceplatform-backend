using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Entities.Auxiliary;

public sealed class BookGenreEntity
{
    public Guid BookId { get; set; }
    public string Genre { get; set; } = null!;
    public BookEntity BookEntity { get; set; } = null!;
}
  