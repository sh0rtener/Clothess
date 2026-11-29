namespace Clothess.Core.Clothes;

public sealed class ClothesImage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Url { get; init; } = null!;
    public int SortOrdering { get; init; }

    public static Result<ClothesImage> Create(Guid id, string url, int sortOrdering)
    {
        try
        {
            GuardException.ThrowIfStringNullOrEmpty(url, nameof(url));

            return Result<ClothesImage>.Success(
                new ClothesImage()
                {
                    Id = id,
                    SortOrdering = sortOrdering,
                    Url = url,
                }
            );
        }
        catch (CoreException ex)
        {
            return Result<ClothesImage>.Failure(new(ex.Message, null, ex));
        }
    }
}
