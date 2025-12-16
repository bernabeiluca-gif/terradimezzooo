namespace terradimezzooo
{
    internal class Program
    {
        // Mostra lo status del giocatore
        static void MostraStatus(string personaggio, int vita, int danno, double fuga, int posizione, string[] mappa)
        {
            Console.WriteLine($"Personaggio: {personaggio} | Vita: {vita} | Danno: {danno} | Fuga: {fuga}");
            Console.WriteLine("Posizione: " + mappa[posizione]);
        }

        // Aggiorna la posizione del giocatore
        static int TiraEDadi(int posizione, string[] mappa, bool cavalcatura)
        {
            Random rnd = new Random();
            int tiro = rnd.Next(1, 5);

            if (cavalcatura == true)
            {
                tiro = tiro + 2;
                Console.WriteLine("Grazie alla cavalcatura, aggiungi +2 al tiro!");
            }

            Console.WriteLine("Hai tirato: " + tiro);
            posizione = posizione + tiro;
            if (posizione >= mappa.Length)
            {
                posizione = mappa.Length - 1;
            }
            Console.WriteLine("Ti sposti a posizione " + (posizione + 1));

            return posizione;
        }

        // Ritorna vita dopo il combattimento
        static int Combattimento(int vita, int danno)
        {
            Random rnd = new Random();
            int vitaMostro = rnd.Next(5, 12);
            Console.WriteLine("Mostro con " + vitaMostro + " punti vita!");

            while (vita > 0 && vitaMostro > 0)
            {
                int tiroGiocatore = rnd.Next(1, 6);
                int dannoTotale = tiroGiocatore + danno;
                vitaMostro = vitaMostro - dannoTotale;
                Console.WriteLine("Hai tirato il dado: " + tiroGiocatore + " | Danno totale: " + dannoTotale);

                if (vitaMostro > 0)
                {
                    int tiroMostro = rnd.Next(1, 5);
                    vita = vita - tiroMostro;
                    Console.WriteLine("Il mostro attacca con " + tiroMostro + " danni!");
                }
            }

            if (vita > 0)
            {
                Console.WriteLine("Hai sconfitto il mostro!");
            }
            else
            {
                Console.WriteLine("Sei stato sconfitto dal mostro");
            }
            return vita;
        }
        static int BossFinale(int vita, int danno)
        {
            Random rnd = new Random();
            int vitaboss = 20;
            Console.WriteLine("Attenzione! Davanti a te si dimostra l ultima sfida, devi sconfiggere il boss finale!");
            Console.WriteLine("Vita del boss: " + vitaboss);
            while (vita > 0 && vitaboss > 0)
            {
                int tiroGiocatore = rnd.Next(1, 6);
                int dannoTotale = tiroGiocatore + danno;
                vitaboss = vitaboss - dannoTotale;
                Console.WriteLine("Attacchi il boss e infliggi un danno di: " + dannoTotale);
                Console.WriteLine("Vita del boss rimanente: " + vitaboss);
                if (vitaboss > 0)
                {
                    int attaccoboss = rnd.Next(3, 7);
                    vita = vita - attaccoboss;
                    Console.WriteLine("Il boss ti colpisce e ti infligge un danno di: " + attaccoboss);
                    Console.WriteLine("Vita rimanente: " + vita);
                }
            }
            if (vita > 0)
            {
                Console.WriteLine("Congratulazioni! Hai sconfitto il boss finale!");
            }
            else
            {
                Console.WriteLine("Sei morto");
            }
            return vita;
        }
        static void Main()
        {
            // Array di caselle della mappa
            string[] mappa = { "Contea", "Buckland", "Brea", "Gran Burrone", "Lindon", "Roccia del Corvo", "Moria", "Bosco di Fangorn", "Bosco Atro", "Minas Tirith", "Minas Morgul", "Rivendell", "Fangorn", "Isengard", "Shire", "Lothlorien", "Caradhras", "Helms Deep", "Mirkwood", "Edoras", "Dunharrow", "Minas Anor", "Montagna Solitaria", "Monte Fato" };
            int ultimacasella = mappa.Length - 1;
            int casellaboss = mappa.Length - 2;
            // statistiche
            int vita = 10;
            int danno = 1;
            double fuga = 0;
            int posizione = 0;
            bool cavalcatura = false;

            // introduzione
            Console.WriteLine("Benvenuto nella Terra di Mezzo! Il tuo obiettivo è raggiungere il Monte Fato e distruggere l'Anello.");
            Console.WriteLine("Ti sposterai attraverso diversi luoghi, affrontando mostri, trovando oggetti e talvolta cavalcando per velocizzare il viaggio.");
            Console.WriteLine("Alcuni luoghi che visiterai:");
            Console.WriteLine("Contea: il tuo villaggio natale, è il posto da dove comincia l avventura!");
            Console.WriteLine("Gran Burrone: rifugio nascosto degli elfi, viene anche chiamata oasi di pace!");
            Console.WriteLine("Moria: oscure miniere piene di mostri, è una zona molto pericolosa dove i nani risvegliarono Balrog!");
            Console.WriteLine("Monte Fato: la tua destinazione finale posta in un grande vulcano dove dovrai distruggere l' anello!");

            // Scelta del personaggio
            Console.WriteLine("Scegli il personaggio: 1) Frodo(+5 vita) 2) Sam(+1 danno) 3) Merry(+0.1 fuga)");
            string scelta = Console.ReadLine();

            if (scelta == "1")
            {
                vita = vita + 5;
            }
            else if (scelta == "2")
            {
                danno = danno + 1;
            }
            else if (scelta == "3")
            {
                fuga = fuga + 0.1;
            }

            Console.WriteLine("Hai scelto il personaggio numero: " + scelta);

            bool giocoFinito = false; // Questo bool indica se il gioco è terminato

            while (giocoFinito == false)
            {
                Console.WriteLine("Scegli un'azione: 1) Tira dado 2) Status 3) Esci");
                string azione = Console.ReadLine(); // Azione che vuole fare il giocatore

                if (azione == "1")
                {
                    // Tira il dado e aggiorna la posizione
                    posizione = TiraEDadi(posizione, mappa, cavalcatura);
                    cavalcatura = false; // dura un solo turno

                    //0=mostro, 1=cavalcatura, 2=pozione, 3=niente
                    Random rnd = new Random();
                    int evento = rnd.Next(0, 7);

                    if (evento == 0)
                    {
                        Console.WriteLine("Un mostro appare! La creatura ha il corpo avvolto da un fumo nero e scuro, indossa dei panni distrutti neri e tiene in mano una falce, ha un aspetto molto spaventoso, sembra che ti voglia combattere!");
                        vita = Combattimento(vita, danno);
                    }
                    else if (evento == 1)
                    {
                        cavalcatura = true;
                        Console.WriteLine("Hai trovato una cavalcatura! Il prossimo tiro avanzerai di +2 caselle.");
                    }
                    else if (evento == 2)
                    {
                        vita = vita + 2;
                        Console.WriteLine("Hai trovato una pozione! +2 vita. Vita attuale: " + vita);
                    }
                    else if (evento == 3)
                    {
                        danno = danno + 1;
                        Console.WriteLine("Hai trovato una pozione che ti aumenta il danno di uno in maniera permanente! Danno attuale: " + danno);
                    }
                    else if (evento == 4)
                    {
                        Console.WriteLine("Un mostro appare! La creatura ha il corpo avvolto da un fumo nero e scuro, indossa dei panni distrutti neri e tiene in mano una falce, ha un aspetto molto spaventoso, sembra che ti voglia combattere!");
                        vita = Combattimento(vita, danno);
                    }
                    else if (evento == 5)
                    {
                        Console.WriteLine("Hai incontrato un mago!");
                        Console.WriteLine("Mago: Anche tu sei in viaggio verso il Monte fato? beh che coincidenza allora che ci siamo incontrati! Vedi io sono un mago dai poteri straordinari, e siccome mi stai simpatico e siamo in viaggio verso lo stesso posto deciderò di fare un incantesimo che farà recuperare la tua vita di 5 punti e aumenterà il tuo danno di uno permanentemente!");
                        vita = vita + 5;
                        danno = danno + 1;
                        Console.WriteLine("Vita: " + vita + " Danno: " + danno);
                    }
                    else
                    {
                        Console.WriteLine("La casella è tranquilla, non succede nulla.");
                    }
                }
                else if (azione == "2")
                {
                    MostraStatus(scelta, vita, danno, fuga, posizione, mappa);
                }
                else if (azione == "3")
                {
                    giocoFinito = true;
                }

                if (vita <= 0)
                {
                    Console.WriteLine("Sei morto! Game over.");
                    giocoFinito = true;
                }
                if (posizione >= ultimacasella)
                {
                    posizione = casellaboss;
                }
                if (posizione == casellaboss)
                {
                    vita = BossFinale(vita, danno);
                    if (vita > 0)
                    {
                        posizione = ultimacasella;
                    }
                }
                if (posizione == mappa.Length - 1)
                {
                    Console.WriteLine("Hai raggiunto il Monte Fato e distrutto l'Anello! Hai vinto!");
                    giocoFinito = true;
                }
            }

            Console.WriteLine("Grazie per aver giocato!");
        }
    }
}
