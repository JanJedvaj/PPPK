using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Services
{
    public class ConditionService
    {
        private readonly MedicalDbContext _db;

        public ConditionService(MedicalDbContext db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(Condition condition)
        {
            _db.Conditions.Add(condition);
            await _db.SaveChangesAsync();
            return condition.Id;
        }

        public async Task<List<Condition>> GetAllAsync(string? search)
        {
            IQueryable<Condition> q = _db.Conditions.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(c => c.Name.Contains(s));
            }

            return await q.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Condition?> GetByIdAsync(int id)
        {
            return await _db.Conditions.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> UpdateAsync(int id, string name, string? description)
        {
            var c = await _db.Conditions.FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return false;

            c.Name = name;
            c.Description = description;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var c = await _db.Conditions.FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return false;

            _db.Conditions.Remove(c);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
