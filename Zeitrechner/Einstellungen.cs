using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zeitrechner
{
     class Einstellungen
    {

        Settings.Profilauswahl profilEingelesen;
        TimeOnly regelarbeitszeit;
        TimeOnly ankunftszeit;
        TimeOnly startzeitpunktPause;
        TimeSpan pausenlaenge;

        Einstellungen(Settings.Profilauswahl profil, TimeOnly regelarbeitszeit)
        {
            this.profilEingelesen = profil;
            this.regelarbeitszeit = regelarbeitszeit;
        }
        
    }

    class Testing
    {
        public static Einstellungen JsonEinlesen()
        {
            string jsonDatei = File.ReadAllText("test.json");
            Einstellungen einst = JsonSerializer.Deserialize<Einstellungen>(jsonDatei);

            return einst;
        }

        public static void jsonSpeichern()
        {

        }


        public static void main(String[] args)
        {
            //Einstellungen einstellung = new Einstellungen(Settings.Profilauswahl.AzubiUndDuali, Zeitrechner.regelarbeitszeit);
            
        }
    }
}
