using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler;
using HiveMind.Server.Domain.Scheduler.DataProvider;
using HiveMind.Server.Domain.Scheduler.SlotStrategy;
using HiveMind.Server.Domain.Scheduler.Sources;
using HiveMind.Server.Entities;
using HiveMind.Server.Services;
using NSubstitute;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using HiveMind.Server;
using HiveMind.Server.Domain.Scheduler.Nodes;
using HiveMind.Server.Domain.Scheduler.DataRetrievers;
using HiveMind.Server.Domain.Scheduler.Executors;


namespace HiveMind.Tests.ExecutorTests;

public class BumpStrategyTests: IDisposable
{
    private readonly SqliteDBContext _context;
    private SqliteConnection _connection = null!;

    public BumpStrategyTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<SqliteDBContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new SqliteDBContext(options);

        _context.Database.EnsureCreated();

        SeedTestData();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    private void SeedTestData()
    {
        var filler = new Library()
        {
            Id = 1,
            Name = "Filler"
        };

        var bumps = new Library()
        {
            Id = 2,
            Name = "Bumps"
        };

        _context.Libraries.Add(filler);
        _context.Libraries.Add(bumps);

        var TransitionTemplates = new TransitionTemplate() {Id = 9999, Name = "Default"};

        _context.TransitionTemplates.Add(TransitionTemplates);

        var slots = new List<TransitionTemplateSlot>()
        {
            new TransitionTemplateSlot() {Id = 0, TransitionTemplateId = 9999, Index = 0, Slot = TransitionSlot.Bump},
            new TransitionTemplateSlot() {Id = 0, TransitionTemplateId = 9999, Index = 1, Slot = TransitionSlot.Filler},
            new TransitionTemplateSlot() {Id = 0, TransitionTemplateId = 9999, Index = 2, Slot = TransitionSlot.Bump},
            new TransitionTemplateSlot() {Id = 0, TransitionTemplateId = 9999, Index = 3, Slot = TransitionSlot.Filler},
            new TransitionTemplateSlot() {Id = 0, TransitionTemplateId = 9999, Index = 4, Slot = TransitionSlot.Bump}
        };
        
        _context.TransitionTemplateSlots.AddRange(slots);

        var mediaItems = new List<MediaItem>
        {
            new MediaItem() {Id= 1, LibraryId = 1, Title="Filler 1", Duration = 30 * 1000},
            new MediaItem() {Id= 2, LibraryId = 1, Title="Filler 2", Duration = 30 * 1000},
            new MediaItem() {Id= 3, LibraryId = 1, Title="Filler 3", Duration = 15 * 1000},
            new MediaItem() {Id= 4, LibraryId = 1, Title="Filler 4", Duration = 45 * 1000},

            new MediaItem() {Id= 5, LibraryId = 2, Title="Bump 1", Duration = 10 * 1000},
            new MediaItem() {Id= 6, LibraryId = 2, Title="Bump 2", Duration = 12 * 1000},
            new MediaItem() {Id= 7, LibraryId = 2, Title="Bump 3", Duration = 15 * 1000},
            new MediaItem() {Id= 8, LibraryId = 2, Title="Bump 4", Duration = 10 * 1000},
            new MediaItem() {Id= 9, LibraryId = 2, Title="Bump 5", Duration = 30 * 1000},
        };

        _context.MediaItems.AddRange(mediaItems);
        
        _context.SaveChanges();
    }

    public GenerationContext getContext() {
        var genContext = new GenerationContext();
        
        var QueryService = new QueryService(_context);
        var TransitionTemplateService = new TransitionTemplateService(_context);
        var LibraryService = new LibraryService(_context);
        var mediaItemService = new MediaItemService(_context);

        var mockedProgramService = Substitute.For<IProgramStrategyService>();
        var mockedSchedulingService = Substitute.For<ISchedulingService>();
        var mockedProgramRotationService = Substitute.For<IProgramRotationService>();

        var scheduleDataProvider = new ScheduleDataProvider(
            QueryService,
            mediaItemService,
            mockedProgramService,
            mockedSchedulingService,
            LibraryService,
            TransitionTemplateService,
            mockedProgramRotationService
        );

        genContext.ScheduleDataProvider = scheduleDataProvider;

        return genContext;
    }

    public NodeContext GetNodeContext(int duration, GenerationContext context)
    {
        var transitions = Utilities.RetrieveTransitionSlots(context, new Dictionary<TransitionType, int>(){ { TransitionType.Midroll, 9999 }, { TransitionType.Postroll, 9999} });

        return new NodeContext()
        {
            Duration = duration * 60  * 1000,
            UsedDuration = 0,
            Name = "Test",
            Sources = new Dictionary<TransitionSlot, IDataSource>()
            {
                { TransitionSlot.Bump, new CustomDataSource() {Queries = new List<string>(){ { "LibraryId, Equals, 2" }}}},
                { TransitionSlot.Filler, new CustomDataSource() {Queries = new List<string>(){ { "LibraryId, Equals, 1" }}}},
            },
            Transitions = transitions
        };
    }


    [Fact]
    public void BreakExecutor_ShouldFillTimeCorrectly()
    {
        var context = getContext();

        var nodeContext = GetNodeContext(30, context);
        
        var generationResult = new List<GenerationResultItem>() { new GenerationResultItem() { StartTime = 0, EndTime = 22 * 60 * 1000 } };
        nodeContext.UsedDuration = generationResult.Sum(x => x.Duration());
        var results = BreakExecutor.Execute(context, nodeContext, generationResult);

        Assert.NotNull(results);
        Assert.Contains(results, x => x.Type == TransitionSlot.Bump);
        Assert.Contains(results, x => x.Type == TransitionSlot.Filler);
        Assert.True(results.Sum(x => x.Duration()) == 30 * 60 * 1000);
    }
}
