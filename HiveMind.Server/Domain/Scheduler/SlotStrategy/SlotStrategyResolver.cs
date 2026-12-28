using HiveMind.Server.Domain.Enums;

namespace HiveMind.Server.Domain.Scheduler.SlotStrategy;

public static class SlotStrategyResolver
{
    public static ISlotStrategy Resolve(TransitionSlot slot)
    {
        return slot switch
        {
            TransitionSlot.Promo => new PromoStrategy(),
            TransitionSlot.Filler => new FillerStrategy(),
            TransitionSlot.OutBump => new OutBumpStrategy(),
            TransitionSlot.CutFiller => new CutFillerStrategy(),
            TransitionSlot.Ident => new DefaultStrategy(TransitionSlot.Ident),
            TransitionSlot.InBump => new DefaultStrategy(TransitionSlot.InBump),
            TransitionSlot.Commercial => new DefaultStrategy(TransitionSlot.Commercial),
            TransitionSlot.Bump => new DefaultStrategy(TransitionSlot.Bump),
            _ => new DefaultStrategy(TransitionSlot.Media)
        };
    }
}
