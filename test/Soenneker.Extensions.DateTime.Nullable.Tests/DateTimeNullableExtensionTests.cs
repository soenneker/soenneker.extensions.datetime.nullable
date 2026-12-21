using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.DateTime.Nullable.Tests;

public class DateTimeNullableExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Compares_calendar_days_at_tick_boundaries()
    {
        System.DateTime? start = System.DateTime.MinValue;
        System.DateTime? missing = null;
        if (!start.IsEqualTo(start.Value.AddDays(1).AddTicks(-1)) || start.IsEqualTo(start.Value.AddDays(1)) ||
            start.IsEqualTo(missing) || !missing.IsEqualTo(null) ||
            !DateTimeNullableExtension.IsEqualTo(System.DateTime.MaxValue, System.DateTime.MaxValue.Date))
            throw new System.InvalidOperationException();
    }
}
