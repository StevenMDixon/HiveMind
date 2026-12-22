using System.ComponentModel.Design;
using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler;
using HiveMind.Server.Domain.Scheduler.DataRetrievers;
using HiveMind.Server.Domain.Scheduler.Nodes;
using HiveMind.Server.Domain.Scheduler.splitter;
using HiveMind.Server.Entities;

namespace HiveMind.Server.Tests.ExecutorTests;

public class RepeatExecutorTests
{
    [Fact]
    public void EveryReturnsExpectedNumberOfSplits()
    {

        var testNode = new BlockSegmentNode() {
            Duration = 120,
            Retriever = new ShowRetreiver() {ShowName = "Test Show"}
            };

        var results = RepeatExecutor.Execute(new List<INode> { testNode }, 10);

        Assert.Equal(10, results.Count());
        Assert.Equal(1200, results.Sum(x => ((BlockSegmentNode)x).Duration));
    }

    
}