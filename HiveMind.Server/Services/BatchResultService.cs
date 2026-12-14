using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace HiveMind.Server.Services;

public class BatchResultService(SqliteDBContext context) : BaseService<SchedulingResult>(context), IBatchResultService
{}