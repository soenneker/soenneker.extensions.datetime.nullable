using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.DateTime.Nullable;

/// <summary>
/// Provides calendar-date comparison for nullable <see cref="System.DateTime"/> values.
/// </summary>
public static class DateTimeNullableExtension
{
    /// <summary>
    /// Determines whether the nullable date part of the current <see cref="System.DateTime"/> object is equal to the nullable date part of another <see cref="System.DateTime"/> object.
    /// </summary>
    /// <param name="dateTime">The nullable <see cref="System.DateTime"/> object to compare to the target.</param>
    /// <param name="target">The nullable <see cref="System.DateTime"/> object to compare with the current object.</param>
    /// <returns>true if both dates are null or if the date parts of <paramref name="dateTime"/> and <paramref name="target"/> are equal; otherwise, false.</returns>
    [Pure]
    public static bool IsEqualTo(this System.DateTime? dateTime, System.DateTime? target)
    {
        if (!dateTime.HasValue || !target.HasValue)
            return dateTime.HasValue == target.HasValue;

        return (ulong)dateTime.GetValueOrDefault().Ticks / System.TimeSpan.TicksPerDay ==
               (ulong)target.GetValueOrDefault().Ticks / System.TimeSpan.TicksPerDay;
    }
}
