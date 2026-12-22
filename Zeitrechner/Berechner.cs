namespace Zeitrechner
{
    internal class Berechner
    {
        public static void BerechneMitWerten(TimeOnly Startzeitpunkt, TimeOnly pausenzeitpunkt, TimeSpan pausenlaenge, Boolean istPauschal)
        {
            BerechneMitWerten(Startzeitpunkt, pausenzeitpunkt, pausenlaenge, Zeitrechner.Standard, istPauschal);
        }

        public static void BerechneMitWerten(TimeOnly arbeitsbeginn, TimeOnly pausenzeitpunkt, TimeSpan pausenlaenge, TimeOnly heimgehzeit, Boolean istPauschal) //Berechnet mit der angegebenen Pausenzeit 
        {
            //verhindert berechnung, falls die benötigten werte leer sind
            if (arbeitsbeginn.Equals(Zeitrechner.Standard) || pausenlaenge.Equals(Zeitrechner.NullMinuten))
            {
                Thread.Sleep(300);
                Console.WriteLine("Die Berechnung ist nicht möglich, sie haben nicht genügend Zeitangaben gemacht. Sie können alternativ mit Pauschalwerten rechnen.");
                return;
            }

            PausenzeitpunktUeberpruefenAusgeben(arbeitsbeginn, pausenzeitpunkt);

            if (!istPauschal)
            Console.WriteLine("Du hast " + pausenlaenge + " Minuten pause gemacht");

            //Arbeitsbeginn wird zur einfachen berechnung um pausenzeit nach hinten verschoben
            TimeOnly ArbeitsbeginnUndPause = arbeitsbeginn.Add(+pausenlaenge);
            

            //Gibt an wann die Regelarbeitszeit erreicht ist
            TimeOnly ZeitpunktRegelarbeitszeitErreicht = ArbeitsbeginnUndPause.Add(Zeitrechner.regelarbeitszeit);
            Console.WriteLine("Um " + ZeitpunktRegelarbeitszeitErreicht + " Uhr ist die Regelarbeitszeit erreicht");

            //Beendet die Berechnung da minderjährige nur 8 stunden arbeiten dürfen
            if(Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig)
            {
                Console.WriteLine("Du darfst nur bis " + ArbeitsbeginnUndPause.Add(Zeitrechner.AchtStunden) + " Uhr arbeiten!");
                return;
            }

            //Berechnet wann 45 Minuten Pause Benötigt werden. 
            TimeOnly ZeitpunktNeunStundenErreicht = ArbeitsbeginnUndPause.Add(Zeitrechner.NeunStunden);

            //Gibt die Uhrzeit aus, ab wann 45 Minuten Pause benötigt werden //Die Config müsste eigentlich egal sein hier aber bei Azubi nochmal anders 
           
            LangeArbeitszeitenAusgabe(ZeitpunktNeunStundenErreicht, 9);
            if (IstAusserhalbArbeitszeitUeberprüfen(ZeitpunktNeunStundenErreicht)){
                return;
            }

            TimeOnly ZeitZehnStundenErreicht = ArbeitsbeginnUndPause.Add(Zeitrechner.ZehnStunden);
            LangeArbeitszeitenAusgabe(ZeitZehnStundenErreicht, 10);        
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

        public static void LangeArbeitszeitenAusgabe(TimeOnly Zeitpunkt, int stundenZuPrüfen)   //Gibt je nach Stunden zu prüfen eine Ausgabe auf der Konsole aus
        {
            switch (stundenZuPrüfen) {
                case 9:
                    if (IstAusserhalbArbeitszeitUeberprüfen(Zeitpunkt)){
                        Console.WriteLine("Da du nicht Länger als " + UhrzeitArbeitsende() + " Uhr arbeiten darfst, kannst du die Arbeitszeit von " + stundenZuPrüfen + " Stunden nicht erreichen!\n"); break;
                    }
                    else
                    {
                        Console.WriteLine("Wenn du länger als " + Zeitpunkt + " Uhr arbeitest musst du 45 Minuten Pause machen!\n");
                    }
                    break;
                case 10:
                    if (IstAusserhalbArbeitszeitUeberprüfen(Zeitpunkt)){
                        Console.WriteLine("Du kannst die Maximalarbeitszeit von 10 Stunden nicht erreichen, da der Zeitpunkt nach " + UhrzeitArbeitsende() + " Uhr liegt!");
                    }
                    else
                    {
                        Console.WriteLine("Um " + Zeitpunkt + " Uhr sind die 10 Arbeitsstunden erreicht. Dann musst du Gehen! Erfolgreicher Tag heute!");
                    }
                    break;
                default: Console.WriteLine("Wie hast du das denn geschafft? So soll das aber nicht sein! D:"); break;
            }
        }
        
        public static bool IstAusserhalbArbeitszeitUeberprüfen(TimeOnly zuUerberpruefendeZeit)  //Ueberprueft ob die Zeit innerhalb der Arbeitszeiten des deutschen Arbeitsrechts ist
        {
            if (zuUerberpruefendeZeit.Equals(Zeitrechner.Standard))
            {
                Console.WriteLine("Sie haben die Zeit zurückgesetzt!");
                return false;
            }

            else if ((Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig || Zeitrechner.Profil == Settings.Profilauswahl.AzubiUndDuali) && (zuUerberpruefendeZeit > Zeitrechner.AchtzehnUhr || zuUerberpruefendeZeit < Zeitrechner.SiebenUhr))
            { 
                return true;
            }
            
            else if (Zeitrechner.Profil == Settings.Profilauswahl.Arbeitnehmer && (zuUerberpruefendeZeit > Zeitrechner.ZwanzigUhr || zuUerberpruefendeZeit < Zeitrechner.SechsUhr))
            {
                return true;
            }
            else
            {
                return false; 
            }

        }

        //Methoden zur Pause 
        public static void AusgabeBerechneZeitpunktPause(TimeOnly arbeitsbeginn)  //Gibt den spätesten Zeitpunkt aus, wann eine Pause gemacht werden muss
        {
            //Berechnet den spätesten Pausenzeitpunkt und gibt ihn auf der Konsole aus 
            TimeOnly zeitpunktPause = BerechneZeitpunktPause(arbeitsbeginn);
            if (zeitpunktPause.Equals(Zeitrechner.Standard))
            {
                Console.WriteLine("\nDu musst heute keine Pause machen, da der Zeitpunkt nach der Erlaubten Arbeitszeit wäre!\n");
                return;
            }
            Console.WriteLine("Du musst spätestens um " + zeitpunktPause + " Uhr eine Pause machen");
        }

        public static TimeOnly BerechneZeitpunktPause(TimeOnly arbeitsbeginn) //Berechnet den Zeitpunkt wann spätestens eine Pause gemacht werden muss (4,5 Stunden bzw. 6 Stunden)
        {   
            try
            {
                if (arbeitsbeginn.Equals(Zeitrechner.Standard))
                {
                    Console.WriteLine("Du hast Keine Ankunftszeit eingegeben! Damit ist die Berechnung unmöglich!");
                    throw new ArgumentException("Keine Ankunftszeit angegeben!");
                    
                }

                if (Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig)
                {
                    TimeOnly MJZeitpunkt30MinPause = arbeitsbeginn.Add(Zeitrechner.VierandhalbStunden);
                    
                    TimeOnly MJZeitpunkt60MinPause = arbeitsbeginn.Add(Zeitrechner.SechsStunden);
                    bool ungueltig = IstAusserhalbArbeitszeitUeberprüfen(MJZeitpunkt30MinPause);
                    if (ungueltig)
                    {
                        return Zeitrechner.Standard;                    
                    }
                    return MJZeitpunkt30MinPause;
                }

                else
                {
                    TimeOnly zeitpunktPause = arbeitsbeginn.Add(+Zeitrechner.SechsStunden);
                    bool ungueltig = IstAusserhalbArbeitszeitUeberprüfen(zeitpunktPause);
                    if (ungueltig)
                    {
                        return Zeitrechner.Standard;
                    }
                    return zeitpunktPause;
                
                }
            }
            catch (ArgumentException)
            {
                return Zeitrechner.Standard;
            }
        }

        //public static TimeSpan BerechnePausenlaenge()
        //{
        //    return BerechnePausenlaenge(Zeitrechner.Speicher[1], Zeitrechner.Speicher[2]);
        //}

        public static TimeSpan BerechnePausenlaenge(TimeOnly pausenbeginn, TimeOnly pausenende) //Berechnet die Pausenlänge, wenn valide zeiten eingegeben werden 
        {
            if ((pausenbeginn.Equals(Zeitrechner.Standard) || pausenende.Equals(Zeitrechner.Standard))){
                return Zeitrechner.NullMinuten;
            }
            return pausenende - pausenbeginn;
        }

        public static TimeOnly BerechneArbeitsbeginnUndPause(TimeOnly ankunftszeit, TimeSpan pausenlaenge)
        {
            return ankunftszeit.Add(pausenlaenge);
        }

        public static void PausenzeitpunktUeberpruefenAusgeben(TimeOnly Arbeitsbeginn, TimeOnly pausenzeitpunkt)
        {
            TimeOnly spaetesterPausenzeitpunkt = BerechneZeitpunktPause(Arbeitsbeginn);
            if (pausenzeitpunkt > spaetesterPausenzeitpunkt) //Auslagern auf Methode, die nur aufgerufen wird wenn nicht pauschal berechnet wird
            {
                if (Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig)
                {
                    Console.WriteLine("Die Zeitbuchuchung so ist ungültig! Du musst bereits nach 4,5 Stunden Pause machen");
                }
                else
                {
                    Console.WriteLine("Die Zeitbuchuchung so ist ungültig! Du musst bereits nach 6 stunden Pause machen");
                }

                Console.WriteLine("Du hättest spätestens um" + spaetesterPausenzeitpunkt + " eine halbe Stunde Pause machen müssen ");
            }
        }
        //Methoden zum Pauschalen Berechnen
        public static void PauschalBerechnen30Minuten(TimeOnly arbeitsbeginn) //Berechnet den Pausenzeitpunkt mit einer Pauschalpausenlänge von 30 Minuten 
        {
            //Würde ja theoretisch schon gehen da azubis auch gleitzeitkonto haben und nach 4,5 stunden nur 30 minuten und erst nach 6 stunden 60 minuten machen müssen
            if (Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig)
            {
                Console.WriteLine("Du bist noch Minerjährig und musst 60 Minuten Pause machen. Du kannst diese Pauschalberechnung nicht durchführen!");
                return;
            }
            Console.WriteLine("Die Pauschalberechnung mit 30 Minuten Pause wird durchgeführt\n");
            PauschalBerechnen(arbeitsbeginn, Zeitrechner.Minuten30);

        }
       
        public static void PauschalBerechnen45Minuten(TimeOnly arbeitsbeginn) //Berechnet den Pausenzeitpunkt mit einer Pauschalpausenlänge von 45 Minuten 
        {
            if (Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig)
            {
                Console.WriteLine("Du bist noch Minerjährig und musst 60 Minuten Pause machen. Du kannst diese Pauschalberechnung nicht durchführen!\n");
                return;
            }
            Console.WriteLine("Die Pauschalberechnung mit 45 Minuten Pause wird durchgeführt\n");
            PauschalBerechnen(arbeitsbeginn, Zeitrechner.Minuten45);
        }

        public static void PauschalBerechnen60Minuten(TimeOnly arbeitsbeginn) //Berechnet den Pausenzeitpunkt mit einer Pauschalpausenlänge von 60 Minuten
        {
            Console.WriteLine("Die Pauschalberechnung mit 60 Minuten Pause wird durchgeführt\n");
            PauschalBerechnen(arbeitsbeginn, Zeitrechner.Minuten60);
        }

        public static void PauschalBerechnen(TimeOnly arbeitsbeginn, TimeSpan pausenlaenge) //Berechnet den Pausenzeitpunkt pauschal mit der Eingabelänge
        {
            if (arbeitsbeginn.Equals(Zeitrechner.Standard))
            {
                Console.WriteLine("Du hast keine Ankunftszeit eingegeben! Damit ist die berechnung unmöglich!\n");
                return;
            }

            AusgabeBerechneZeitpunktPause(arbeitsbeginn);

            TimeOnly ArbeitsbeginnUndPause = BerechneArbeitsbeginnUndPause(arbeitsbeginn, pausenlaenge);

            TimeOnly FrühstesArbeitsende = ArbeitsbeginnUndPause.Add(Zeitrechner.regelarbeitszeit);
            Console.WriteLine("Um " + FrühstesArbeitsende + " Uhr ist die Regelarbeitszeit erreicht");
            if (IstAusserhalbArbeitszeitUeberprüfen(FrühstesArbeitsende))
            {
                Console.WriteLine("Du kannst die Regelarbeitszeit nichtmehr erreichen, da sie außerhalb des gesetzlich erlaubten Zeitraumes ist.\n");
                return;
            }

            //Funktion unnötig??
            //if (Zeitrechner.ConfigMindJaehrigAktiv == true)
            //{
            //    TimeOnly MindJhrgMaxArbeitszeit = ArbeitsbeginnUndPause.Add(Zeitrechner.achtStunden);
            //    Console.WriteLine("Du darfst maximal bis " + MindJhrgMaxArbeitszeit + " Uhr arbeiten.\n");
            //    return;
            //}

            TimeOnly ZeitpunktNeunStundenErreicht = ArbeitsbeginnUndPause.Add(Zeitrechner.NeunStunden);

            if (pausenlaenge < Zeitrechner.Minuten45)
            {
                LangeArbeitszeitenAusgabe(ZeitpunktNeunStundenErreicht, 9);
            }
            else if (IstAusserhalbArbeitszeitUeberprüfen(ZeitpunktNeunStundenErreicht) == false){
                Console.WriteLine("Um " + ZeitpunktNeunStundenErreicht + " Uhr sind die 9 Stunden Arbeitszeit erreicht");
            }
            if (IstAusserhalbArbeitszeitUeberprüfen(ZeitpunktNeunStundenErreicht))
            {
                return;
            }

            TimeOnly ZeitZehnStundenErreicht = ArbeitsbeginnUndPause.Add(Zeitrechner.ZehnStunden);
            LangeArbeitszeitenAusgabe(ZeitZehnStundenErreicht, 10);



            //if (pausenlaenge < Zeitrechner.Minuten45)
            //{
            //    //Berechnet wann 45 Minuten Pause Benötigt werden. 
            //    TimeOnly Uhrzeit45MinutenPause = ArbeitsbeginnUndPause.Add(Zeitrechner.NeunStunden);

            //    bool ZeitIstAusserhalb = IstAusserhalbArbeitszeitUeberprüfen(Uhrzeit45MinutenPause);


            //    //Gibt die Uhrzeit aus, ab wann 45 Minuten Pause benötigt werden
            //    if (Zeitrechner.ConfigDualiAktiv == true && ZeitIstAusserhalb == true)
            //    {
            //        Console.WriteLine("Da du nicht länger als 18 Uhr arbeiten darfst kannst du die Arbeitszeit von 9 Stunden Nicht erreichen!\n");
            //        return;
            //    }
            //    else if(Zeitrechner.ConfigANAktiv == true && ZeitIstAusserhalb == true)
            //    {
            //        Console.WriteLine("Da du nicht länger als 20 Uhr arbeiten darst kannst du die Arbeitszeit von 9 Stunden nicht erreichen!\n");
            //        return;                
            //    }
            //    else
            //    {
            //        Console.WriteLine("Wenn du Länger als " + Uhrzeit45MinutenPause + " Uhr arbeitest, hast du due 9 Stunden erreicht und musst du 45 Minuten Pause machen!\n");
            //    }
            //}
            //else
            //{
            // TimeOnly ArbeitszeitNeunStunden = ArbeitsbeginnUndPause.Add(Zeitrechner.NeunStunden);
            // if (IstAusserhalbArbeitszeitUeberprüfen(ArbeitszeitNeunStunden))
            //    {
            //        Console.WriteLine("Du kannst die Arbeitszeit von 9 Stunden nicht erreichen, da sie außerhalb der erlaubten Arbeitszeit wäre");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Um " + ArbeitszeitNeunStunden + " Uhr sind 9 Stunden Arbeitszeit erreicht");
            //        TimeOnly ArbeitszeitZehnStunden = ArbeitsbeginnUndPause.Add(Zeitrechner.zehnStunden);
            //        if (IstAusserhalbArbeitszeitUeberprüfen(ArbeitszeitZehnStunden))
            //        {
            //            Console.WriteLine("Du kannst die Maximalarbeitszeit von 10 Stunden nicht erreichen, da sie außerhalb der erlaubten Arbeitszeit wäre");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Um " + ArbeitszeitZehnStunden + " Uhr ist die Maximalarbeitszeit von 10 Stunden erreicht.");
            //        }
                //}
                Console.WriteLine("");
            //}




        }

        public static void ArbeitszeitBerechnen(TimeOnly arbeitsbeginn, TimeOnly arbeitsende)
        {
            ArbeitszeitBerechnen(arbeitsbeginn, Zeitrechner.NullMinuten, arbeitsende, false);
        }
        public static void ArbeitszeitBerechnen(TimeOnly arbeitsbeginn, TimeSpan pausenlaenge, TimeOnly heimgehzeit, Boolean istPauseAngegeben) //Berechnet die Arbeitszeit in Stunden
        {
            Console.WriteLine("Berechnen der Arbeitszeit gestartet!\n");
            if (arbeitsbeginn.Equals(Zeitrechner.Standard) || heimgehzeit.Equals(Zeitrechner.Standard))
            {
                Console.WriteLine("Die Berechnung ist nicht möglich! Es fehlen Angaben!");
                return;
            }
            //else if (Zeitrechner.Speicher[1].Equals(Zeitrechner.standard) || Zeitrechner.Speicher[2].Equals(Zeitrechner.standard))
            //{
            //    Console.WriteLine("Du keine Pause eingegeben. Damit ist die Berechnung nicht möglich.\n");
            //    return;
            //}
            else
            {
                Console.WriteLine("Die Zeitberechnung wird durchgeführt!\n");
               

                //unnötig? da die zeiten bereits in der Eingabe überprüft werden 
                if (IstAusserhalbArbeitszeitUeberprüfen(arbeitsbeginn) || IstAusserhalbArbeitszeitUeberprüfen(heimgehzeit))
                {
                    Console.WriteLine("Die eingegebenen Zeitpunkte im Speicher sind außerhalb der möglichen Arbeitszeit");
                    return;
                }

                //Berechnet die Pausenlänge
                //TimeSpan pausenlaenge = BerechnePausenlaenge();
                if (!pausenlaenge.Equals(Zeitrechner.NullMinuten)){
                    Console.WriteLine("Du hast " + pausenlaenge + " Minuten pause gemacht");
                }
                
                //Arbeitsbeginn wird zur einfachen berechnung um pausenzeit nach hinten verschoben
                TimeOnly ArbeitsbeginnUndPause = BerechneArbeitsbeginnUndPause(arbeitsbeginn, pausenlaenge);

                TimeSpan Arbeitslaenge = heimgehzeit - ArbeitsbeginnUndPause;

                

                if (!(Arbeitslaenge >= Zeitrechner.SechsStunden) && !(Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig))
                {
                    Console.WriteLine("Du musst keine Pause machen, da deine Arbeitslänge unter 6 Stunden ist");
                }
               
                //Funktioniert nicht!!! 
               // else if (istPauseAngegeben == false && pausenlaenge.Equals(Zeitrechner.NullMinuten))
               // {
               //     Console.WriteLine("Du hast keine Pause angegeben! Da die Arbeitslänge länger als 6 Stunden ist musst du eine Pause machen!");
               // }
                else
                {
                    Console.WriteLine("Bei dieser Arbeitslänge muss du mind. 30 Minuten Pause machen! \nDie Pause wurde automatisch der Berechnung zugefügt. Die arbeitslänge unter beachtung der pause wird angezeigt:");
                    Arbeitslaenge = heimgehzeit - BerechneArbeitsbeginnUndPause(arbeitsbeginn, Zeitrechner.Minuten30);
                    TimeOnly zeitpunkt6StundenErreicht = arbeitsbeginn.Add(Zeitrechner.SechsStunden);
                    Console.WriteLine("6 Stunden erreicht um: " + zeitpunkt6StundenErreicht + " Uhr");
                }
                TimeSpan ZeitImUnternehmen = heimgehzeit - arbeitsbeginn;   //Entfernen??


                Console.WriteLine("Arbeitszeit: " + Arbeitslaenge + " Stunden");


                
                
                if (Arbeitslaenge < Zeitrechner.regelarbeitszeit)
                {
                    Console.Write("Regelarbeitszeit: ");
                    if ((IstAusserhalbArbeitszeitUeberprüfen(ArbeitsbeginnUndPause.Add(Zeitrechner.regelarbeitszeit)) == false))
                    {
                        Console.WriteLine("Die Regelarbeitszeit ist nicht erreicht!\nEs fehlen " + (Zeitrechner.regelarbeitszeit - Arbeitslaenge) + " Minuten");
                    }
                    else{ 
                        Console.WriteLine("Du kannst die Regelarbeitszeit nicht mehr erreichen!");}
                    }
                else{
                    Console.WriteLine("Die Regelarbeitszeit ist um " + ArbeitsbeginnUndPause.Add(Zeitrechner.regelarbeitszeit) + " Uhr erreicht");
                }
                if (Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig && Arbeitslaenge > Zeitrechner.AchtStunden)
                {
                    Console.WriteLine("Du darfst nicht so lange arbeiten! du darfst maximal bis " + (ArbeitsbeginnUndPause.Add(Zeitrechner.AchtStunden)) + " Uhr arbeiten.");
                }

                if (Arbeitslaenge >= Zeitrechner.NeunStunden && pausenlaenge < Zeitrechner.Minuten45)
                {
                    Console.WriteLine("Wenn du um diese Uhrzeit gehst, brauchst du 45 minuten pause. Du hast weniger als 45 Minuten pause gemacht.\nDir fehlen " + (Zeitrechner.Minuten45 - pausenlaenge) + " Minuten!");

                }
                Console.WriteLine();
                //hier einfügen: check anhand arbeitsstunden wie viel pause benötigt wird und ob das so passt 





            }
            
        }
    }
}
