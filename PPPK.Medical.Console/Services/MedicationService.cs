using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Services
{
    public class MedicationService
    {
        private readonly MedicalDbContext _db;

        public MedicationService(MedicalDbContext db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(Medication medication)
        {
            _db.Medications.Add(medication);
            await _db.SaveChangesAsync();
            return medication.Id;
        }

        public async Task<List<Medication>> GetAllAsync(string? search)
        {
            IQueryable<Medication> q = _db.Medications.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(m => m.Name.Contains(s));
            }

            return await q.OrderBy(m => m.Name).ToListAsync();
        }

        public async Task<Medication?> GetByIdAsync(int id)
        {
            return await _db.Medications.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> UpdateAsync(int id, string name, string? notes)
        {
            var m = await _db.Medications.FirstOrDefaultAsync(x => x.Id == id);
            if (m == null) return false;

            m.Name = name;
            m.Notes = notes;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var m = await _db.Medications.FirstOrDefaultAsync(x => x.Id == id);
            if (m == null) return false;

            _db.Medications.Remove(m);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
