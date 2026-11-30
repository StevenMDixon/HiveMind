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


namespace HiveMind.Server.Tests.SlotStrategyTests;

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
        var library = new Library()
        {
            Id = -1,
            Name = "Test Library"
        };

        _context.Libraries.Add(library);

        var mediaItems = new List<MediaItem>
        {
            new MediaItem() {Id= 0, LibraryId = -1, Title="Test", Duration = 5 * 60 * 1000},
            new MediaItem() {Id= -1, LibraryId = -1, Title="Test", Duration = 6 * 60 * 1000},
            new MediaItem() {Id= -2, LibraryId = -1, Title="Test", Duration = 1 * 60 * 1000},
            new MediaItem() {Id= -3, LibraryId = -1, Title="Test", Duration = 4 * 60 * 1000}
        };

        _context.MediaItems.AddRange(mediaItems);
        
        _context.SaveChanges();
    }

    public GenerationContext getContext() {
        var genContext = new GenerationContext();
        
        var mockedQueryService = Substitute.For<IQueryService>();


        var mediaItemService = new MediaItemService(_context);

        var mockedMediaItemService = Substitute.For<IMediaItemService>();
        var mockedProgramService = Substitute.For<IProgramStrategyService>();
        var mockedSchedulingService = Substitute.For<ISchedulingService>();
        var mockedLibraryService = Substitute.For<ILibraryService>();
        var mockedTransitionTemplateService = Substitute.For<ITransitionTemplateService>();
        var mockedProgramRotationService = Substitute.For<IProgramRotationService>();

        var scheduleDataProvider = new ScheduleDataProvider(
            mockedQueryService,
            mediaItemService,
            mockedProgramService,
            mockedSchedulingService,
            mockedLibraryService,
            mockedTransitionTemplateService,
            mockedProgramRotationService
        );

        genContext.ScheduleDataProvider = scheduleDataProvider;

        return genContext;
    }

    [Fact]
    public void BumpStrategy_ShouldFillSlotsCorrectly()
    {
        var context = getContext();

        var strat = new BumpStrategy();

        var source = new CustomDataSource() {Queries = ["Title, Equals, Test"]};

        var results = strat.Generate(context, source, new List<string>(), 5 * 60 * 1000);

        Assert.NotNull(results);
        Assert.All(results, item => Assert.IsType<GenerationResultItem>(item));
        Assert.All(results, item => Assert.True(item.Duration() <= 5 * 60 * 1000));
        Assert.All(results, item => Assert.True(item.Type == TransitionSlot.Bump));
    }
}

