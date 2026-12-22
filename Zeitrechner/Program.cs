namespace Zeitrechner;

//Feature List:
//                  - Speicher soll speicherbar sein als datei! soll als Json oder als Datenbank realisiert werden
//                  - Speicher vom Letzten mal einlesen möglich machen!
//                  - Config datei für globale, persistente einstellungen (Unter18, in ausbildung oder duali, Regelarbeitszeit) implementieren
//                  - Möglichkeit der änderung der Globalen einstellungen implementieren
//                  - ?Genaue SAP berechnungen mit eingliedern?
//                  - Ordentliche Beschreibungen und Doku (Tutorial Klasse implementieren)
//                  - Wenn weniger als 4 stunden arbeitszeit dann ganzer gleitzeittag verbraucht (Mindestarbeitszeit)
//                  - Kernarbeitszeiten checken lassen auch bei den oben. Mo bis Do: 9 bis 15 uhr Freitags: 9 bis 13 Uhr
//                  - Wenn Zeitpunkt falsch eingegeben, dann nur das fehlende wieder eingeben müssen 
//                  - PauschalBerechnung auf gemeinsame Methode umstellen
//                  - 6 stundenberechnung als berechnungsoption hinzufügen
//                  - TimeSpan.Zero prüfen
//                  Bugs
//                  - Wenn exit geschrieben wird dann wird Wert zurückgesetzt
//                  

//Erledigt:
//- Wenn Heimgehzeit eingegeben wird, dann soll stundenberechnung möglich sein
//- 10 Stundengrenze einfügen
//- Berechnungsmöglichkeiten für Minderjährige hinzufügen
//- Bei 45 Minuten arbeitszeit soll gesagt werden, wann 9 und 10 stunden erreicht werden

class Zeitrechner()
{
    //Grundkonfigurationen, grundlegende Programmbausteine
    internal static TimeOnly?[] speicher = new TimeOnly?[4];
    //internal static readonly TimeOnly Standard = new TimeOnly(00, 00);
    internal static readonly TimeOnly SechsUhr = new TimeOnly(6, 0);
    internal static readonly TimeOnly SiebenUhr = new TimeOnly(07, 00);
    internal static readonly TimeOnly AchtzehnUhr = new TimeOnly(18, 00);
    internal static readonly TimeOnly ZwanzigUhr = new TimeOnly(20, 00);

    //internal static readonly TimeSpan NullMinuten = new TimeSpan(0, 0, 0);
    internal static readonly TimeSpan VierandhalbStunden = new TimeSpan(4,30,0);
    internal static readonly TimeSpan SechsStunden = new TimeSpan(6, 0, 0);
    internal static readonly TimeSpan AchtStunden = new TimeSpan(8, 0, 0);
    internal static readonly TimeSpan NeunStunden = new TimeSpan(9, 0, 0);
    internal static readonly TimeSpan ZehnStunden = new TimeSpan(10, 0, 0);
    internal static readonly TimeSpan Minuten30 = new TimeSpan(0, 30, 0);
    internal static readonly TimeSpan Minuten45 = new TimeSpan(0, 45, 0);
    internal static readonly TimeSpan Minuten60 = new TimeSpan(0, 60, 0);
    internal static TimeSpan Regelarbeitszeit = new TimeSpan(7,36,0);

    internal static Settings.Profilauswahl Profil = Settings.GetSelectedProfile(); //Am Programmstart entsprechendes Profil laden


    public static void MenueBefehleAusgeben()
    {
        //Gibt die Programmübersicht aus
        System.Console.WriteLine("Vefügbahre Befehle: \n0: Beendet das Programm \n1: Ankunftszeit eingeben \n2: Pausenstartzeit eingeben \n3: Pausenendzeiteingeben \n4: Heimgehzeit eingeben \n5: Zeitberechnung durchführen \n6: Appsettings anpassen \n7: Konsolenfenster leeren \n8: Tutorial starten\n");
    }
    
    protected static void SpeicherAusgeben()
    {
        SpeicherAusgeben(speicher);
    }   //Konstruktor ohne Parameter zum Ausgeben vom Speicherstand
    
