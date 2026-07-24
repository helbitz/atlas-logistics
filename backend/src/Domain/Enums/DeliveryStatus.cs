namespace Atlas.Domain.Enums;

public enum DeliveryStatus
{
    Pending = 0,
    Scheduled = 1,
    InTransit = 2,
    ArrivedAtStop = 3,
    Delivered = 4,
    Failed = 5,
    Cancelled = 6,
    Returned = 7
}
