using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System.Text;

BenchmarkRunner.Run<ShipmentListBenchmarks>();

[MemoryDiagnoser]
public class ShipmentListBenchmarks
{
    private const string Line = "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    [Params(10, 100, 1000)]
    public int LineCount { get; set; }

    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string text = "";
        for (int i = 0; i < LineCount; i++)
        {
            text += Line + Environment.NewLine;
        }
        return text;
    }

    [Benchmark]
    public string Builder()
    {
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < LineCount; i++)
        {
            builder.AppendLine(Line);
        }
        return builder.ToString();
    }

    [Benchmark]
    public string BuilderWithCapacity()
    {
        StringBuilder builder = new StringBuilder((Line.Length + Environment.NewLine.Length) * LineCount);
        for (int i = 0; i < LineCount; i++)
        {
            builder.AppendLine(Line);
        }
        return builder.ToString();
    }
}