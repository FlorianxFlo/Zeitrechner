namespace Zeitrechner;


//Feature List:    
//                  - Speicher soll speicherbar sein als datei! soll als Json oder als Datenbank realisiert werden
//                  - Speicher vom Letzten mal einlesen möglich machen!
//                  - Config datei für globale, persistente einstellungen (Unter18, in ausbildung oder duali, Regelarbeitszeit) implementieren
//                  - Möglichkeit der änderung der Globalen einstellungen implementieren
//                  - ?Genaue SAP berechnungen mit eingliedern?
//                  - Ordentliche Beschreibungen und Doku ( Tutorial Klasse implementieren)
//                  - Wenn weniger als 4 stunden arbeitszeit dann ganzer gleitzeittag verbraucht (Mindestarbeitszeit)
//                  - Kernarbeitszeiten checken lassen auch bei den oben. Mo bis Do: 9 bis 15 uhr Freitags: 9 bis 13 Uhr
//                  - Wenn Zeitpunkt falsch eingegeben, dann nur das fehlende wieder eingeben müssen 
//                  - PauschalBerechnung auf gemeinsame Methode umstellen
//
//                  Bugs
//                  - Wenn exit geschriben wird dann wird Wert zurückgesetzt
//                  


//Erledigt:
//- Wenn heimgehzeit eingegeben dann soll stundenberechnung möglich sein
//- 10 Stundengrenze einfügen
//- Berechnungsmöglichkeiten für Minderjährige hinzufügen
//- Bei 45 Minuten arbeitszeit soll gesagt werden wann 9 und 10 stunden erreicht werden

class Zeitrechner()
{
    //Grundkonfigurationen, Grundlegende Programmbausteine  
    internal static TimeOnly[] Speicher = new TimeOnly[4];
    internal static TimeOnly standard = new TimeOnly(00, 00);
    internal static TimeOnly sechsUhr = new TimeOnly(6, 0);
    internal static TimeOnly siebenUhr = new TimeOnly(07, 00);
    internal static TimeOnly achtzehnUhr = new TimeOnly(18, 00);
    internal static TimeOnly zwanzigUhr = new TimeOnly(20, 00);

    internal static TimeSpan nullMinuten = new TimeSpan(0, 0, 0);
    internal static TimeSpan vierandhalbStunden = new TimeSpan(4,30,0);
    internal static TimeSpan sechsStunden = new TimeSpan(6, 0, 0);
    internal static TimeSpan achtStunden = new TimeSpan(8, 0, 0);
    internal static TimeSpan NeunStunden = new TimeSpan(9, 0, 0);
    internal static TimeSpan zehnStunden = new TimeSpan(10, 0, 0);
    internal static TimeSpan Minuten30 = new TimeSpan(0, 30, 0);
    internal static TimeSpan Minuten45 = new TimeSpan(0, 45, 0);
    internal static TimeSpan Minuten60 = new TimeSpan(0, 60, 0);
    internal static TimeSpan regelarbeitszeit = new TimeSpan(7,36,0);

    internal static Settings.Profilauswahl Profil = Settings.GetSelectedProfile(); //Am Programmstart entsprechendes Profil laden


    public static void MenueBefehleAusgeben()
    {
        //Gibt die Programmübersicht aus
        System.Console.WriteLine("Vefügbahre Befehle: \n0: Beendet das Programm \n1: Ankunftszeit eingeben \n2: Pausenstartzeit eingeben \n3: Pausenendzeiteingeben \n4: Heimgehzeit eingeben \n5: Zeitberechnung durchführen \n6: Appsettings anpassen \n7: Konsolenfenster leeren \n8: Tutorial starten\n");
    }
    
    protected static void SpeicherAusgeben()
    {
        SpeicherAusgeben(Speicher);
    }   //Konstruktor ohne Parameter zum Ausgeben vom Speicherstand
    
    protected static void SpeicherAusgeben(TimeOnly[] Speicher) //Gibt den aktuellen Speicherstand aus
    {
        TimeOnly standard = new TimeOnly();

        Console.WriteLine("Aktueller Speicherzustand:");
        for (int i = 0; i < Speicher.Length; i++)
        {
            if (Speicher[i].Equals(standard))
            {
                Console.WriteLine(Speicher [i] + "  -> Noch nicht eingegeben!");
            }
            else
            {
                switch (i)
                {
                    case 0:
                        Console.WriteLine(Speicher[0] + " Ankunftszeit");
                        break;
                    case 1:
                        Console.WriteLine(Speicher[1] + " Pausenbeginn");
                        break;
                    case 2:
                        Console.WriteLine(Speicher[2] + " Pausenende");
                        break;
                    case 3:
                        Console.WriteLine(Speicher[3] + " Heimgehzeit");
                        break;
                }
            }
        }
        Console.WriteLine('\n');
    }

