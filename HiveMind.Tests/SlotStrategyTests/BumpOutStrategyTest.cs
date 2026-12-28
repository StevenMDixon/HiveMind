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

public class BumpOutStrategyTests: IDisposable
{
    private readonly SqliteDBContext _context;
    private SqliteConnection _connection = null!;

    public BumpOutStrategyTests()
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
            Id = 1,
            Name = "Test Library"
        };

        _context.Libraries.Add(library);
        _context.SaveChanges();

        var mediaItems = new List<MediaItem>
        {
            new MediaItem() {Id= 1, LibraryId = 1, Title="Test In", Duration = 10 * 1000, Tags = new List<Tags>() {new Tags() {Id = 99, Name = "In"}}},
            new MediaItem() {Id= 2, LibraryId = 1, Title="Test Out", Duration = 5 * 1000, Tags = new List<Tags>() {new Tags() {Id = 98, Name = "Out"}}},
            new MediaItem() {Id= 3, LibraryId = 1, Title="Test Generic", Duration = 4 * 1000, Tags = new List<Tags>() {new Tags() {Id = 97, Name = "Generic"}}},
            new MediaItem() {Id= 4, LibraryId = 1, Title="Test", Duration = 4 * 60 * 1000, Tags = new List<Tags>() {new Tags() {Id = 96, Name = "Test"}}}
        };

        _context.MediaItems.AddRange(mediaItems);

        _context.SaveChanges();
    }

    public GenerationContext getContext(Dictionary<string, string> settings) {
        var genContext = new GenerationContext();
        
        var QueryService = new QueryService(_context);
        var mediaItemService = new MediaItemService(_context);
        var mockedProgramService = Substitute.For<IProgramStrategyService>();
        var mockedSchedulingService = Substitute.For<ISchedulingService>();
        var mockedLibraryService = Substitute.For<ILibraryService>();
        var mockedTransitionTemplateService = Substitute.For<ITransitionTemplateService>();
        var mockedProgramRotationService = Substitute.For<IProgramRotationService>();

        var scheduleDataProvider = new ScheduleDataProvider(
            QueryService,
            mediaItemService,
            mockedProgramService,
            mockedSchedulingService,
            mockedLibraryService,
            mockedTransitionTemplateService,
            mockedProgramRotationService
        );

        genContext.ScheduleDataProvider = scheduleDataProvider;
        genContext.Settings = settings;
        return genContext;
    }

    [Fact]
    public void BumpOutStrategy_ShouldFillSlotsCorrectly()
    {
        var settings = new Dictionary<string, string>()
        {
            { "Bump Out Tag", "Out" },
            { "Bump In Tag", "In" },
            { "Bump Generic Tag", "Generic"}
        };

        var context = getContext(settings);

        var strat = new OutBumpStrategy();

        var source = new CustomDataSource() {Queries = ["Title, Contains, Test"]};

        var results = strat.Generate(context, source, new List<string>(), 5 * 60 * 1000);

        Assert.NotNull(results);
        Assert.True(results.Count == 2); // pulls both in an out
        Assert.All(results, item => Assert.IsType<GenerationResultItem>(item));

    }
}

