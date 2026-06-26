using IT_03_1_v1.Models;
using Microsoft.EntityFrameworkCore;

namespace IT_03_1_v1.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DocumentName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.DocumentCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.Property(e => e.RowVersion).IsRowVersion();
        });

        // Seed 10 sample documents with status "รออนุมัติ"
        modelBuilder.Entity<Document>().HasData(
            new Document { Id = 1,  DocumentName = "รายการที่ 1",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 2,  DocumentName = "รายการที่ 2",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 3,  DocumentName = "รายการที่ 3",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 4,  DocumentName = "รายการที่ 4",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 5,  DocumentName = "รายการที่ 5",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 6,  DocumentName = "รายการที่ 6",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 7,  DocumentName = "รายการที่ 7",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 8,  DocumentName = "รายการที่ 8",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 9,  DocumentName = "รายการที่ 9",  DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ },
            new Document { Id = 10, DocumentName = "รายการที่ 10", DocumentCode = "xxxxx", Status = DocumentStatus.รออนุมัติ }
        );
    }
}