    public static void MenueAufrufen()
    {
        MenueAufrufen(Speicher);
    }
    public static void MenueAufrufen(TimeOnly[] Speicher)   //Zentrales Menü zur Programmverwaltung! Steuert das Programm
    {
        int eingabe = (int)Reader.ReadMenueChoiceFromConsole();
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
                Speicher[0] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben(Speicher);
                MenueBefehleAusgeben();           
                break;

            case 2: //Pausenstart eintragen 
                Console.WriteLine("Eingeben der Startzeit der Pause gestartet!\n");
                Speicher[1] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben(Speicher);
                MenueBefehleAusgeben();
                break;

            case 3: //pausenende Eintragen 
                Console.WriteLine("Eingeben der Endzeit der Pause gestartet!\n");
                Speicher[2] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben(Speicher);
                MenueBefehleAusgeben();
                break;

            case 4: //Heimgehzeit eintragen
                Console.WriteLine("Eingeben der Heimgehzeit gestartet!\n");
                Speicher[3] = Reader.ReadTimeFromConsole();
                Console.Clear();
                SpeicherAusgeben();
                MenueBefehleAusgeben();
                break;

            case 5: //Zeitberechnung durchführen / Zeitberechnungsmodul starten
                Console.WriteLine("\nWelche Zeitberechnung möchten sie Durchführen?");
                BerechnungsmöglichkeitenAusgeben();
                break;

            case 6: //Settings Anpassen TODO

                break;

            case 7: //Konsolenfenster Aufrüumen
                Console.Clear();
                SpeicherAusgeben(Speicher);
                MenueBefehleAusgeben();
                break;

            case 8: //Programmtutorial Starten
                Console.Clear();
                SpeicherAusgeben(Speicher);
                MenueBefehleAusgeben();
                Console.WriteLine("Tutorial gestartet!");
                Tutorial tutorial = new Tutorial();
                break;

            case 9: //Zentraler Fehler, startet Menü neu  
                Console.Clear();
                SpeicherAusgeben(Speicher);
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
            menueEingabeBerechnung = Reader.ReadMenueChoiceFromConsole();
            switch (menueEingabeBerechnung)
            {
                case 0: //Zurück zum Menü gehen 
                    Console.WriteLine("zurück zum Menü");
                    Thread.Sleep(500);
                    Console.Clear();
                    SpeicherAusgeben();
                    MenueBefehleAusgeben();
                    MenueAufrufen(Speicher);
                    return;

                case 1: //Mit entsprechenden Werten berechnen 
                    Berechner.BerechneMitWerten(Speicher[0], Speicher[1], Berechner.BerechnePausenlaenge(Speicher[1], Speicher[2]), false);
                    break;
                
                 case 2:    //Zeitpunkt der Pause ausgeben
                    Berechner.AusgabeBerechneZeitpunktPause(Speicher[0]);
                    break;

                case 3:     //Pauschalberechnung mit 30 Minuten durchführen 
                    Berechner.PauschalBerechnen30Minuten(Speicher[0]);
                    break;

                case 4: //Pauschalberechnung mit 45 Minuten durchführen 
                    Berechner.PauschalBerechnen45Minuten(Speicher[0]);
                    break;

                case 5: //Arbeitszeit mit angegebener Pause berechnen 
                    Berechner.ArbeitszeitBerechnen(Speicher[0], Berechner.BerechnePausenlaenge(Speicher[1], Speicher[2]), Speicher[3], true);
                    break;

                 case 6:    //Pauschalberechnug mit 60 Minuten durchführen 
                    Berechner.PauschalBerechnen60Minuten(Speicher[0]);
                    break;

                case 7: //Fenster aufräumen / leeren
                    BerechnungsmöglichkeitenAusgeben();
                    break;

                default:
                    Console.WriteLine("Keine Valide Möglichkeit eingegeben!");
                    break;
            }
        } while (menueEingabeBerechnung != 0);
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
            MenueAufrufen(Speicher);
        }
    
    
    }


}
