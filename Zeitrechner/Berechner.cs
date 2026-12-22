namespace Zeitrechner
{
    internal class Berechner
    {
        public static void BerechneMitWerten(TimeOnly arbeitsbeginn, TimeOnly pausenzeitpunkt, TimeSpan pausenlaenge, Boolean istPauschal) //Berechnet mit der angegebenen Pausenzeit 
        {
            if (arbeitsbeginn.Equals(null) || pausenlaenge.Equals(null)) //verhindert berechnung, falls die benötigten werte leer sind TODO Löschen, darf nicht leer aufgerufen werden
            {
                Thread.Sleep(300);
                Console.WriteLine("Die Berechnung ist nicht möglich, sie haben nicht genügend Zeitangaben gemacht. Sie können alternativ mit Pauschalwerten rechnen.");
                return;
            }
                
            PausenzeitpunktUeberpruefenAusgeben(arbeitsbeginn, pausenzeitpunkt);

            if (!istPauschal)
                Console.WriteLine("Du hast " + pausenlaenge + " Minuten pause gemacht");

            //Arbeitsbeginn wird zur einfachen berechnung um pausenzeit nach hinten verschoben
            TimeOnly arbeitsbeginnUndPause = arbeitsbeginn.Add(+pausenlaenge);
            

            //Gibt an wann die Regelarbeitszeit erreicht ist
            TimeOnly zeitpunktRegelarbeitszeitErreicht = arbeitsbeginnUndPause.Add(Zeitrechner.Regelarbeitszeit);
            Console.WriteLine("Um " + zeitpunktRegelarbeitszeitErreicht + " Uhr ist die Regelarbeitszeit erreicht");

            //Beendet die Berechnung da minderjährige nur 8 stunden arbeiten dürfen
            if(Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig)
            {
                Console.WriteLine("Du darfst nur bis " + arbeitsbeginnUndPause.Add(Zeitrechner.AchtStunden) + " Uhr arbeiten!");
                return;
            }

            //Berechnet wann 45 Minuten Pause Benötigt werden. 
            TimeOnly zeitpunktNeunStundenErreicht = arbeitsbeginnUndPause.Add(Zeitrechner.NeunStunden);

            //Gibt die Uhrzeit aus, ab wann 45 Minuten Pause benötigt werden //Die Config müsste eigentlich egal sein hier aber bei Azubi nochmal anders 
           
            LangeArbeitszeitenAusgabe(zeitpunktNeunStundenErreicht, 9);
            if (IstAusserhalbArbeitszeitUeberprüfen(zeitpunktNeunStundenErreicht)){
                return;
            }

            TimeOnly zeitZehnStundenErreicht = arbeitsbeginnUndPause.Add(Zeitrechner.ZehnStunden);
            LangeArbeitszeitenAusgabe(zeitZehnStundenErreicht, 10);        
        }

        public static void LangeArbeitszeitenAusgabe(TimeOnly zeitpunkt, int stundenZuPrüfen)   //Gibt je nach Stunden zu prüfen eine Ausgabe auf der Konsole aus
        {
            switch (stundenZuPrüfen) {
                case 9:
                    if (IstAusserhalbArbeitszeitUeberprüfen(zeitpunkt)){
                        Console.WriteLine("Da du nicht Länger als " + Settings.UhrzeitArbeitsende() + " Uhr arbeiten darfst, kannst du die Arbeitszeit von " + stundenZuPrüfen + " Stunden nicht erreichen!\n"); break;
                    }
                    else
                    {
                        Console.WriteLine("Wenn du länger als " + zeitpunkt + " Uhr arbeitest musst du 45 Minuten Pause machen!\n");
                    }
                    break;
                case 10:
                    if (IstAusserhalbArbeitszeitUeberprüfen(zeitpunkt)){
                        Console.WriteLine("Du kannst die Maximalarbeitszeit von 10 Stunden nicht erreichen, da der Zeitpunkt nach " + Settings.UhrzeitArbeitsende() + " Uhr liegt!");
                    }
                    else
                    {
                        Console.WriteLine("Um " + zeitpunkt + " Uhr sind die 10 Arbeitsstunden erreicht. Dann musst du Gehen! Erfolgreicher Tag heute!");
                    }
                    break;
                default: Console.WriteLine("Wie hast du das denn geschafft? So soll das aber nicht sein! D:"); break;
            }
        }
        
        public static bool IstAusserhalbArbeitszeitUeberprüfen(TimeOnly zuUerberpruefendeZeit)  //Ueberprueft ob die Zeit innerhalb der Arbeitszeiten des deutschen Arbeitsrechts ist
        {
            if ((Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig || Zeitrechner.Profil == Settings.Profilauswahl.AzubiUndDuali) && (zuUerberpruefendeZeit > Zeitrechner.AchtzehnUhr || zuUerberpruefendeZeit < Zeitrechner.SiebenUhr))
            { 
                return true;
            }
            if (Zeitrechner.Profil == Settings.Profilauswahl.Arbeitnehmer && (zuUerberpruefendeZeit > Zeitrechner.ZwanzigUhr || zuUerberpruefendeZeit < Zeitrechner.SechsUhr))
            {
                return true;
            }
            return false;
        }

        //Methoden zur Pause 
        public static void AusgabeBerechneZeitpunktPause(TimeOnly arbeitsbeginn)  //Gibt den spätesten Zeitpunkt aus, wann eine Pause gemacht werden muss
        {
            //Berechnet den spätesten Pausenzeitpunkt und gibt ihn auf der Konsole aus 
            TimeOnly? zeitpunktPause = BerechneZeitpunktPauseUndPrüfe(arbeitsbeginn);
            if (zeitpunktPause.Equals(null))
            {
                Console.WriteLine("\nDu musst heute keine Pause machen, da der Zeitpunkt nach der Erlaubten Arbeitszeit wäre!\n");
                return;
            }
            Console.WriteLine("Du musst spätestens um " + zeitpunktPause + " Uhr eine Pause machen");
        }

        private static TimeOnly BerechneZeitpunktPause(TimeOnly arbeitsbeginn){
            if (Zeitrechner.Profil != Settings.Profilauswahl.Minderjaehrig)
            {
                return arbeitsbeginn.Add(Zeitrechner.SechsStunden);
            }

            return arbeitsbeginn.Add(Zeitrechner.VierandhalbStunden);
        }

        internal static TimeOnly? BerechneZeitpunktPauseUndPrüfe(TimeOnly arbeitsbeginn) //Berechnet den Zeitpunkt wann spätestens eine Pause gemacht werden muss (4,5 Stunden bzw. 6 Stunden)
        {   
            TimeOnly ZeitpunktPause = BerechneZeitpunktPause(arbeitsbeginn);
            bool zeitUngueltig = IstAusserhalbArbeitszeitUeberprüfen(ZeitpunktPause);
            if (zeitUngueltig)
            {
                return null;                    
            }
            return ZeitpunktPause;
        }

        public static TimeSpan BerechnePausenlaenge(TimeOnly pausenbeginn, TimeOnly pausenende) //Berechnet die Pausenlänge, wenn valide zeiten eingegeben werden 
        {
            return pausenende - pausenbeginn;
        }

        public static TimeOnly BerechneArbeitsbeginnUndPause(TimeOnly ankunftszeit, TimeSpan pausenlaenge)
        {
            return ankunftszeit.Add(pausenlaenge);
        }

        public static void PausenzeitpunktUeberpruefenAusgeben(TimeOnly arbeitsbeginn, TimeOnly pausenzeitpunkt)
        {

            TimeOnly spaetesterPausenzeitpunkt = BerechneZeitpunktPause(arbeitsbeginn);
            
            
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
                Console.WriteLine("Du bist noch Minderjährig und musst 60 Minuten Pause machen. Du kannst diese Pauschalberechnung nicht durchführen!");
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
            

            AusgabeBerechneZeitpunktPause(arbeitsbeginn);

            TimeOnly arbeitsbeginnUndPause = BerechneArbeitsbeginnUndPause(arbeitsbeginn, pausenlaenge);

            TimeOnly frühstesArbeitsende = arbeitsbeginnUndPause.Add(Zeitrechner.Regelarbeitszeit);
            Console.WriteLine("Um " + frühstesArbeitsende + " Uhr ist die Regelarbeitszeit erreicht");
            if (IstAusserhalbArbeitszeitUeberprüfen(frühstesArbeitsende))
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

            TimeOnly zeitpunktNeunStundenErreicht = arbeitsbeginnUndPause.Add(Zeitrechner.NeunStunden);

            if (pausenlaenge < Zeitrechner.Minuten45)
            {
                LangeArbeitszeitenAusgabe(zeitpunktNeunStundenErreicht, 9);
            }
            else if (IstAusserhalbArbeitszeitUeberprüfen(zeitpunktNeunStundenErreicht) == false){
                Console.WriteLine("Um " + zeitpunktNeunStundenErreicht + " Uhr sind die 9 Stunden Arbeitszeit erreicht");
            }
            if (IstAusserhalbArbeitszeitUeberprüfen(zeitpunktNeunStundenErreicht))
            {
                return;
            }

            TimeOnly zeitZehnStundenErreicht = arbeitsbeginnUndPause.Add(Zeitrechner.ZehnStunden);
            LangeArbeitszeitenAusgabe(zeitZehnStundenErreicht, 10);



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
            ArbeitszeitBerechnen(arbeitsbeginn, TimeSpan.Zero,arbeitsende);
        }
        public static void ArbeitszeitBerechnen(TimeOnly arbeitsbeginn, TimeSpan pausenlaenge, TimeOnly heimgehzeit) //Berechnet die Arbeitszeit in Stunden
        {
            //Macht das so sinn? weil Theoretisch sollte doch dann nicht abgebrochen werden, sondern nur gewarnt werden. 
            //Todo den Logikfehler reparieren - Auskommentiert, da eingaben nur über TimeSpan.Zero laufen? damit Done? 
               // if (pausenlaenge == TimeSpan.Zero)
               // {
               //     if ((heimgehzeit - arbeitsbeginn) > Zeitrechner.SechsStunden)
               //     {
               //         Console.WriteLine("Die Arbeitszeit liegt bei über 6 stunden ohne Pause ");
               //         return;
               //     }
               // }
            
                Console.WriteLine("Die Zeitberechnung wird durchgeführt!\n");
               

                //unnötig? da die zeiten bereits in der Eingabe überprüft werden 
                if (IstAusserhalbArbeitszeitUeberprüfen(arbeitsbeginn) || IstAusserhalbArbeitszeitUeberprüfen(heimgehzeit))
                {
                    Console.WriteLine("Die eingegebenen Zeitpunkte sind außerhalb der möglichen Arbeitszeit");
                    return;
                }

                if (pausenlaenge != TimeSpan.Zero)
                {
                    Console.WriteLine("Du hast " + pausenlaenge + " Minuten pause gemacht");
                }

                //Arbeitsbeginn wird zur einfachen berechnung um pausenzeit nach hinten verschoben
                TimeOnly arbeitsbeginnUndPause = BerechneArbeitsbeginnUndPause(arbeitsbeginn, pausenlaenge);

                TimeSpan? arbeitslaenge = heimgehzeit - arbeitsbeginnUndPause;
                
                if (!(arbeitslaenge >= Zeitrechner.SechsStunden) && Zeitrechner.Profil != Settings.Profilauswahl.Minderjaehrig)
                {
                    Console.WriteLine("Du musst keine Pause machen, da deine Arbeitslänge unter 6 Stunden ist");
                }
               
                //TODO Funktioniert nicht!!! 
               // else if (istPauseAngegeben == false && pausenlaenge.Equals(Zeitrechner.NullMinuten))
               // {
               //     Console.WriteLine("Du hast keine Pause angegeben! Da die Arbeitslänge länger als 6 Stunden ist musst du eine Pause machen!");
               // }
                else
                {
                    Console.WriteLine("Bei dieser Arbeitslänge muss du mind. 30 Minuten Pause machen! \nDie Pause wurde automatisch der Berechnung zugefügt. Die arbeitslänge unter beachtung der pause wird angezeigt:");
                    arbeitslaenge = heimgehzeit - BerechneArbeitsbeginnUndPause(arbeitsbeginn, Zeitrechner.Minuten30);
                    TimeOnly zeitpunkt6StundenErreicht = arbeitsbeginn.Add(Zeitrechner.SechsStunden);
                    Console.WriteLine("6 Stunden erreicht um: " + zeitpunkt6StundenErreicht + " Uhr");
                }


                Console.WriteLine("Arbeitszeit: " + arbeitslaenge + " Stunden");


                
                
                if (arbeitslaenge < Zeitrechner.Regelarbeitszeit)
                {
                    Console.Write("Regelarbeitszeit: ");
                    if ((IstAusserhalbArbeitszeitUeberprüfen(arbeitsbeginnUndPause.Add(Zeitrechner.Regelarbeitszeit)) == false))
                    {
                        Console.WriteLine("Die Regelarbeitszeit ist nicht erreicht!\nEs fehlen " + (Zeitrechner.Regelarbeitszeit - arbeitslaenge) + " Minuten");
                    }
                    else{ 
                        Console.WriteLine("Du kannst die Regelarbeitszeit nicht mehr erreichen!");}
                    }
                else{
                    Console.WriteLine("Die Regelarbeitszeit ist um " + arbeitsbeginnUndPause.Add(Zeitrechner.Regelarbeitszeit) + " Uhr erreicht");
                }
                if (Zeitrechner.Profil == Settings.Profilauswahl.Minderjaehrig && arbeitslaenge > Zeitrechner.AchtStunden)
                {
                    Console.WriteLine("Du darfst nicht so lange arbeiten! du darfst maximal bis " + (arbeitsbeginnUndPause.Add(Zeitrechner.AchtStunden)) + " Uhr arbeiten.");
                }

                if (arbeitslaenge >= Zeitrechner.NeunStunden && pausenlaenge < Zeitrechner.Minuten45)
                {
                    Console.WriteLine("Wenn du um diese Uhrzeit gehst, brauchst du 45 minuten pause. Du hast weniger als 45 Minuten pause gemacht.\nDir fehlen " + (Zeitrechner.Minuten45 - pausenlaenge) + " Minuten!");

                }
                Console.WriteLine();
                //hier einfügen: check anhand arbeitsstunden wie viel pause benötigt wird und ob das so passt 





            }
            
        }
    }

