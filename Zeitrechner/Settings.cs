using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zeitrechner
{
    internal static class Settings
    {
        private static readonly TimeOnly[] PersistenterSpeicher = new TimeOnly[4];
        internal enum Profilauswahl
        {
            Minderjaehrig,
            AzubiUndDuali,
            Arbeitnehmer
        }

        internal static Profilauswahl GetSelectedProfile()
        {
            return Profilauswahl.AzubiUndDuali;
        }


        internal static TimeOnly[] GetPersistenterSpeicher() //übergibt den Persistenten speicher aus, aber nur über einen zwischenspeicher, um veränderungen am Persistenten speicher zu verhindern
        {
            TimeOnly[] übergabeSpeicher = new TimeOnly[PersistenterSpeicher.Length];

            for(int i = 0; i < PersistenterSpeicher.Length; i++)
            {
                übergabeSpeicher[i] = PersistenterSpeicher[i];
            }
            return übergabeSpeicher;
        }

        internal static void profilAendern()
        {
            System.Console.WriteLine("Vefügbahre Befehle: \n0: Zurück zum Menü \n1: Profil einstellen: Minderjährig \n2: Profil einstellen: Azubi oder Duali \n3: Profil einstellen: Arbeitnehmer \n");

            int auswahl = Reader.ReadMenueChoiceFromConsole(4);

            switch (auswahl)
            {
                case 0:Zeitrechner.zurueckZumMenue(); return;
                case 1: Zeitrechner.Profil = Profilauswahl.Minderjaehrig;
                    Console.WriteLine("Das Profil wurde auf Minderjährig umgestellt!");
                    break;
                case 2: Zeitrechner.Profil = Profilauswahl.AzubiUndDuali;
                    Console.WriteLine("Das Profil wurde auf Azubi oder Duali umgestellt!");
                    break;
                case 3: Zeitrechner.Profil = Profilauswahl.Arbeitnehmer;
                    Console.WriteLine("Das Profil wurde auf Arbeitnehmer umgestellt!");
                    Thread.Sleep(300);
                    Zeitrechner.zurueckZumMenue();
                    break;
            }
        }


        internal static int UhrzeitArbeitsende()    //Gibt die Maxialarbeitszeit je Profil als int zurück
        {
            switch (Zeitrechner.Profil)
            {
                case Settings.Profilauswahl.Minderjaehrig: return 18;
                case Settings.Profilauswahl.AzubiUndDuali: return 18;
                case Settings.Profilauswahl.Arbeitnehmer: return 20;
                default: return 0;
            }
        }
    }
}