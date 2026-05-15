using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;

namespace QuanLyPhongTro.Tests
{
    /// <summary>
    /// Helper tạo InMemory DbContext dùng chung cho tất cả test — TV4
    /// Chương 4 (4.1.4): Test với EF Core InMemory Provider
    /// </summary>
    public static class TaoDbContextTest
    {
        public static AppDbContext TaoContext(string tenDb = "")
        {
            // Mỗi test có DB riêng biệt tránh xung đột
            var dbName = string.IsNullOrEmpty(tenDb)
                ? Guid.NewGuid().ToString()
                : tenDb;

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var ctx = new AppDbContext(options);
            ctx.Database.EnsureCreated();
            return ctx;
        }

        /// <summary>Seed dữ liệu phòng mẫu vào InMemory DB</summary>
        public static AppDbContext TaoContextCoSeedData()
        {
            var ctx = TaoContext();
            DbInitializer.KhoiTaoCSDL(ctx);
            return ctx;
        }
    }
}
