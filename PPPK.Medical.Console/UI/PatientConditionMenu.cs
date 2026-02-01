using System;
using System.Linq;
using System.Threading.Tasks;
using SysConsole = System.Console;
using PPPK.Medical.Console.Services;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.UI
{
    public class PatientConditionMenu
    {
        private readonly PatientConditionService _svc;

        public PatientConditionMenu(PatientConditionService svc)
        {
            _svc = svc;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine("--- POVIJEST BOLESTI (PATIENT CONDITIONS) ---");
                SysConsole.WriteLine("1) Dodaj zapis");
                SysConsole.WriteLine("2) Lista zapisa (opcionalno po PatientId)");
                SysConsole.WriteLine("3) Detalji zapisa");
                SysConsole.WriteLine("4) Azuriraj zapis");
                SysConsole.WriteLine("5) Obrisi zapis");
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

            if (!TryReadInt("ConditionId: ", out var conditionId)) return;
            if (!await _svc.ConditionExistsAsync(conditionId))
            {
                SysConsole.WriteLine("ConditionId ne postoji.");
                return;
            }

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

            var id = await _svc.CreateAsync(new PatientCondition
            {
                PatientId = patientId,
                ConditionId = conditionId,
                StartDate = start,
                EndDate = end
            });

            SysConsole.WriteLine($"Zapis dodan. ID={id}");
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
                SysConsole.WriteLine("Nema zapisa.");
                return;
            }

            foreach (var pc in list)
            {
                var pat = pc.Patient != null ? $"{pc.Patient.FirstName} {pc.Patient.LastName}" : $"PatientId={pc.PatientId}";
                var cond = pc.Condition != null ? pc.Condition.Name : $"ConditionId={pc.ConditionId}";
                var end = pc.EndDate.HasValue ? pc.EndDate.Value.ToString("dd.MM.yyyy") : "trenutno";
                SysConsole.WriteLine($"{pc.Id}: {pat} | {cond} | {pc.StartDate:dd.MM.yyyy} - {end}");
            }
        }

        private async Task DetailsAsync()
        {
            if (!TryReadInt("PatientCondition ID: ", out var id)) return;

            var pc = await _svc.GetByIdAsync(id);
            if (pc == null)
            {
                SysConsole.WriteLine("Zapis ne postoji.");
                return;
            }

            var pat = pc.Patient != null ? $"{pc.Patient.FirstName} {pc.Patient.LastName}" : $"PatientId={pc.PatientId}";
            var cond = pc.Condition != null ? pc.Condition.Name : $"ConditionId={pc.ConditionId}";
            var end = pc.EndDate.HasValue ? pc.EndDate.Value.ToString("dd.MM.yyyy") : "trenutno";

            SysConsole.WriteLine($"{pc.Id}: {pat}");
            SysConsole.WriteLine($"Stanje: {cond}");
            SysConsole.WriteLine($"Period: {pc.StartDate:dd.MM.yyyy} - {end}");
        }

        private async Task UpdateAsync()
        {
            if (!TryReadInt("PatientCondition ID: ", out var id)) return;

            if (!TryReadInt("Novi PatientId: ", out var patientId)) return;
            if (!await _svc.PatientExistsAsync(patientId))
            {
                SysConsole.WriteLine("PatientId ne postoji.");
                return;
            }

            if (!TryReadInt("Novi ConditionId: ", out var conditionId)) return;
            if (!await _svc.ConditionExistsAsync(conditionId))
            {
                SysConsole.WriteLine("ConditionId ne postoji.");
                return;
            }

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

            var ok = await _svc.UpdateAsync(id, patientId, conditionId, start, end);
            SysConsole.WriteLine(ok ? "Azurirano." : "Zapis ne postoji.");
        }

        private async Task DeleteAsync()
        {
            if (!TryReadInt("PatientCondition ID: ", out var id)) return;

            SysConsole.Write("Potvrda brisanja (DA/NE): ");
            var confirm = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (confirm != "DA")
            {
                SysConsole.WriteLine("Brisanje prekinuto.");
                return;
            }

            var ok = await _svc.DeleteAsync(id);
            SysConsole.WriteLine(ok ? "Obrisano." : "Zapis ne postoji.");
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
    }
}
