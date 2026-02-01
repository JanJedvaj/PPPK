using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Services
{
    public class PatientConditionService
    {
        private readonly MedicalDbContext _db;

        public PatientConditionService(MedicalDbContext db)
        {
            _db = db;
        }

        public async Task<List<PatientCondition>> GetAllAsync(int? patientId = null)
        {
            IQueryable<PatientCondition> q = _db.PatientConditions
                .AsNoTracking()
                .Include(pc => pc.Patient)
                .Include(pc => pc.Condition);

            if (patientId.HasValue)
                q = q.Where(x => x.PatientId == patientId.Value);

            return await q
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();
        }

        public async Task<PatientCondition?> GetByIdAsync(int id)
        {
            return await _db.PatientConditions
                .AsNoTracking()
                .Include(pc => pc.Patient)
                .Include(pc => pc.Condition)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> PatientExistsAsync(int patientId)
            => await _db.Patients.AnyAsync(p => p.Id == patientId);

        public async Task<bool> ConditionExistsAsync(int conditionId)
            => await _db.Conditions.AnyAsync(c => c.Id == conditionId);

        public async Task<int> CreateAsync(PatientCondition pc)
        {
            _db.PatientConditions.Add(pc);
            await _db.SaveChangesAsync();
            return pc.Id;
        }

        public async Task<bool> UpdateAsync(int id, int patientId, int conditionId, DateOnly startDate, DateOnly? endDate)
        {
            var existing = await _db.PatientConditions.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return false;

            existing.PatientId = patientId;
            existing.ConditionId = conditionId;
            existing.StartDate = startDate;
            existing.EndDate = endDate;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.PatientConditions.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return false;

            _db.PatientConditions.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
