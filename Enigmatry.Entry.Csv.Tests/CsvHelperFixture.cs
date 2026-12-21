using System.Globalization;
using System.Numerics;
using System.Text;
using CsvHelper;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.Csv.Tests;

[Category("unit")]
internal sealed class CsvHelperFixture
{
    [TestCaseSource(nameof(WriteTestCases))]
    public void WriteRecords(CsvWriteTestCase testCase)
    {
        var helper = ACsvHelper(testCase.Options);

        var result = WriteRecords(helper, testCase.Users);

        foreach (var csvRow in testCase.CsvRows)
        {
            result.ShouldContain(csvRow);
        }
    }

    [Test]
    public void WriteRecordsToStream_ShouldNotDisposeStream()
    {
        List<User> users = [AUser];
        var helper = ACsvHelper(options => options.WithEncoding(Encoding.UTF8));

        var result = helper.WriteRecordsToStream(users);

        var readAction = () => result.ReadByte();
        readAction.ShouldNotThrow();
    }

    [TestCaseSource(nameof(WriteTestCases))]
    public void WriteRecordsToStream(CsvWriteTestCase testCase)
    {
        var helper = ACsvHelper(testCase.Options);

        var result = WriteRecordsToStream(helper, testCase.Users);

        foreach (var csvRow in testCase.CsvRows)
        {
            result.ShouldContain(csvRow);
        }
    }

    private static IEnumerable<TestCaseData> WriteTestCases()
    {
        yield return AWriteTestCase(
            [
                "FirstName;LastName;Age;Username;Ingelogd op;SomeDateTime",
                "John;Doe;30;john.doe;2023-12-19 09:30:00;2022-04-27 09:30:00"
            ],
            [AUser],
            options => options.WithEncoding(Encoding.UTF8).WithCulture(DutchCulture),
            "DutchCulture");
        yield return AWriteTestCase(
            [
                "Ime;Prezime;Starost;Korisničko ime;Datum logovanja;Neki datum",
                "John;Doe;30;john.doe;2023-12-19 09:30:00;2022-04-27 09:30:00"
            ],
            [AUser],
            options => options.WithEncoding(Encoding.UTF8).WithCulture(SerbianCulture).WithHeaderNameReplacer(SimulateSerbianStringLocalizer),
            "SerbianCulture");
        yield return AWriteTestCase(
            [
                "FirstName-FirstName;LastName-LastName;Age-Age;Username-Username;Ingelogd op-Ingelogd op;SomeDateTime-SomeDateTime",
                "John;Doe;30;john.doe;2023-12-19 09:30:00;2022-04-27 09:30:00"
            ],
            [AUser],
            options => options.WithEncoding(Encoding.UTF8).WithCulture(DutchCulture)
                .WithHeaderNameReplacer(DuplicateHeaderNameReplacer),
            "DutchCulture_ReplaceColumnNames");
    }

    [TestCaseSource(nameof(ReadTestCases))]
    public void ReadRecords(CsvReadTestCase testCase)
    {
        using var stream = AsCsvStream(testCase.Csv);
        var helper = ACsvHelper(testCase.OptionsBuilder);

        var row = helper.GetRecords(stream).First();
        var user = testCase.User;

        row.FirstName.ShouldBe(user.FirstName);
        row.LastName.ShouldBe(user.LastName);
        row.Age.ShouldBe(user.Age);
        row.Username.ShouldBe(user.Username);
    }

    private static IEnumerable<TestCaseData> ReadTestCases()
    {
        yield return AReadTestCase(
            "FirstName;LastName;Age;Username;Ingelogd op;SomeDateTime\n" +
            "John;Doe;30;john.doe;2022-04-30 09:30:00;2022-04-27 09:30:00",
            AUser,
            options => options.WithCulture(DutchCulture),
            "DutchCulture");
        yield return AReadTestCase(
            "Ime;Prezime;Starost;Korisničko ime;Datum logovanja;Neki datum\n" +
            "John;Doe;30;john.doe;2022-04-30 09:30:00;2022-04-27 09:30:00",
            AUser,
            options => options.WithCulture(SerbianCulture).WithHeaderNameReplacer(SimulateSerbianStringLocalizer),
            "SerbianCulture");
        yield return AReadTestCase(
            "FirstName-FirstName;LastName-LastName;Age-Age;Username-Username;Ingelogd op-Ingelogd op;SomeDateTime-SomeDateTime\n" +
            "John;Doe;30;john.doe;2022-04-30 09:30:00;2022-04-27 09:30:00",
            AUser,
            options => options.WithCulture(DutchCulture).WithHeaderNameReplacer(DuplicateHeaderNameReplacer),
            "DutchCulture_ReplaceColumnNames");
    }

