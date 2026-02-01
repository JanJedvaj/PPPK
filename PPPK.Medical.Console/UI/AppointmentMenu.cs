using System;
using System.Linq;
using System.Threading.Tasks;
using SysConsole = System.Console;
using PPPK.Medical.Console.Models;
using PPPK.Medical.Console.Services;

namespace PPPK.Medical.Console.UI
{
    public class AppointmentMenu
    {
        private readonly AppointmentService _svc;

        public AppointmentMenu(AppointmentService svc)
        {
            _svc = svc;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine("--- SPEC. PREGLEDI (APPOINTMENTS) ---");
                SysConsole.WriteLine("1) Dodaj pregled");
                SysConsole.WriteLine("2) Lista pregleda (opcionalno po PatientId)");
                SysConsole.WriteLine("3) Detalji pregleda");
                SysConsole.WriteLine("4) Azuriraj pregled");
                SysConsole.WriteLine("5) Obrisi pregled");
                SysConsole.WriteLine("0) Nazad");
                SysConsole.Write("Odabir: ");

                switch (SysConsole.ReadLine())
                {
                    case "1": await AddAsync(); break;
                    case "2": await ListAsync(); break;
                    case "3": await DetailsAsync(); break;
                    case "4": await UpdateAsync(); break;
                    case "5": await DeleteAsync(); break;
                    case "0": return;
                    default: SysConsole.WriteLine("Nepoznata opcija."); break;
                }
            }
        }

        private async Task AddAsync()
        {
            if (!TryReadInt("PatientId: ", out var patientId)) return;
            if (!await _svc.PatientExistsAsync(patientId))
            {
                SysConsole.WriteLine("PatientId ne postoji.");
                return;
            }

            var doctorId = await PickDoctorAsync();
            if (doctorId == null) return;

            var examType = PickExamType();
            if (examType == null) return;

            if (!TryReadDateTime("Termin (dd.MM.yyyy HH:mm): ", out var at)) return;

            var id = await _svc.CreateAsync(new SpecialistAppointment
            {
                PatientId = patientId,
                DoctorId = doctorId.Value,
                ExamType = examType.Value,
                AppointmentAt = at
            });

            SysConsole.WriteLine($"Pregled dodan. ID={id}");
        }

        private async Task ListAsync()
        {
            SysConsole.Write("PatientId filter (ENTER za sve): ");
            var s = (SysConsole.ReadLine() ?? "").Trim();
            int? patientId = null;
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (!int.TryParse(s, out var pid))
                {
                    SysConsole.WriteLine("Neispravan PatientId.");
                    return;
                }
                patientId = pid;
            }

            var list = await _svc.GetAllAsync(patientId);
            if (!list.Any())
            {
                SysConsole.WriteLine("Nema pregleda.");
                return;
            }

            foreach (var a in list)
            {
                var pat = a.Patient != null ? $"{a.Patient.FirstName} {a.Patient.LastName}" : $"PatientId={a.PatientId}";
                var doc = a.Doctor != null ? a.Doctor.LastName : $"DoctorId={a.DoctorId}";
                SysConsole.WriteLine($"{a.Id}: {a.AppointmentAt:dd.MM.yyyy HH:mm} | {a.ExamType} | {pat} | Dr {doc}");
            }
        }

        private async Task DetailsAsync()
        {
            if (!TryReadInt("Appointment ID: ", out var id)) return;

            var a = await _svc.GetByIdAsync(id);
            if (a == null)
            {
                SysConsole.WriteLine("Pregled ne postoji.");
                return;
            }

            var pat = a.Patient != null ? $"{a.Patient.FirstName} {a.Patient.LastName}" : $"PatientId={a.PatientId}";
            var doc = a.Doctor != null ? $"{a.Doctor.FirstName} {a.Doctor.LastName} ({a.Doctor.Specialization})" : $"DoctorId={a.DoctorId}";

            SysConsole.WriteLine($"ID: {a.Id}");
            SysConsole.WriteLine($"Termin: {a.AppointmentAt:dd.MM.yyyy HH:mm}");
            SysConsole.WriteLine($"Tip: {a.ExamType}");
            SysConsole.WriteLine($"Pacijent: {pat}");
            SysConsole.WriteLine($"Doktor: {doc}");
        }

        private async Task UpdateAsync()
        {
            if (!TryReadInt("Appointment ID: ", out var id)) return;

            if (!TryReadInt("Novi PatientId: ", out var patientId)) return;
            if (!await _svc.PatientExistsAsync(patientId))
            {
                SysConsole.WriteLine("PatientId ne postoji.");
                return;
            }

            var doctorId = await PickDoctorAsync();
            if (doctorId == null) return;

            var examType = PickExamType();
            if (examType == null) return;

            if (!TryReadDateTime("Novi termin (dd.MM.yyyy HH:mm): ", out var at)) return;

            var ok = await _svc.UpdateAsync(id, patientId, doctorId.Value, examType.Value, at);
            SysConsole.WriteLine(ok ? "Azurirano." : "Pregled ne postoji.");
        }

        private async Task DeleteAsync()
        {
            if (!TryReadInt("Appointment ID: ", out var id)) return;

            SysConsole.Write("Potvrda brisanja (DA/NE): ");
            var confirm = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (confirm != "DA")
            {
                SysConsole.WriteLine("Brisanje prekinuto.");
                return;
            }

            var ok = await _svc.DeleteAsync(id);
            SysConsole.WriteLine(ok ? "Obrisano." : "Pregled ne postoji.");
        }

        private async Task<int?> PickDoctorAsync()
        {
            var docs = await _svc.GetDoctorsAsync();
            if (docs.Count == 0)
            {
                SysConsole.WriteLine("Nema doktora u bazi (seed nije odradio?).");
                return null;
            }

            SysConsole.WriteLine("\nDostupni doktori:");
            foreach (var d in docs)
                SysConsole.WriteLine($"{d.Id}: {d.FirstName} {d.LastName} | {d.Specialization}");

            if (!TryReadInt("DoctorId: ", out var doctorId))
                return null;

            var exists = docs.Any(d => d.Id == doctorId);
            if (!exists)
            {
                SysConsole.WriteLine("Neispravan DoctorId.");
                return null;
            }

            return doctorId;
        }

        private static SpecialistExamType? PickExamType()
        {
            SysConsole.WriteLine("\nTip pregleda:");
            foreach (var v in Enum.GetValues(typeof(SpecialistExamType)))
                SysConsole.WriteLine($"{(int)v}: {v}");

            SysConsole.Write("Odaberi broj: ");
            var s = (SysConsole.ReadLine() ?? "").Trim();
            if (!int.TryParse(s, out var n))
            {
                SysConsole.WriteLine("Neispravan unos.");
                return null;
            }

            if (!Enum.IsDefined(typeof(SpecialistExamType), n))
            {
                SysConsole.WriteLine("Nepostojeci tip.");
                return null;
            }

            return (SpecialistExamType)n;
        }

        private static bool TryReadInt(string prompt, out int result)
        {
            SysConsole.Write(prompt);
            return int.TryParse(SysConsole.ReadLine(), out result);
        }

        private static bool TryReadDateTime(string prompt, out DateTime dt)
        {
            SysConsole.Write(prompt);
            var s = (SysConsole.ReadLine() ?? "").Trim();
            return DateTime.TryParseExact(
                s,
                "dd.MM.yyyy HH:mm",
                null,
                System.Globalization.DateTimeStyles.None,
                out dt);
        }
    }
}
