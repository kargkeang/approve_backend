using IT_03_1_v1.Data;
using IT_03_1_v1.DTOs;
using IT_03_1_v1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_03_1_v1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController(AppDbContext db) : ControllerBase
{
    // GET /api/documents
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var documents = await db.Documents
            .OrderBy(d => d.Id)
            .Select(d => new
            {
                d.Id,
                d.DocumentName,
                d.DocumentCode,
                Status = d.Status.ToString(),
                d.Reason,
                d.UpdatedBy,
                d.UpdatedAt
            })
            .ToListAsync();

        return Ok(documents);
    }

    // POST /api/documents/approve
    [HttpPost("approve")]
    public async Task<IActionResult> Approve([FromBody] ApproveRequest request)
    {
        if (request.DocumentIds is null || request.DocumentIds.Count == 0)
            return BadRequest(new { message = "กรุณาระบุรายการที่ต้องการอนุมัติ" });

        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var documents = await db.Documents
                .Where(d => request.DocumentIds.Contains(d.Id))
                .ToListAsync();

            var skipped = new List<int>();
            var updated = new List<int>();

            foreach (var doc in documents)
            {
                // Concurrency control: only allow update when still "รออนุมัติ"
                if (doc.Status != DocumentStatus.รออนุมัติ)
                {
                    skipped.Add(doc.Id);
                    continue;
                }

                doc.Status = DocumentStatus.อนุมัติ;
                doc.Reason = request.Reason;
                doc.UpdatedBy = request.UpdatedBy;
                doc.UpdatedAt = DateTime.Now;
                updated.Add(doc.Id);
            }

            // Check for IDs that do not exist in DB
            var notFound = request.DocumentIds.Except(documents.Select(d => d.Id)).ToList();

            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "ดำเนินการอนุมัติเสร็จสิ้น",
                updated,
                skipped,
                notFound
            });
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return Conflict(new { message = "ข้อมูลถูกเปลี่ยนแปลงโดยผู้ใช้อื่น กรุณาลองใหม่อีกครั้ง" });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { message = "เกิดข้อผิดพลาด", detail = ex.Message });
        }
    }

    // POST /api/documents/reject
    [HttpPost("reject")]
    public async Task<IActionResult> Reject([FromBody] RejectRequest request)
    {
        if (request.DocumentIds is null || request.DocumentIds.Count == 0)
            return BadRequest(new { message = "กรุณาระบุรายการที่ต้องการไม่อนุมัติ" });

        if (string.IsNullOrWhiteSpace(request.Reason))
            return BadRequest(new { message = "กรุณาระบุเหตุผลในการไม่อนุมัติ" });

        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var documents = await db.Documents
                .Where(d => request.DocumentIds.Contains(d.Id))
                .ToListAsync();

            var skipped = new List<int>();
            var updated = new List<int>();

            foreach (var doc in documents)
            {
                // Concurrency control: only allow update when still "รออนุมัติ"
                if (doc.Status != DocumentStatus.รออนุมัติ)
                {
                    skipped.Add(doc.Id);
                    continue;
                }

                doc.Status = DocumentStatus.ไม่อนุมัติ;
                doc.Reason = request.Reason;
                doc.UpdatedBy = request.UpdatedBy;
                doc.UpdatedAt = DateTime.Now;
                updated.Add(doc.Id);
            }

            var notFound = request.DocumentIds.Except(documents.Select(d => d.Id)).ToList();

            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "ดำเนินการไม่อนุมัติเสร็จสิ้น",
                updated,
                skipped,
                notFound
            });
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return Conflict(new { message = "ข้อมูลถูกเปลี่ยนแปลงโดยผู้ใช้อื่น กรุณาลองใหม่อีกครั้ง" });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { message = "เกิดข้อผิดพลาด", detail = ex.Message });
        }
    }
}