    [TestCase("=HYPERLINK(\"x\")", "\"'=HYPERLINK(\"\"x\"\")\"")]
    [TestCase("=1+1", "\"'=1+1\"")]
    [TestCase("+x", "\"'+x\"")]
    [TestCase("-x", "\"'-x\"")]
    [TestCase("@x", "\"'@x\"")]
    [TestCase("\tx", "\"'\tx\"")]
    [TestCase("\rx", "\"'\rx\"")]
    [TestCase("=one\"two", "\"'=one\"\"two\"")]
    [TestCase("=one;two", "\"'=one;two\"")]
    public void WriteRecordsEscapesFormulaText(string value, string expectedField)
    {
        var helper = new CsvHelper<TextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new TextRecord { Value = value }]);

        result.ShouldBe(ACsv("Value", expectedField));
    }

    [TestCase("=HYPERLINK(\"x\")", "\"'=HYPERLINK(\"\"x\"\")\"")]
    [TestCase("+x", "\"'+x\"")]
    public void WriteRecordsToStreamEscapesFormulaText(string value, string expectedField)
    {
        var helper = new CsvHelper<TextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecordsToStream(helper, [new TextRecord { Value = value }]);

        result.ShouldBe(ACsv("Value", expectedField));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextFromMemberConverter()
    {
        var helper = new CsvHelper<ConvertedTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ConvertedTextRecord { Value = " =1+1" }]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\""));
    }

    [TestCaseSource(nameof(ObjectValueTestCases))]
    public void WriteRecordsEscapesOnlyTextInObjectMember(object value, string expectedField)
    {
        var helper = new CsvHelper<ObjectRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ObjectRecord { Value = value }]);

        result.ShouldBe(ACsv("Value", expectedField));
    }

    private static IEnumerable<TestCaseData> ObjectValueTestCases()
    {
        yield return new TestCaseData("=1+1", "\"'=1+1\"");
        yield return new TestCaseData(-12.5m, "-12,5");
        yield return new TestCaseData(-3, "-3");
        yield return new TestCaseData(-1.5, "-1,5");
        yield return new TestCaseData((Half)(-1.5), "-1,5");
        yield return new TestCaseData((Int128)(-3), "-3");
        yield return new TestCaseData(new BigInteger(-3), "-3");
        yield return new TestCaseData(TimeSpan.FromHours(-1), "-01:00:00");
        yield return new TestCaseData((DayOfWeek)(-1), "-1");
        yield return new TestCaseData('=', "=");
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInReferencedRecord()
    {
        var helper = new CsvHelper<NestedTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new NestedTextRecord { Inner = new TextRecord { Value = "=1+1" } }]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsQuotesOnlyTheEscapedField()
    {
        var helper = new CsvHelper<TextPairRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new TextPairRecord { First = "=x", Second = "y" }]);

        result.ShouldBe(ACsv("First;Second", "\"'=x\";y"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInArrayMember()
    {
        var helper = new CsvHelper<CollectionRecord<string[]>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new CollectionRecord<string[]> { Name = "n", Items = ["=1+1", "x"] }]);

        result.ShouldBe(ACsv("Name;Items", "n;\"'=1+1\";x"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInListMember()
    {
        var helper = new CsvHelper<CollectionRecord<List<string>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new CollectionRecord<List<string>> { Name = "n", Items = ["x", "@y"] }]);

        result.ShouldBe(ACsv("Name;Items", "n;x;\"'@y\""));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInDictionaryMember()
    {
        var helper = new CsvHelper<CollectionRecord<Dictionary<string, string>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper,
            [new CollectionRecord<Dictionary<string, string>> { Name = "n", Items = new() { ["a"] = "ok", ["b"] = "-x" } }]);

        result.ShouldBe(ACsv("Name;Items", "n;ok;\"'-x\""));
    }

    [Test]
    public void WriteRecordsEscapesOnlyTextItemsInObjectListMember()
    {
        var helper = new CsvHelper<CollectionRecord<List<object>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper,
            [new CollectionRecord<List<object>> { Name = "n", Items = ["=1+1", -3, "x"] }]);

        result.ShouldBe(ACsv("Name;Items", "n;\"'=1+1\";-3;x"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInObjectArrayMember()
    {
        var helper = new CsvHelper<CollectionRecord<object[]>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new CollectionRecord<object[]> { Name = "n", Items = ["=1+1"] }]);

        result.ShouldBe(ACsv("Name;Items", "n;\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInCollectionNestedInDictionaryMember()
    {
        var helper = new CsvHelper<CollectionRecord<Dictionary<string, object>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper,
            [new CollectionRecord<Dictionary<string, object>>
            {
                Name = "n", Items = new() { ["a"] = new List<string> { "=1+1", "x" }, ["b"] = -3 }
            }]);

        result.ShouldBe(ACsv("Name;Items", "n;\"'=1+1\";x;-3"));
    }

    [Test]
    public void WriteRecordsGivesItemConverterTheOriginalItem()
    {
        var helper = new CsvHelper<ItemConverterListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ItemConverterListRecord { Items = ["=x", "ok"], Next = "plain" }]);

        result.ShouldBe(ACsv("Items;Next", "[=x];[ok];plain"));
    }

    [Test]
    public void WriteRecordsWritesEveryItemOfConsumingCollectionMember()
    {
        var helper = new CsvHelper<CollectionRecord<IEnumerable<string>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper,
            [new CollectionRecord<IEnumerable<string>> { Name = "n", Items = ConsumingTextSource.Of("a", "b", "c") }]);

        result.ShouldBe(ACsv("Name;Items", "n;a;b;c"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextInConsumingCollectionMember()
    {
        var helper = new CsvHelper<CollectionRecord<IEnumerable<string>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper,
            [new CollectionRecord<IEnumerable<string>> { Name = "n", Items = ConsumingTextSource.Of("=x") }]);

        result.ShouldBe(ACsv("Name;Items", "n;\"'=x\""));
    }

    [Test]
    public void WriteRecordsProjectsLazyCollectionMemberOncePerItem()
    {
        var projections = 0;
        var items = new[] { "a", "b" }.Select(item =>
        {
            projections++;
            return item;
        });
        var helper = new CsvHelper<CollectionRecord<IEnumerable<string>>>(options => options.WithCulture(DutchCulture));

        WriteRecords(helper, [new CollectionRecord<IEnumerable<string>> { Name = "n", Items = items }]);

        projections.ShouldBe(2);
    }

    [Test]
    public void WriteRecordsEnumeratesIteratorCollectionMemberOnce()
    {
        var source = new TrackedTextSource();
        var helper = new CsvHelper<CollectionRecord<IEnumerable<string>>>(options => options.WithCulture(DutchCulture));

        WriteRecords(helper, [new CollectionRecord<IEnumerable<string>> { Name = "n", Items = source.Iterate("a", "=x") }]);

        (source.Opened, source.Disposed).ShouldBe((1, 1));
    }

    [Test]
    public void WriteRecordsDisposesIteratorCollectionMemberWhenWritingFails()
    {
        var source = new TrackedTextSource();
        var helper = new CsvHelper<CollectionRecord<IEnumerable<string>>>(options => options.WithCulture(DutchCulture));

        Should.Throw<WriterException>(() =>
            helper.WriteRecords([new CollectionRecord<IEnumerable<string>> { Name = "n", Items = source.Iterate("a", null!) }]));

        (source.Opened, source.Disposed).ShouldBe((1, 1));
    }

    [Test]
    public void WriteRecordsEscapesItemsWrittenAsTextByCustomConverter()
    {
        var helper = new CsvHelper<StringListWriteFieldRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new StringListWriteFieldRecord { Items = ["=x", "ok"], Next = "plain" }]);

        result.ShouldBe(ACsv("Items;Next", "\"'=x\";ok;plain"));
    }

    [Test]
    public void WriteRecordsDecidesEscapingPerWrittenOverloadInCustomConverter()
    {
        var helper = new CsvHelper<MixedOverloadListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new MixedOverloadListRecord { Items = ["=label", -3m], Next = "plain" }]);

        result.ShouldBe(ACsv("Items;Next", "\"'=label\";\"'-3\";plain"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextJoinedByCustomConverter()
    {
        var helper = new CsvHelper<JoinedListRecord<string>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new JoinedListRecord<string> { Items = ["=1+1", "x"] }]);

        result.ShouldBe(ACsv("Items", "\"'=1+1, x\""));
    }

    [Test]
    public void WriteRecordsLeavesNumbersJoinedByCustomConverterUnchanged()
    {
        var helper = new CsvHelper<JoinedListRecord<int>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new JoinedListRecord<int> { Items = [-3] }]);

        result.ShouldBe(ACsv("Items", "-3"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextJoinedFromNullableCharsByCustomConverter()
    {
        var helper = new CsvHelper<JoinedListRecord<char?>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new JoinedListRecord<char?> { Items = ['=', '1', '+', '1'] }]);

        result.ShouldBe(ACsv("Items", "\"'=, 1, +, 1\""));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextOfRecordWrittenByNonTextMemberConverter()
    {
        var helper = new CsvHelper<FixedRecordMemberRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new FixedRecordMemberRecord()]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\";\"'=2+2\""));
    }

    [Test]
    public void WriteRecordsLeavesNumbersOfRecordWrittenByTextMemberConverterUnchanged()
    {
        var helper = new CsvHelper<ItemRecordListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ItemRecordListRecord { Items = [new NumberRecord { Amount = -3m, Count = -4 }] }]);

        result.ShouldBe(ACsv("Items", "-3;-4"));
    }

    [Test]
    public void WriteRecordsEscapesFallbackReturnedAfterFailedTypedWrite()
    {
        var helper = new CsvHelper<FallbackTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new FallbackTextRecord { Value = "x" }]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsEscapesFallbackWrittenAfterFailedTypedWrite()
    {
        var helper = new CsvHelper<WrittenFallbackTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new WrittenFallbackTextRecord { Value = "x" }]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsEscapesFieldsWrittenAfterFailedHeaderWrite()
    {
        var helper = new CsvHelper<FailedHeaderRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new FailedHeaderRecord { Value = "x" }]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\";\"'=2+2\""));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextWrittenThroughRowByMemberConverter()
    {
        var helper = new CsvHelper<RowTrimmedTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new RowTrimmedTextRecord { Value = " =1+1", Next = "n" }]);

        result.ShouldBe(ACsv("Value;Next", "\"'=1+1\";n"));
    }

    [Test]
    public void WriteRecordsEscapesDictionaryValueWrittenByCustomConverter()
    {
        var helper = new CsvHelper<DescriptionRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new DescriptionRecord { Values = new() { ["description"] = "=1+1" } }]);

        result.ShouldBe(ACsv("Values", "\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsEscapesOnlyTextItemsWrittenPerTypeByCustomConverter()
    {
        var helper = new CsvHelper<PerTypeItemListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new PerTypeItemListRecord { Items = ["=1+1", -3] }]);

        result.ShouldBe(ACsv("Items", "\"'=1+1\";-3"));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextWrittenUnquotedByMemberConverter()
    {
        var helper = new CsvHelper<UnquotedTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new UnquotedTextRecord { Value = "=1+1" }]);

        result.ShouldBe(ACsv("Value", "\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsWritesFieldsOfConverterUsingWriterInterface()
    {
        var helper = new CsvHelper<WriterCastingListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new WriterCastingListRecord { Items = ["=x", "ok"] }]);

        result.ShouldBe(ACsv("Items", "\"'=x\";ok"));
    }

    [Test]
    public void WriteRecordsEscapesOnlyTextConstants()
    {
        var helper = new CsvHelper<ConstantRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ConstantRecord { Name = "n" }]);

        result.ShouldBe(ACsv("Name;Count;Formula", "n;-3;\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextFromWritingConvertExpression()
    {
        var helper = new CsvHelper<TrimmedOnWriteRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new TrimmedOnWriteRecord { Text = " =1+1" }]);

        result.ShouldBe(ACsv("Text", "\"'=1+1\""));
    }

    [Test]
    public void WriteRecordsEscapesFormulaTextOfValueObjects()
    {
        var helper = new CsvHelper<ValueObjectRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ValueObjectRecord { Email = new Email("=1+1"), Price = new Money(-12.5m) }]);

        result.ShouldBe(ACsv("Email;Price", "\"'=1+1\";\"'-12,50\""));
    }

    [Test]
    public void WriteRecordsLeavesNumberFormattedByMemberConverterUnchanged()
    {
        var helper = new CsvHelper<FormattedAmountRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new FormattedAmountRecord { Amount = -12.5m }]);

        result.ShouldBe(ACsv("Amount", "-12,50"));
    }

    [Test]
    public void WriteRecordsEscapesOnlyTextItemsWhenConverterInheritsCollectionWriting()
    {
        var helper = new CsvHelper<InheritedListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new InheritedListRecord { Items = ["=x", -3] }]);

        result.ShouldBe(ACsv("Items", "\"'=x\";-3"));
    }

    [Test]
    public void WriteRecordsDoesNotQuoteNextFieldWhenItemConverterWritesNothing()
    {
        var helper = new CsvHelper<ItemConverterListRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new ItemConverterListRecord { Items = ["=omit"], Next = "plain" }]);

        result.ShouldBe(ACsv("Items;Next", "plain"));
    }

    [Test]
    public void WriteRecordsLeavesNumbersInCollectionMembersUnchanged()
    {
        var helper = new CsvHelper<CollectionRecord<List<int>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new CollectionRecord<List<int>> { Name = "n", Items = [-3] }]);

        result.ShouldBe(ACsv("Name;Items", "n;-3"));
    }

    [Test]
    public void WriteRecordsLeavesNumbersInDictionaryMemberUnchanged()
    {
        var helper = new CsvHelper<CollectionRecord<Dictionary<string, int>>>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper,
            [new CollectionRecord<Dictionary<string, int>> { Name = "n", Items = new() { ["a"] = -3 } }]);

        result.ShouldBe(ACsv("Name;Items", "n;-3"));
    }

    [Test]
    public void WriteRecordsWritesCollectionItemsRawWhenEscapingIsTurnedOff()
    {
        var helper = new CsvHelper<CollectionRecord<string[]>>(options =>
            options.WithCulture(DutchCulture).WithoutFormulaInjectionEscaping());

        var result = WriteRecords(helper, [new CollectionRecord<string[]> { Name = "n", Items = ["=1+1", "x"] }]);

        result.ShouldBe(ACsv("Name;Items", "n;=1+1;x"));
    }

    [TestCase("plain", "plain")]
    [TestCase("a=b", "a=b")]
    [TestCase("'abc", "'abc")]
    [TestCase("'=foo", "'=foo")]
    [TestCase("", "")]
    [TestCase(null, "")]
    [TestCase("a;b", "\"a;b\"")]
    public void WriteRecordsLeavesOtherTextUnchanged(string? value, string expectedField)
    {
        var helper = new CsvHelper<TextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new TextRecord { Value = value }]);

        result.ShouldBe(ACsv("Value", expectedField));
    }

    [Test]
    public void WriteRecordsWritesConfiguredNullValueUnescaped()
    {
        var helper = new CsvHelper<NullMarkerTextRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new NullMarkerTextRecord { Value = null }]);

        result.ShouldBe(ACsv("Value", "-"));
    }

    [Test]
    public void ConfiguredNullValueReadsBackAsNull()
    {
        var helper = new CsvHelper<NullMarkerTextRecord>(options => options.WithCulture(DutchCulture));
        using var stream = helper.WriteRecordsToStream([new NullMarkerTextRecord { Value = null }]);

        var row = helper.GetRecords(stream).First();

        row.Value.ShouldBeNull();
    }

    [Test]
    public void WriteRecordsLeavesNegativeNumbersUnchanged()
    {
        var helper = new CsvHelper<NumberRecord>(options => options.WithCulture(DutchCulture));

        var result = WriteRecords(helper, [new NumberRecord { Amount = -12.5m, Count = -3 }]);

        result.ShouldBe(ACsv("Amount;Count", "-12,5;-3"));
    }

    [TestCase("-Value")]
    [TestCase("'-Total")]
    public void WriteRecordsLeavesHeaderNamesUnchanged(string header)
    {
        var helper = new CsvHelper<TextRecord>(options =>
            options.WithCulture(DutchCulture).WithHeaderNameReplacer(_ => header));

        var result = WriteRecords(helper, [new TextRecord { Value = "x" }]);

        result.ShouldBe(ACsv(header, "x"));
    }

    [TestCase("=1+1")]
    [TestCase("+x")]
    [TestCase("'=x")]
    public void WriteRecordsWritesTextRawWhenEscapingIsTurnedOff(string value)
    {
        var helper = new CsvHelper<TextRecord>(options =>
            options.WithCulture(DutchCulture).WithoutFormulaInjectionEscaping());

        var result = WriteRecords(helper, [new TextRecord { Value = value }]);

        result.ShouldBe(ACsv("Value", value));
    }

    [Test]
    public void GetRecordsKeepsLeadingApostrophe()
    {
        using var stream = AsCsvStream("Value\n\"'=foo\"");
        var helper = new CsvHelper<TextRecord>(options => options.WithCulture(DutchCulture));

        var row = helper.GetRecords(stream).First();

        row.Value.ShouldBe("'=foo");
    }

    private static string ACsv(string header, string row) =>
        Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble()) + header + "\r\n" + row + "\r\n";

    private static TestCaseData AReadTestCase(string csv, User user, Action<CsvHelperOptions> optionsBuilder,
        string testName) =>
        new(new CsvReadTestCase(csv, user, optionsBuilder)) { TestName = testName };

    public record CsvReadTestCase(string Csv, User User, Action<CsvHelperOptions> OptionsBuilder);

    private static TestCaseData AWriteTestCase(IReadOnlyCollection<string> csvRows, IReadOnlyCollection<User> users,
        Action<CsvHelperOptions> optionsBuilder,
        string testName) =>
        new(new CsvWriteTestCase(csvRows, users, optionsBuilder)) { TestName = testName };

    public record CsvWriteTestCase(
        IReadOnlyCollection<string> CsvRows,
        IReadOnlyCollection<User> Users,
        Action<CsvHelperOptions> Options);

    private static CsvHelper<User> ACsvHelper(Action<CsvHelperOptions> optionsBuilder) => new(optionsBuilder);

    private static string WriteRecords<T>(CsvHelper<T> helper, IEnumerable<T> records)
    {
        var bytes = helper.WriteRecords(records);
        var result = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
        return result;
    }

    private static string WriteRecordsToStream<T>(CsvHelper<T> helper, IEnumerable<T> records)
    {
        using var stream = helper.WriteRecordsToStream(records);
        var bytes = stream.ToArray();
        var result = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
        return result;
    }

    private static CultureInfo DutchCulture => CultureInfo.GetCultureInfo("nl-NL");
    private static CultureInfo SerbianCulture => CultureInfo.GetCultureInfo("sr-Latn-RS");

    private static MemoryStream AsCsvStream(string csv)
    {
        var bytes = Encoding.UTF8.GetBytes(csv);
        var stream = new MemoryStream(bytes);
        return stream;
    }

    private static User AUser =>
        new()
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 30,
            Username = "john.doe",
            LastLogon = new DateTimeOffset(new DateTime(2023, 12, 19, 9, 30, 0, DateTimeKind.Local)),
            SomeDateTime = new DateTime(2022, 4, 27, 9, 30, 0, DateTimeKind.Local)
        };

    private static Func<string, string> DuplicateHeaderNameReplacer => name => $"{name}-{name}";

    private static string SimulateSerbianStringLocalizer(string name) =>
        name switch
        {
            "FirstName" => "Ime",
            "LastName" => "Prezime",
            "Age" => "Starost",
            "Username" => "Korisničko ime",
            "Ingelogd op" => "Datum logovanja",
            "SomeDateTime" => "Neki datum",
            _ => name
        };
}
