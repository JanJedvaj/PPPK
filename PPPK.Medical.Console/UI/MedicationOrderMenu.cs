using System;
using System.Linq;
using System.Threading.Tasks;
using SysConsole = System.Console;
using PPPK.Medical.Console.Models;
using PPPK.Medical.Console.Services;

namespace PPPK.Medical.Console.UI
{
    public class MedicationOrderMenu
    {
        private readonly MedicationOrderService _svc;

        public MedicationOrderMenu(MedicationOrderService svc)
        {
            _svc = svc;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine("--- TERAPIJE (MEDICATION ORDERS) ---");
                SysConsole.WriteLine("1) Dodaj terapiju");
                SysConsole.WriteLine("2) Lista terapija (opcionalno po PatientId)");
                SysConsole.WriteLine("3) Detalji terapije");
                SysConsole.WriteLine("4) Azuriraj terapiju");
                SysConsole.WriteLine("5) Obrisi terapiju");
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

            if (!TryReadInt("MedicationId: ", out var medicationId)) return;
            if (!await _svc.MedicationExistsAsync(medicationId))
            {
                SysConsole.WriteLine("MedicationId ne postoji.");
                return;
            }

            SysConsole.Write("Dose (npr. 500 mg / 1 tableta): ");
            var dose = ReadRequired();

            SysConsole.Write("Frequency (npr. 3x dnevno): ");
            var freq = ReadRequired();

            if (!TryReadDate("StartDate (dd.MM.yyyy): ", out var start)) return;

            SysConsole.Write("EndDate (dd.MM.yyyy) ili ENTER: ");
            var endInput = (SysConsole.ReadLine() ?? "").Trim();
            DateOnly? end = null;
            if (!string.IsNullOrWhiteSpace(endInput))
            {
                if (!DateOnly.TryParseExact(endInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var parsed))
                {
                    SysConsole.WriteLine("Neispravan EndDate!");
                    return;
                }
                end = parsed;
                if (end.Value < start)
                {
                    SysConsole.WriteLine("EndDate ne moze biti prije StartDate!");
                    return;
                }
            }

            var id = await _svc.CreateAsync(new MedicationOrder
            {
                PatientId = patientId,
                MedicationId = medicationId,
                Dose = dose,
                Frequency = freq,
                StartDate = start,
                EndDate = end
            });

            SysConsole.WriteLine($"Terapija dodana. ID={id}");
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
                SysConsole.WriteLine("Nema terapija.");
                return;
            }

            foreach (var mo in list)
            {
                var pat = mo.Patient != null ? $"{mo.Patient.FirstName} {mo.Patient.LastName}" : $"PatientId={mo.PatientId}";
                var med = mo.Medication != null ? mo.Medication.Name : $"MedicationId={mo.MedicationId}";
                SysConsole.WriteLine($"{mo.Id}: {pat} | {med} | {mo.Dose} | {mo.Frequency}");
            }
        }

        private async Task DetailsAsync()
        {
            if (!TryReadInt("MedicationOrder ID: ", out var id)) return;

            var mo = await _svc.GetByIdAsync(id);
            if (mo == null)
            {
                SysConsole.WriteLine("Terapija ne postoji.");
                return;
            }

            var pat = mo.Patient != null ? $"{mo.Patient.FirstName} {mo.Patient.LastName}" : $"PatientId={mo.PatientId}";
            var med = mo.Medication != null ? mo.Medication.Name : $"MedicationId={mo.MedicationId}";
            var end = mo.EndDate.HasValue ? mo.EndDate.Value.ToString("dd.MM.yyyy") : "trenutno";

            SysConsole.WriteLine($"{mo.Id}: {pat}");
            SysConsole.WriteLine($"Lijek: {med}");
            SysConsole.WriteLine($"Doza/Ucestalost: {mo.Dose} | {mo.Frequency}");
            SysConsole.WriteLine($"Period: {mo.StartDate:dd.MM.yyyy} - {end}");
        }

        private async Task UpdateAsync()
        {
            if (!TryReadInt("MedicationOrder ID: ", out var id)) return;

            if (!TryReadInt("Novi PatientId: ", out var patientId)) return;
            if (!await _svc.PatientExistsAsync(patientId))
            {
                SysConsole.WriteLine("PatientId ne postoji.");
                return;
            }

            if (!TryReadInt("Novi MedicationId: ", out var medicationId)) return;
            if (!await _svc.MedicationExistsAsync(medicationId))
            {
                SysConsole.WriteLine("MedicationId ne postoji.");
                return;
            }

            SysConsole.Write("Nova doza: ");
            var dose = ReadRequired();

            SysConsole.Write("Nova ucestalost: ");
            var freq = ReadRequired();

            if (!TryReadDate("Novi StartDate (dd.MM.yyyy): ", out var start)) return;

            SysConsole.Write("Novi EndDate (dd.MM.yyyy) ili ENTER: ");
            var endInput = (SysConsole.ReadLine() ?? "").Trim();
            DateOnly? end = null;
            if (!string.IsNullOrWhiteSpace(endInput))
            {
                if (!DateOnly.TryParseExact(endInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var parsed))
                {
                    SysConsole.WriteLine("Neispravan EndDate!");
                    return;
                }
                end = parsed;
                if (end.Value < start)
                {
                    SysConsole.WriteLine("EndDate ne moze biti prije StartDate!");
                    return;
                }
            }

            var ok = await _svc.UpdateAsync(id, patientId, medicationId, dose, freq, start, end);
            SysConsole.WriteLine(ok ? "Azurirano." : "Terapija ne postoji.");
        }

        private async Task DeleteAsync()
        {
            if (!TryReadInt("MedicationOrder ID: ", out var id)) return;

            SysConsole.Write("Potvrda brisanja (DA/NE): ");
            var confirm = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (confirm != "DA")
            {
                SysConsole.WriteLine("Brisanje prekinuto.");
                return;
            }

            var ok = await _svc.DeleteAsync(id);
            SysConsole.WriteLine(ok ? "Obrisano." : "Terapija ne postoji.");
        }

        private static bool TryReadInt(string prompt, out int result)
        {
            SysConsole.Write(prompt);
            return int.TryParse(SysConsole.ReadLine(), out result);
        }

        private static bool TryReadDate(string prompt, out DateOnly date)
        {
            SysConsole.Write(prompt);
            var s = (SysConsole.ReadLine() ?? "").Trim();
            return DateOnly.TryParseExact(s, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out date);
        }

        private static string ReadRequired()
        {
            var s = (SysConsole.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(s))
                throw new Exception("Polje ne smije biti prazno!");
            return s;
        }
    }
}
