using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;

namespace QuanLyPhongTro.Repositories
{
    /// <summary>
    /// Triển khai Generic Repository — Chương 4 (4.2.1, 4.3.1, 4.3.4, 4.5.3)
    /// Tất cả thao tác DB đều qua lớp này, ViewModel không gọi DbContext trực tiếp
    /// </summary>
    public class ChuaKhoChung<T> : IChuaKho<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T>     _dbSet;

        public ChuaKhoChung(AppDbContext context)
        {
            _context = context;
            _dbSet   = context.Set<T>();
        }

        // ===================== ASYNC =====================

        public async Task<List<T>> LayTatCa()
            => await _dbSet.AsNoTracking().ToListAsync();

        public async Task<T?> LayTheoId(int id)
            => await _dbSet.FindAsync(id);

        public async Task<List<T>> TimKiem(Expression<Func<T, bool>> dieuKien)
            => await _dbSet.Where(dieuKien).AsNoTracking().ToListAsync();

        public async Task Them(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Sua(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Xoa(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> TonTai(Expression<Func<T, bool>> dieuKien)
            => await _dbSet.AnyAsync(dieuKien);

        public async Task<int> DemSoLuong(Expression<Func<T, bool>>? dieuKien = null)
            => dieuKien == null
                ? await _dbSet.CountAsync()
                : await _dbSet.CountAsync(dieuKien);

        // ===================== SYNC =====================

        public T?             GetById(int id)    => _dbSet.Find(id);
        public IEnumerable<T> GetAll()           => _dbSet.AsNoTracking().ToList();
        public IEnumerable<T> Find(Expression<Func<T, bool>> p) => _dbSet.Where(p).AsNoTracking().ToList();

        public void Add(T entity)    { _dbSet.Add(entity); }
        public void Update(T entity) { _dbSet.Update(entity); }
        public void Delete(T entity) { _dbSet.Remove(entity); }
        public void Delete(int id)   { var e = GetById(id); if (e != null) Delete(e); }
        public void Save()           => _context.SaveChanges();
    }
}
