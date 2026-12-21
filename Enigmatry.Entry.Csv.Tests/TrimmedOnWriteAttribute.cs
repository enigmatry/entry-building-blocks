using System.Linq.Expressions;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class TrimmedOnWriteAttribute : Attribute, IMemberMapper
{
    public void ApplyTo(MemberMap memberMap) =>
        memberMap.Data.WritingConvertExpression =
            (Expression<ConvertToString<TrimmedOnWriteRecord>>)(args => args.Value.Text!.Trim());
}
