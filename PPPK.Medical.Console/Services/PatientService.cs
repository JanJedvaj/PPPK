using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Services
{
    public class PatientService
    {
        private readonly MedicalDbContext _db;

        public PatientService(MedicalDbContext db)
        {
            _db = db;
        }

        public async Task<bool> OibExistsAsync(string oib, int? ignoreId = null)
        {
            return await _db.Patients.AnyAsync(p =>
                p.Oib == oib && (!ignoreId.HasValue || p.Id != ignoreId.Value));
        }

        public async Task<int> CreateAsync(Patient patient)
        {
            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();
            return patient.Id;
        }

        public async Task<List<Patient>> GetAllAsync(string? search)
        {
            IQueryable<Patient> q = _db.Patients.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(p =>
                    p.FirstName.Contains(s) ||
                    p.LastName.Contains(s) ||
                    p.Oib.Contains(s));
            }

            return await q
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }

        // Eager loading (ishod 4) – dohvat povezanih podataka
        public async Task<Patient?> GetDetailsAsync(int id)
        {
            return await _db.Patients
                .AsNoTracking()
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .Include(p => p.Medications)
                    .ThenInclude(mo => mo.Medication)
                .Include(p => p.Conditions)
                    .ThenInclude(pc => pc.Condition)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> UpdateAddressesAsync(int id, string residenceAddress, string permanentAddress)
        {
            var p = await _db.Patients.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return false;

            p.ResidenceAddress = residenceAddress;
            p.PermanentAddress = permanentAddress;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var p = await _db.Patients.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return false;

            _db.Patients.Remove(p);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
