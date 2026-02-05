public static class ForeachExtension
{

    public static void Foreach<T>(this IReadOnlyCollection<T> collection, Action<T> action)
    {
        foreach (var item in collection)
        {
            action(item);
        }
    }

}
