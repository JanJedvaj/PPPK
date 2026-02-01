using System;
using System.Linq;
using System.Threading.Tasks;
using SysConsole = System.Console;
using PPPK.Medical.Console.Models;
using PPPK.Medical.Console.Services;

namespace PPPK.Medical.Console.UI
{
    public class ConditionMenu
    {
        private readonly ConditionService _conditions;

        public ConditionMenu(ConditionService conditions)
        {
            _conditions = conditions;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine("--- STANJA / BOLESTI (CONDITIONS) ---");
                SysConsole.WriteLine("1) Dodaj stanje");
                SysConsole.WriteLine("2) Lista stanja (search)");
                SysConsole.WriteLine("3) Azuriraj stanje");
                SysConsole.WriteLine("4) Obrisi stanje");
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

            SysConsole.Write("Opis (ENTER za prazno): ");
            var desc = SysConsole.ReadLine();
            if (string.IsNullOrWhiteSpace(desc)) desc = null;

            var id = await _conditions.CreateAsync(new Condition
            {
                Name = name,
                Description = desc
            });

            SysConsole.WriteLine($"Stanje dodano. ID={id}");
        }

        private async Task ListAsync()
        {
            SysConsole.Write("Search (naziv) ili ENTER: ");
            var s = (SysConsole.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(s)) s = null;

            var list = await _conditions.GetAllAsync(s);

            if (!list.Any())
            {
                SysConsole.WriteLine("Nema stanja.");
                return;
            }

            foreach (var c in list)
                SysConsole.WriteLine($"{c.Id}: {c.Name}");
        }

        private async Task UpdateAsync()
        {
            if (!TryReadInt("Condition ID: ", out var id))
                return;

            var existing = await _conditions.GetByIdAsync(id);
            if (existing == null)
            {
                SysConsole.WriteLine("Stanje ne postoji.");
                return;
            }

            SysConsole.Write($"Novi naziv ({existing.Name}): ");
            var name = SysConsole.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = existing.Name;

            SysConsole.Write($"Novi opis ({existing.Description ?? "-"}) (ENTER = ostavi): ");
            var desc = SysConsole.ReadLine();
            if (string.IsNullOrWhiteSpace(desc)) desc = existing.Description;

            var ok = await _conditions.UpdateAsync(id, name!, desc);
            SysConsole.WriteLine(ok ? "Azurirano." : "Neuspjesno.");
        }

        private async Task DeleteAsync()
        {
            if (!TryReadInt("Condition ID: ", out var id))
                return;

            SysConsole.Write("Potvrda brisanja (DA/NE): ");
            var confirm = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (confirm != "DA")
            {
                SysConsole.WriteLine("Brisanje prekinuto.");
                return;
            }

            var ok = await _conditions.DeleteAsync(id);
            SysConsole.WriteLine(ok ? "Obrisano." : "Stanje ne postoji.");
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
