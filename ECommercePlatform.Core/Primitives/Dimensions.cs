namespace ECommercePlatform.Core.Primitives;

public readonly struct Dimensions(uint length, uint width, uint height)
{
    public readonly uint Length { get; } = length;
    public readonly uint Width { get; } = width;
    public readonly uint Height { get; } = height;

    public static bool ExceedOne(Dimensions left , Dimensions right) 
    {
        if (left.Length > right.Length) return true;
        if (left.Width > right.Width) return true;
        if (left.Height > right.Height) return true;
        return false;
    }
    public static bool HasAnyZero(Dimensions dimensions)
    {
        if (dimensions.Length == 0 || dimensions.Width == 0 || dimensions.Height == 0)
            return true;
        else return false;
    }
}
