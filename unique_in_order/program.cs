using System;
using System.Collections.Generic;
using System.Linq;

namespace unique_in_order;

public static class Kata
{
    public static IEnumerable<T> UniqueInOrder<T>(
		this IEnumerable<T> iterable, 
		IEqualityComparer<T> comparer = null!) 
    {
        ArgumentNullException.ThrowIfNull(iterable);
        comparer ??= EqualityComparer<T>.Default;

        using var enumerator = iterable.GetEnumerator();
        if (!enumerator.MoveNext())
            yield break;

        T previous = enumerator.Current;
        yield return previous;

        while (enumerator.MoveNext())
        {
            T current = enumerator.Current;
            if (!comparer.Equals(previous, current))
            {
                previous = current;
                yield return current;
            }
        }
    }
}