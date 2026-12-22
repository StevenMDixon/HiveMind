using HiveMind.Server.Domain.Scheduler.Nodes;

public class RepeatExecutor
{
    public static IEnumerable<INode> Execute(IEnumerable<INode> items, int repeatCount)
    {
        var result = new List<INode>();
        for (int i = 0; i < repeatCount; i++)
        {
            result.AddRange(items);
        }
        return result;
    }
}