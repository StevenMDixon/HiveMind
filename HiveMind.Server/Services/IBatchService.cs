using HiveMind.Server.Entities;

namespace HiveMind.Server.Services;

public interface IBatchService: IBaseService<ScheduleBatch>
{
    public IEnumerable<ScheduleBatch> GetUnprocessedBatches();
    public IEnumerable<ScheduleBatch> GetBatchesBeforeDate(DateOnly date);
    public void CompleteBatch(ScheduleBatch batch);
    public void CancelBatch(ScheduleBatch batch);
    public void CreateBatchItem(ScheduleBatch batch, ScheduleBatchItem item);
    public void UpdateBatchItem(ScheduleBatchItem item);
    public void DeleteBatchItems(List<ScheduleBatchItem> items);
}