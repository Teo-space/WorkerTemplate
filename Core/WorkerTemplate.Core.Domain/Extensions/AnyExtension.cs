public static class AnyExtension
{

    public static bool HasNoOne<T>(this IReadOnlyCollection<T> collection) => collection.Count == 0;
    public static bool HasAny<T>(this IReadOnlyCollection<T> collection) => collection.Count > 0;
    public static bool HasOne<T>(this IReadOnlyCollection<T> collection) => collection.Count == 1;
    public static bool HasMany<T>(this IReadOnlyCollection<T> collection) => collection.Count > 1;

}
