using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Services
{
    public class AppointmentService
    {
        private readonly MedicalDbContext _db;

        public AppointmentService(MedicalDbContext db)
        {
            _db = db;
        }

        public async Task<bool> PatientExistsAsync(int patientId)
            => await _db.Patients.AnyAsync(p => p.Id == patientId);

        public async Task<bool> DoctorExistsAsync(int doctorId)
            => await _db.Doctors.AnyAsync(d => d.Id == doctorId);

        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            return await _db.Doctors.AsNoTracking()
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToListAsync();
        }

        public async Task<List<SpecialistAppointment>> GetAllAsync(int? patientId = null)
        {
            IQueryable<SpecialistAppointment> q = _db.SpecialistAppointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.Doctor);

            if (patientId.HasValue)
                q = q.Where(x => x.PatientId == patientId.Value);

            return await q
                .OrderByDescending(x => x.AppointmentAt)
                .ToListAsync();
        }

        public async Task<SpecialistAppointment?> GetByIdAsync(int id)
        {
            return await _db.SpecialistAppointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> CreateAsync(SpecialistAppointment a)
        {
            _db.SpecialistAppointments.Add(a);
            await _db.SaveChangesAsync();
            return a.Id;
        }

        public async Task<bool> UpdateAsync(int id, int patientId, int doctorId, SpecialistExamType examType, System.DateTime appointmentAt)
        {
            var existing = await _db.SpecialistAppointments.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return false;

            existing.PatientId = patientId;
            existing.DoctorId = doctorId;
            existing.ExamType = examType;
            existing.AppointmentAt = appointmentAt;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.SpecialistAppointments.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return false;

            _db.SpecialistAppointments.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
