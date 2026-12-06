namespace GQS;

public static class EnumerableExtensions
{
    public static IEnumerable<TResult> MapIfIndexed<T, TResult>(
        this IEnumerable<T> source,
        Predicate<T> @if,
        Func<T, int, TResult> func)
    {
        var index = 0;
        foreach (var item in source)
        {
            if (@if(item))
            {
                yield return func(item, index);
            }

            index++;
        }
    }
}