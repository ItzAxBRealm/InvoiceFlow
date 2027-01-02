namespace InvoiceFlow.Domain.Enums;

public enum InvoiceStatus
{
    Uploaded = 0,
    NeedsReview = 1,
    PendingApproval = 2,
    Approved = 3,
    Rejected = 4,
    Synced = 5
}
