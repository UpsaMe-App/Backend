namespace UpsaMe.UpsaMe.Domain.Enums;

/// <summary>
/// Estado del ciclo de vida de un reporte.
/// </summary>
public enum ReportState
{
    Pending = 0,
    InReview = 1,
    Resolved = 2,
    Dismissed = 3
}