    protected static void SpeicherAusgeben(TimeOnly?[] speicher) //Gibt den aktuellen Speicherstand aus
    {
        Console.WriteLine("Aktueller Speicherzustand:");
        for (int i = 0; i < speicher.Length; i++)
        {
            if (speicher[i].Equals(null))
            {
                Console.WriteLine(speicher [i] + "  -> Leer - Noch nicht eingegeben!");
            }
            else
            {
                switch (i)
                {
                    case 0:
                        Console.WriteLine(speicher[0] + " Ankunftszeit");
                        break;
                    case 1:
                        Console.WriteLine(speicher[1] + " Pausenbeginn");
                        break;
                    case 2:
                        Console.WriteLine(speicher[2] + " Pausenende");
                        break;
                    case 3:
                        Console.WriteLine(speicher[3] + " Heimgehzeit");
                        break;
                }
            }
        }
        Console.WriteLine('\n');
    }

    public static void MenueAufrufen()
    {
        MenueAufrufen(speicher);
    }
    public static void MenueAufrufen(TimeOnly?[] speicher)   //Zentrales Menü zur Programmverwaltung! Steuert das Programm
    {
        int eingabe = (int)Reader.ReadMenueChoiceFromConsole(9);
        switch (eingabe)
        {
            case 0: //Beenden des Programms 
                System.Console.WriteLine("Das Programm wird beendet!");
                Thread.Sleep(1000);
                Console.WriteLine("Das Programm wurde erfolgreich Heruntergefahren!");
                Thread.Sleep(400);
                Environment.Exit(0);
                return;
            
            case 1: //Ankunftszeit eintragen 
                Console.WriteLine("Einlesen der Ankunfstzeit gestartet!\n");
                speicher[0] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben(speicher);
                MenueBefehleAusgeben();           
                break;

            case 2: //Pausenstart eintragen 
                Console.WriteLine("Eingeben der Startzeit der Pause gestartet!\n");
                speicher[1] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben(speicher);
                MenueBefehleAusgeben();
                break;

            case 3: //pausenende Eintragen 
                Console.WriteLine("Eingeben der Endzeit der Pause gestartet!\n");
                speicher[2] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben(speicher);
                MenueBefehleAusgeben();
                break;

            case 4: //Heimgehzeit eintragen
                Console.WriteLine("Eingeben der Heimgehzeit gestartet!\n");
                speicher[3] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben();
                MenueBefehleAusgeben();
                break;

            case 5: //Zeitberechnung durchführen / Zeitberechnungsmodul starten
                Console.WriteLine("\nWelche Zeitberechnung möchten sie Durchführen?");
                BerechnungsmöglichkeitenAusgeben();
                break;

            case 6: //Settings Anpassen TODO
                Settings.profilAendern();
                break;

            case 7: //Konsolenfenster Aufrüumen
                Console.Clear();
                SpeicherAusgeben(speicher);
                MenueBefehleAusgeben();
                break;

            case 8: //Programmtutorial Starten
                Console.Clear();
                SpeicherAusgeben(speicher);
                MenueBefehleAusgeben();
                Console.WriteLine("Tutorial gestartet!");
                Tutorial tutorial = new Tutorial();
                break;

            case 9: //Zentraler Fehler, startet Menü neu  
                Console.Clear();
                SpeicherAusgeben(speicher);
                MenueBefehleAusgeben();
                Console.WriteLine("Ein Fehler ist aufgetreten! Sie wurden zurück ins Menü geschickt!");
                break;

            default:
                System.Console.WriteLine("Sie haben keine Valide Option eingegeben.");
                break;
        }
    }

