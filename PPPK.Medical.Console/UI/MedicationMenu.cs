using System;
using System.Linq;
using System.Threading.Tasks;
using SysConsole = System.Console;
using PPPK.Medical.Console.Models;
using PPPK.Medical.Console.Services;

namespace PPPK.Medical.Console.UI
{
    public class MedicationMenu
    {
        private readonly MedicationService _medications;

        public MedicationMenu(MedicationService medications)
        {
            _medications = medications;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine("--- LIJEKOVI (MEDICATIONS) ---");
                SysConsole.WriteLine("1) Dodaj lijek");
                SysConsole.WriteLine("2) Lista lijekova (search)");
                SysConsole.WriteLine("3) Azuriraj lijek");
                SysConsole.WriteLine("4) Obrisi lijek");
                SysConsole.WriteLine("0) Nazad");
                SysConsole.Write("Odabir: ");

                switch (SysConsole.ReadLine())
                {
                    case "1": await AddAsync(); break;
                    case "2": await ListAsync(); break;
                    case "3": await UpdateAsync(); break;
                    case "4": await DeleteAsync(); break;
                    case "0": return;
                    default:
                        SysConsole.WriteLine("Nepoznata opcija.");
                        break;
                }
            }
        }

        private async Task AddAsync()
        {
            SysConsole.Write("Naziv: ");
            var name = ReadRequired();

            SysConsole.Write("Napomena (ENTER za prazno): ");
            var notes = SysConsole.ReadLine();
            if (string.IsNullOrWhiteSpace(notes)) notes = null;

            var id = await _medications.CreateAsync(new Medication
            {
                Name = name,
                Notes = notes
            });

            SysConsole.WriteLine($"Lijek dodan. ID={id}");
        }

        private async Task ListAsync()
        {
            SysConsole.Write("Search (naziv) ili ENTER: ");
            var s = (SysConsole.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(s)) s = null;

            var list = await _medications.GetAllAsync(s);

            if (!list.Any())
            {
                SysConsole.WriteLine("Nema lijekova.");
                return;
            }

            foreach (var m in list)
                SysConsole.WriteLine($"{m.Id}: {m.Name}");
        }

        private async Task UpdateAsync()
        {
            if (!TryReadInt("Medication ID: ", out var id))
                return;

            var existing = await _medications.GetByIdAsync(id);
            if (existing == null)
            {
                SysConsole.WriteLine("Lijek ne postoji.");
                return;
            }

            SysConsole.Write($"Novi naziv ({existing.Name}): ");
            var name = SysConsole.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = existing.Name;

            SysConsole.Write($"Nova napomena ({existing.Notes ?? "-"}) (ENTER = ostavi): ");
            var notes = SysConsole.ReadLine();
            if (string.IsNullOrWhiteSpace(notes)) notes = existing.Notes;

            var ok = await _medications.UpdateAsync(id, name!, notes);
            SysConsole.WriteLine(ok ? "Azurirano." : "Neuspjesno.");
        }

        private async Task DeleteAsync()
        {
            if (!TryReadInt("Medication ID: ", out var id))
                return;

            SysConsole.Write("Potvrda brisanja (DA/NE): ");
            var confirm = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (confirm != "DA")
            {
                SysConsole.WriteLine("Brisanje prekinuto.");
                return;
            }

            var ok = await _medications.DeleteAsync(id);
            SysConsole.WriteLine(ok ? "Obrisano." : "Lijek ne postoji.");
        }

        private static bool TryReadInt(string prompt, out int result)
        {
            SysConsole.Write(prompt);
            return int.TryParse(SysConsole.ReadLine(), out result);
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
