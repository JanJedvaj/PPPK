using System;
using System.Threading.Tasks;
using SysConsole = System.Console;

namespace PPPK.Medical.Console.UI
{
    public class Menu
    {
        private readonly PatientMenu _patients;
        private readonly ConditionMenu _conditions;
        private readonly MedicationMenu _medications;
        private readonly PatientConditionMenu _patientConditions;
        private readonly MedicationOrderMenu _medicationOrders;
        private readonly AppointmentMenu _appointments;

        public Menu(
            PatientMenu patients,
            ConditionMenu conditions,
            MedicationMenu medications,
            PatientConditionMenu patientConditions,
            MedicationOrderMenu medicationOrders,
            AppointmentMenu appointments)
        {
            _patients = patients;
            _conditions = conditions;
            _medications = medications;
            _patientConditions = patientConditions;
            _medicationOrders = medicationOrders;
            _appointments = appointments;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                SysConsole.WriteLine("\n=== MEDICAL APP ===");
                SysConsole.WriteLine("1) Pacijenti");
                SysConsole.WriteLine("2) Stanja/Bolesti (Conditions)");
                SysConsole.WriteLine("3) Lijekovi (Medications)");
                SysConsole.WriteLine("4) Povijest bolesti (PatientConditions)");
                SysConsole.WriteLine("5) Terapije (MedicationOrders)");
                SysConsole.WriteLine("6) Specijalisticki pregledi (Appointments)");
                SysConsole.WriteLine("0) Izlaz");
                SysConsole.Write("Odabir: ");

                switch (SysConsole.ReadLine())
                {
                    case "1":
                        await _patients.RunAsync();
                        break;

                    case "2":
                        await _conditions.RunAsync();
                        break;

                    case "3":
                        await _medications.RunAsync();
                        break;

                    case "4":
                        await _patientConditions.RunAsync();
                        break;

                    case "5":
                        await _medicationOrders.RunAsync();
                        break;

                    case "6":
                        await _appointments.RunAsync();
                        break;

                    case "0":
                        return;

                    default:
                        SysConsole.WriteLine("Nepoznata opcija.");
                        break;
                }
            }
        }
    }
}