    private static void BerechnungsmöglichkeitenAusgeben()
    {
        Console.Clear();
        SpeicherAusgeben();
        
        Console.WriteLine("Die Berechnungsmöglichkeiten sind: ");
        Console.WriteLine("0: Zurück zum Menü \n1: Mit angegebenen Pausenzeiten berechnen \n2: Pausenzeitpunkt berechnen \n3: Mit 30 Minuten Pauschal ausrechnen \n4: Mit 45 Minuten Pauschal Ausrechnen \n5: Arbeitslänge ausrechnen und überprüfen\n6: Mit 60 Minuten Pauschal Ausrechnen\n7: Konsolenfenster leeren \n");
        Console.WriteLine("Das Berechnungsmodul wurde gestartet!\n");
        int menueEingabeBerechnung;
        
        do
        {
            menueEingabeBerechnung = Reader.ReadMenueChoiceFromConsole(7);
            switch (menueEingabeBerechnung)
            {
                case 0: //Zurück zum Menü gehen 
                    Console.WriteLine("zurück zum Menü");
                    Thread.Sleep(500);
                    Console.Clear();
                    SpeicherAusgeben();
                    MenueBefehleAusgeben();
                    return;

                case 1: //Mit entsprechenden Werten berechnen 
                    if (speicher[0] != null && speicher[1] != null && speicher[2] != null)
                    {
                        Berechner.BerechneMitWerten((TimeOnly)speicher[0], (TimeOnly)speicher[1], Berechner.BerechnePausenlaenge((TimeOnly)speicher[1], (TimeOnly)speicher[2]), false);
                        break;
                    }
                    
                    Console.WriteLine("Du hast nicht genügend Angaben gemacht!");
                    break;
                
                 case 2:    //Zeitpunkt der Pause ausgeben
                    if (speicher[0] != null)
                    {
                        Berechner.AusgabeBerechneZeitpunktPause((TimeOnly)speicher[0]);
                        break;
                    }
                    Console.WriteLine("Du hast nicht genügend Angaben gemacht!");
                    break;

                case 3:     //Pauschalberechnung mit 30 Minuten durchführen 
                    if (speicher[0] != null)
                    {
                        Berechner.PauschalBerechnen30Minuten((TimeOnly)speicher[0]);
                        break;
                    }
                    
                    Console.WriteLine("Du hast nicht genügend Angaben gemacht!");
                    break;

                case 4: //Pauschalberechnung mit 45 Minuten durchführen 
                    if (speicher[0] != null)
                    {
                        Berechner.PauschalBerechnen45Minuten((TimeOnly)speicher[0]);
                        break;
                    }
                    Console.WriteLine("Du hast nicht genügend Angaben gemacht!");
                    break;

                case 5: //Arbeitszeit mit angegebener Pause berechnen 
                    if ((speicher[1].Equals(null) || speicher[2].Equals(null)) && (speicher[0] != null && speicher[3] != null))
                    {
                        Berechner.ArbeitszeitBerechnen((TimeOnly)speicher[0], (TimeOnly)speicher[3]);
                    }
                    else if (SpeicherVollständig(speicher))
                    {
                        Berechner.ArbeitszeitBerechnen((TimeOnly)speicher[0], Berechner.BerechnePausenlaenge((TimeOnly)speicher[1], (TimeOnly)speicher[2]), (TimeOnly)speicher[3]);
                    }
                    break;

                 case 6:    //Pauschalberechnug mit 60 Minuten durchführen 
                    if (speicher[0] != null)
                    {
                        Berechner.PauschalBerechnen60Minuten((TimeOnly)speicher[0]);
                        break;
                    }
                    
                    Console.WriteLine("Du hast keine Ankunftszeit eingegeben! Damit ist die berechnung unmöglich!\n");
                    break;

                case 7: //Fenster aufräumen / leeren  TODO BerechnungsmöglichkeitenAusgeben methode nur für ausgabe, nicht aber für abfrage verantwortlich machen 
                    Console.Clear();
                    SpeicherAusgeben();
        
                    Console.WriteLine("Die Berechnungsmöglichkeiten sind: ");
                    Console.WriteLine("0: Zurück zum Menü \n1: Mit angegebenen Pausenzeiten berechnen \n2: Pausenzeitpunkt berechnen \n3: Mit 30 Minuten Pauschal ausrechnen \n4: Mit 45 Minuten Pauschal Ausrechnen \n5: Arbeitslänge ausrechnen und überprüfen\n6: Mit 60 Minuten Pauschal Ausrechnen\n7: Konsolenfenster leeren \n");

                    break;

                default:
                    Console.WriteLine("Keine Valide Möglichkeit eingegeben!");
                    break;
            }
        } while (menueEingabeBerechnung != 0);
    }

    private static bool SpeicherVollständig(TimeOnly?[] timeOnly)
    {
        if (speicher[0] != null && speicher[1] != null && speicher[2] != null && speicher[3] != null)
        {
            return true;
        }

        return false;
    }

    internal static void zurueckZumMenue()
    {
        Console.WriteLine("zurück zum Menü");
        Thread.Sleep(500);
        Console.Clear();
        SpeicherAusgeben();
        MenueBefehleAusgeben();
        return;
    }
    public static void Main(String[] args)  //Ausführung bei Programmstart
    {
        Console.Title = "Florians Zeitrechner";
        System.Console.WriteLine("Zeitrechner gestartet!");
        Console.WriteLine("-----------------------------------");
        SpeicherAusgeben();
        MenueBefehleAusgeben();
        while (true)
        {
            MenueAufrufen(speicher);
        }
    }
}
