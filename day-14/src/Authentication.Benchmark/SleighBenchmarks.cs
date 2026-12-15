using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using static System.IO.File;

namespace Authentication.Benchmark;

[MarkdownExporterAttribute.Default]
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[HideColumns(Column.Error, Column.StdDev, Column.RatioSD, Column.Gen0, Column.Gen1, Column.Gen2, Column.Categories, Column.AllocRatio)]
public class SleighBenchmarks
{
    private readonly HashSet<string> _codes =
    [
        "ELF-AB12-CD34-EF56Z",
        "ELF-ZZ99-AA00-BB11X",
        "ELF-AB09-AA10-BB87Z",
        "ELF-AB1-CD34-EF56X",
        "ELF-ab12-CD34-EF56X",
        "ELF-AB12-CD34-EF56Y",
        "ELF-AB12-CD34"
    ];

    [Benchmark(Baseline = true), BenchmarkCategory("7 codes")]
    public void ElfVersion() => _codes.ToList().ForEach(code => Sleigh.IsValidCode(code));

    [Benchmark, BenchmarkCategory("7 codes")]
    public void RegexVersion() => _codes.ToList().ForEach(code => SleighV2.IsValidCode(code));

    [Benchmark, BenchmarkCategory("7 codes")]
    public void SpanVersion() => _codes.ToList().ForEach(code => SleighV3.IsValidCode(code));
    
    [Benchmark(Baseline = true), BenchmarkCategory("1 million codes")]
    public void ElfVersion_With_1_Million_Codes() => One_Million_Codes().ForEach(x => Sleigh.IsValidCode(x));

    [Benchmark, BenchmarkCategory("1 million codes")]
    public void Regex_With_1_Million_Codes() => One_Million_Codes().ForEach(x => SleighV2.IsValidCode(x));
    
    [Benchmark, BenchmarkCategory("1 million codes")]
    public void SpanVersion_With_1_Million_Codes() => One_Million_Codes().ForEach(x => SleighV3.IsValidCode(x));

    private static List<string> One_Million_Codes() => [.. ReadLines("codes")];
}