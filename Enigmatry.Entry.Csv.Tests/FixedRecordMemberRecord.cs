using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class FixedRecordMemberRecord
{
    [TypeConverter(typeof(FixedRecordConverter))]
    public int Value { get; init; }
}
