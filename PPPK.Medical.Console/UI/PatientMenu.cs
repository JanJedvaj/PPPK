using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SysConsole = System.Console;
using PPPK.Medical.Console.Models;
using PPPK.Medical.Console.Services;

namespace PPPK.Medical.Console.UI
{
    public class PatientMenu
    {
        private readonly PatientService _patients;

        public PatientMenu(PatientService patients)
        {
            _patients = patients;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine("--- PACIJENTI ---");
                SysConsole.WriteLine("1) Dodaj pacijenta");
                SysConsole.WriteLine("2) Lista pacijenata (search)");
                SysConsole.WriteLine("3) Detalji pacijenta");
                SysConsole.WriteLine("4) Azuriraj adrese pacijenta");
                SysConsole.WriteLine("5) Obrisi pacijenta");
                SysConsole.WriteLine("0) Nazad");
                SysConsole.Write("Odabir: ");

                switch (SysConsole.ReadLine())
                {
                    case "1":
                        await AddPatientAsync();
                        break;
                    case "2":
                        await ListPatientsAsync();
                        break;
                    case "3":
                        await PatientDetailsAsync();
                        break;
                    case "4":
                        await UpdateAddressesAsync();
                        break;
                    case "5":
                        await DeletePatientAsync();
                        break;
                    case "0":
                        return;
                    default:
                        SysConsole.WriteLine("Nepoznata opcija.");
                        break;
                }
            }
        }

        private async Task AddPatientAsync()
        {
            try
            {
                SysConsole.Write("Ime: ");
                var fn = ReadRequired();

                SysConsole.Write("Prezime: ");
                var ln = ReadRequired();

                SysConsole.Write("OIB (11 brojeva): ");
                var oib = (SysConsole.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(oib) || oib.Length != 11 || !oib.All(char.IsDigit))
                {
                    SysConsole.WriteLine("OIB mora imati tocno 11 brojeva!");
                    return;
                }

                if (await _patients.OibExistsAsync(oib))
                {
                    SysConsole.WriteLine("Pacijent s tim OIB-om vec postoji!");
                    return;
                }

                SysConsole.Write("Datum rodenja (dd.MM.yyyy): ");
                var dobInput = (SysConsole.ReadLine() ?? "").Trim();

                if (!DateOnly.TryParseExact(
                        dobInput,
                        "dd.MM.yyyy",
                        provider: null,
                        style: System.Globalization.DateTimeStyles.None,
                        out var dob))
                {
                    SysConsole.WriteLine("Neispravan datum!");
                    return;
                }

                SysConsole.Write("Spol (M/Z ili ENTER za Unknown): ");
                var g = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();

                var gender = Gender.Unknown;
                if (g == "M") gender = Gender.Male;
                else if (g == "Z") gender = Gender.Female;
                else if (!string.IsNullOrWhiteSpace(g))
                {
                    SysConsole.WriteLine("Spol mora biti M, Z ili prazno!");
                    return;
                }

                SysConsole.Write("Adresa boravista: ");
                var residence = ReadRequired();

                SysConsole.Write("Adresa prebivalista: ");
                var permanent = ReadRequired();

                var id = await _patients.CreateAsync(new Patient
                {
                    FirstName = fn,
                    LastName = ln,
                    Oib = oib,
                    DateOfBirth = dob,
                    Gender = gender,
                    ResidenceAddress = residence,
                    PermanentAddress = permanent
                });

                SysConsole.WriteLine($"Pacijent uspjesno dodan! ID={id}");
            }
            catch (DbUpdateException ex)
            {
                SysConsole.WriteLine(ex.InnerException?.Message ?? ex.Message);
            }
            catch (Exception ex)
            {
                SysConsole.WriteLine(ex.Message);
            }
        }

        private async Task ListPatientsAsync()
        {
            SysConsole.Write("Search (ime/prezime/oib) ili ENTER: ");
            var s = (SysConsole.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(s)) s = null;

            var list = await _patients.GetAllAsync(s);

            if (list.Count == 0)
            {
                SysConsole.WriteLine("Nema pacijenata.");
                return;
            }

            foreach (var p in list)
            {
                SysConsole.WriteLine($"{p.Id}: {p.FirstName} {p.LastName} ({p.Oib})");
            }
        }

        private async Task PatientDetailsAsync()
        {
            if (!TryReadInt("Patient ID: ", out var id))
                return;

            var p = await _patients.GetDetailsAsync(id);
            if (p == null)
            {
                SysConsole.WriteLine("Pacijent ne postoji.");
                return;
            }

            SysConsole.WriteLine();
            SysConsole.WriteLine($"{p.FirstName} {p.LastName} | OIB: {p.Oib}");
            SysConsole.WriteLine($"Boraviste: {p.ResidenceAddress}");
            SysConsole.WriteLine($"Prebivaliste: {p.PermanentAddress}");
            SysConsole.WriteLine($"Datum rodenja: {p.DateOfBirth:dd.MM.yyyy} | Spol: {p.Gender}");

            // Ovo je zgodno za ishod 4 (eager loading) kad kasnije dodamo te podatke:
            if (p.Appointments != null && p.Appointments.Any())
            {
                SysConsole.WriteLine("\nPregledi:");
                foreach (var a in p.Appointments.OrderByDescending(x => x.AppointmentAt))
                {
                    var doc = a.Doctor != null ? a.Doctor.LastName : "Nepoznat";
                    SysConsole.WriteLine($" - {a.AppointmentAt:dd.MM.yyyy HH:mm} | {a.ExamType} | Dr {doc}");
                }
            }

            if (p.Medications != null && p.Medications.Any())
            {
                SysConsole.WriteLine("\nTerapije:");
                foreach (var mo in p.Medications.OrderByDescending(x => x.StartDate))
                {
                    var medName = mo.Medication != null ? mo.Medication.Name : "Nepoznat lijek";
                    SysConsole.WriteLine($" - {medName} | {mo.Dose} | {mo.Frequency}");
                }
            }

            if (p.Conditions != null && p.Conditions.Any())
            {
                SysConsole.WriteLine("\nPovijest bolesti:");
                foreach (var pc in p.Conditions.OrderByDescending(x => x.StartDate))
                {
                    var condName = pc.Condition != null ? pc.Condition.Name : "Nepoznato stanje";
                    var end = pc.EndDate.HasValue ? pc.EndDate.Value.ToString("dd.MM.yyyy") : "trenutno";
                    SysConsole.WriteLine($" - {condName} | {pc.StartDate:dd.MM.yyyy} - {end}");
                }
            }
        }

        private async Task UpdateAddressesAsync()
        {
            if (!TryReadInt("Patient ID: ", out var id))
                return;

            SysConsole.Write("Nova adresa boravista: ");
            var residence = ReadRequired();

            SysConsole.Write("Nova adresa prebivalista: ");
            var permanent = ReadRequired();

            var ok = await _patients.UpdateAddressesAsync(id, residence, permanent);
            SysConsole.WriteLine(ok ? "Adrese azurirane." : "Pacijent ne postoji.");
        }

        private async Task DeletePatientAsync()
        {
            if (!TryReadInt("Patient ID: ", out var id))
                return;

            SysConsole.Write("Potvrda brisanja (DA/NE): ");
            var confirm = (SysConsole.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (confirm != "DA")
            {
                SysConsole.WriteLine("Brisanje prekinuto.");
                return;
            }

            var ok = await _patients.DeleteAsync(id);
            SysConsole.WriteLine(ok ? "Pacijent obrisan." : "Pacijent ne postoji.");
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
