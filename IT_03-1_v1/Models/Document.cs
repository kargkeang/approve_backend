namespace IT_03_1_v1.Models;

public enum DocumentStatus
{
    รออนุมัติ = 0,
    อนุมัติ = 1,
    ไม่อนุมัติ = 2
}

public class Document
{
    public int Id { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string DocumentCode { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.รออนุมัติ;
    public string? Reason { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Concurrency token: DB generates a new value on every UPDATE
    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[] RowVersion { get; set; } = [];
}
