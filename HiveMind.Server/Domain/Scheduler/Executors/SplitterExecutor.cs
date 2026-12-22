using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler.splitter;


namespace HiveMind.Server.Domain.Scheduler.Executors;

public static class SplitterExecutor
{
    public static IEnumerable<GenerationResultItem> Execute(IEnumerable<GenerationResultItem> data, SplitterStrategy splitStrategy, int? splitInterval = 1)
    {
        var results = new List<GenerationResultItem>();

        if (data.Count() > 1)
            return data;
        
        results.AddRange(data.SelectMany(x => Split(x, splitStrategy, splitInterval)));
        
        return results;
    }

    private static List<GenerationResultItem> Split(GenerationResultItem data, SplitterStrategy splitStrategy, int? splitInterval)
    {
        var results = new List<GenerationResultItem>();

        var splitter = SplitStrategyResolver.Resolve(splitStrategy);

        results.AddRange(splitter.Generate(data, splitInterval ?? 1));

        if (results.Count == 0) results.Add(data);

        return results;
    }
}