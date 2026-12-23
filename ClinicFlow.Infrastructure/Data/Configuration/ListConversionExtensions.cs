using System.Text.Json;

using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ClinicFlow.Infrastructure.Data.Configuration;

public static class ListConversionExtensions
{
    /// <summary>
    /// ‏بيخزّن List&lt;T&gt; كنص JSON في عمود واحد (مثلًا [6,2]).
    /// ‏الـ ValueComparer ضروري: الدومين بيعدّل القايمة من جوّه (Clear + AddRange)،
    /// ‏ومن غيره EF مش هيلاحظ التغيير ومش هيحفظه.
    /// </summary>
    public static PropertyBuilder<List<T>> HasJsonListConversion<T>(this PropertyBuilder<List<T>> builder)
    {
        var converter = new ValueConverter<List<T>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<T>>(v, (JsonSerializerOptions?)null) ?? new List<T>());

        var comparer = new ValueComparer<List<T>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            v => v.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
            v => v.ToList());

        return builder.HasConversion(converter, comparer);
    }
}
