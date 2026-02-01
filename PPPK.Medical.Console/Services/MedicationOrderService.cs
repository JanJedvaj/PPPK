using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Services
{
    public class MedicationOrderService
    {
        private readonly MedicalDbContext _db;

        public MedicationOrderService(MedicalDbContext db)
        {
            _db = db;
        }

        public async Task<List<MedicationOrder>> GetAllAsync(int? patientId = null)
        {
            IQueryable<MedicationOrder> q = _db.MedicationOrders
                .AsNoTracking()
                .Include(mo => mo.Patient)
                .Include(mo => mo.Medication);

            if (patientId.HasValue)
                q = q.Where(x => x.PatientId == patientId.Value);

            return await q
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();
        }

        public async Task<MedicationOrder?> GetByIdAsync(int id)
        {
            return await _db.MedicationOrders
                .AsNoTracking()
                .Include(mo => mo.Patient)
                .Include(mo => mo.Medication)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> PatientExistsAsync(int patientId)
            => await _db.Patients.AnyAsync(p => p.Id == patientId);

        public async Task<bool> MedicationExistsAsync(int medicationId)
            => await _db.Medications.AnyAsync(m => m.Id == medicationId);

        public async Task<int> CreateAsync(MedicationOrder mo)
        {
            _db.MedicationOrders.Add(mo);
            await _db.SaveChangesAsync();
            return mo.Id;
        }

        public async Task<bool> UpdateAsync(int id, int patientId, int medicationId, string dose, string frequency, DateOnly startDate, DateOnly? endDate)
        {
            var existing = await _db.MedicationOrders.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return false;

            existing.PatientId = patientId;
            existing.MedicationId = medicationId;
            existing.Dose = dose;
            existing.Frequency = frequency;
            existing.StartDate = startDate;
            existing.EndDate = endDate;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.MedicationOrders.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return false;

            _db.MedicationOrders.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
