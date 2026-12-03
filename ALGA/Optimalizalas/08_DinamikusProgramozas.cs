using System;
using System.Net.NetworkInformation;

// Névtér (moduláris programozás): a névütközések problémájának megoldására szolgál,
// elkülönítve az osztályt más modulok azonos nevű elemeitől.
namespace OE.ALGA.Optimalizalas
{
    // 8. heti labor feladat - Tesztek: 08_DinamikusProgramozasTesztek.cs

    // A 0-1 hátizsák probléma megoldása „táblázatos” dinamikus programozással (9.3.).
    // A módszer két feltétele (9.3.2.): a feladat optimális részstruktúrájú (a teljes optimum
    // kisebb részproblémák optimumából épül fel) és a részfeladatok átfedőek. Az „oszd meg és
    // uralkodj” felülről lefelé irányával szemben alulról felfelé építkezik, rekurzió nélkül,
    // tárhelyet adva jobb futásidőért cserébe (9.3.5.).
    public class DinamikusHatizsakPakolas
    {
        // Privát láthatóságú (-) mező (adatelrejtés): referencia a megoldandó 0-1 hátizsák
        // problémára. A táblázatos módszerhez kikötés (9.3.3.), hogy a tárgyak súlyai (w_i)
        // egész számok legyenek, így a szabad hely csak 0 és Wmax közötti egész lehet.
        HatizsakProblema problema;

        // Publikus, írható/olvasható ({írható/olvasható}) tulajdonság a kiszámított
        // táblázatcellák (lépések) számának nyilvántartására.
        public int LepesSzam { get; set; }


        // Konstruktor: az objektum példányosításakor kötelezően lefut, eltárolja a probléma
        // referenciáját, és 0 kezdőértékre inicializálja a lépésszámot.
        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
            LepesSzam = 0;
        }

        // Az F táblázat alulról felfelé történő feltöltése (9.3.3., 9.3. egyenlet, 9.6. Algoritmus).
        // Az F[t, h] cella annak az optimális pakolásnak az összértékét tárolja, amely az első t
        // darab tárgyat próbálja elhelyezni h szabad helyen (az f(t, h) függvény értéke).
        public float[,] TablazatFeltoltes()
        {
            // (n + 1) x (Wmax + 1) méretű kétdimenziós tömb (a jegyzetben is kivételesen 0-tól
            // indexelve mindkét dimenzióban, hogy illeszkedjen a 0 <= t <= n, 0 <= h <= Wmax
            // tartományú rekurzív definícióhoz).
            float[,] F = new float[problema.n + 1, problema.Wmax + 1];

            // 1. triviális eset (0. oszlop, h = 0): a tárgyak számától függetlenül, ha nincs
            // szabad hely a zsákban, az optimális pakolás összértéke 0.
            for (int i = 0; i < problema.n + 1; i++)
            {
                F[i, 0] = 0;

            }
            // 2. triviális eset (0. sor, t = 0): a szabad helytől függetlenül, ha nincsenek
            // tárgyaink, az optimális pakolás összértéke szintén 0.
            for (int j = 0; j < problema.Wmax + 1; j++)
            {
                F[0, j] = 0;

            }

            // A táblázat belső celláinak alulról felfelé történő kitöltése soronként (t = 1..n),
            // azon belül oszloponként (h = 1..Wmax). Mivel F[t, h] csak az előző sor (t - 1) és a
            // h-nál nem nagyobb oszlopok adatait használja, a szükséges részeredmények már ismertek.
            for (int t = 1; t <= problema.n; t++)
            {
                for (int h = 1; h <= problema.Wmax; h++)
                {
                    // A 9.3. egyenlet feltétele (C# 0-tól indexelt tömbjei miatt a t. tárgy adatai
                    // a t - 1 indexen találhatók): megvizsgálja, hogy a t. tárgy elfér-e h helyen.
                    if (h >= problema.w[t - 1])
                    {

                        // A t. tárgy befér a zsákba, de nem kötelező berakni: a nélküle elérhető
                        // optimum (F[t - 1, h]) és a vele elérhető optimum (a maradék h - w_t helyre
                        // az első t - 1 tárggyal elérhető optimum + p_t) maximumát választjuk.
                        F[t, h] = Math.Max(F[t - 1, h], F[t - 1, h - problema.w[t - 1]] + problema.p[t - 1]);
                    }
                    else
                    {
                        // Ha h < w_t, a t. tárgy nem fér el a rendelkezésre álló szabad helyen, így
                        // nincs mérlegelési lehetőség: átmásoljuk a felette lévő F[t - 1, h] értéket.
                        F[t, h] = F[t - 1, h];
                    }
                    // Minden belső táblázatcella kiszámítása egy lépésnek számít.
                    LepesSzam++;
                }
            }
            // Visszaadja a feltöltött F táblázatot.
            return F;
        }

        // A 0-1 hátizsák probléma optimális összértékének meghatározása (9.3.3., 9.6. Algoritmus):
        // a táblázat utolsó, F[n, Wmax] cellája tartalmazza az n tárgy Wmax szabad helyen való
        // optimális elrendezésének összértékét (a teljes feladat megoldását).
        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();
            return F[problema.n, problema.Wmax];
        }

        // Egy optimális pakolás visszafejtése a feltöltött F táblázatból (9.3.4., 9.7. Algoritmus –
        // HátizsákDPEredmény): visszaadja az n elemű logikai tömböt (O), amely megmutatja, hogy
        // mely tárgyakat kell a hátizsákba rakni az optimális összérték eléréséhez.
        public bool[] OptimalisMegoldas()
        {
            // A táblázat felépítése, majd az eredményt tároló n elemű logikai tömb létrehozása.
            float[,] F = TablazatFeltoltes();
            bool[] eredmeny = new bool[problema.n];

            // Az O eredménytömb (eredmeny) inicializálása hamis értékekkel.
            for (int i = 0; i < problema.n; i++)
            {
                eredmeny[i] = false;

            }

            // A visszafejtés a táblázat utolsó cellájából (t = n, h = Wmax) indul.
            int t = problema.n;
            int h = problema.Wmax;

            // A ciklus addig fut, amíg t > 0 és h > 0; ha t = 0 vagy h = 0, leáll a visszafejtés.
            while (t > 0 && h > 0)
            {
                // Ha F[t, h] != F[t - 1, h], akkor a t. tárgy nélkül nem érhető el ugyanez az
                // optimális érték, tehát a t. tárgy biztosan része a pakolásnak: igazra állítjuk,
                // és h-t csökkentjük a súlyával (átlépünk az F[t - 1, h - w_t] cellába).
                // Ha egyenlőek, a t. tárgy nélkül is elérhető az érték, így hamis marad (F[t - 1, h]).
                if (F[t, h] != F[t - 1, h])
                {
                    eredmeny[t - 1] = true;
                    h = h - problema.w[t - 1];
                }
                // Minden lépésben eggyel csökkentjük a vizsgált tárgyak számát (t).
                t = t - 1;

            }
            // Visszaadja az optimális pakolást reprezentáló logikai tömböt.
            return eredmeny;
        }




    }
}