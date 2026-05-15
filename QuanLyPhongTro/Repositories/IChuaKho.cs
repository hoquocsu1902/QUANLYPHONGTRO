using System.Linq.Expressions;

namespace QuanLyPhongTro.Repositories
{
    /// <summary>
    /// Generic Repository Interface — Chương 1 (1.4.4 Interface), Chương 4 (4.5.3 async)
    /// Tách biệt tầng Data Access khỏi ViewModel
    /// </summary>
    public interface IChuaKho<T> where T : class
    {
        // --- Async (ưu tiên dùng) ---
        Task<List<T>>  LayTatCa();
        Task<T?>       LayTheoId(int id);
        Task<List<T>>  TimKiem(Expression<Func<T, bool>> dieuKien);
        Task           Them(T entity);
        Task           Sua(T entity);
        Task           Xoa(int id);
        Task<bool>     TonTai(Expression<Func<T, bool>> dieuKien);
        Task<int>      DemSoLuong(Expression<Func<T, bool>>? dieuKien = null);

        // --- Sync (dùng khi cần) ---
        T?             GetById(int id);
        IEnumerable<T> GetAll();
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        void           Add(T entity);
        void           Update(T entity);
        void           Delete(T entity);
        void           Delete(int id);
        void           Save();
    }
}
