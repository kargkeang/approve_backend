namespace IT_03_1_v1.DTOs;

public record ApproveRequest(
    List<int> DocumentIds,
    string? Reason,
    string? UpdatedBy
);

public record RejectRequest(
    List<int> DocumentIds,
    string Reason,
    string? UpdatedBy
);
