using System;
using System.Diagnostics;

// Névtér (moduláris programozás): elkülöníti az itt definiált osztályokat más modulok
// azonos nevű elemeitől, megoldva a névütközések problémáját.
namespace OE.ALGA.Optimalizalas
{
    // 7. heti labor feladat - Tesztek: 07_NyersEroTesztek.cs

    // A 0-1 hátizsák probléma (8.1.2.) modelljét (bemeneteit és segédműveleteit) egy egységbe
    // foglaló (egységbezárás) osztály. A 0-1 hátizsák problémában a tárgyak atomiak: minden
    // tárgyról el kell dönteni, hogy bekerül-e a hátizsákba vagy sem.
    public class HatizsakProblema
    {

        // A 0-1 hátizsák probléma bemenetei (8.1.2.), csak konstruktorban beállítható mezőkben:
        // n: a hátizsákba pakolható tárgyak száma;
        // Wmax: a hátizsák maximális kapacitása (a belepakolható tárgyak maximális összsúlya);
        // w: a tárgyak súlyait tároló egész tömb (w_i);
        // p: a tárgyak értékeit/hasznosságait tároló valós (szám+) tömb (p_i).
        public readonly int n;
        public readonly int Wmax;
        public readonly int[] w;
        public readonly float[] p;

        // Konstruktor: példányosításkor kötelezően lefut, és a bemeneti adatokkal
        // megfelelő kezdőállapotba inicializálja a probléma példányát.
        public HatizsakProblema(int n, int wmax, int[] w, float[] p)
        {
            this.n = n;
            this.Wmax = wmax;
            this.w = w;
            this.p = p;
        }

        // Egy pakolás összsúlyának kiszámítása (8.1.2., 8.2. Algoritmus).
        // A pakolást egy n elemű logikai tömb reprezentálja (igaz: a tárgy bekerült a zsákba,
        // hamis: nem); a metódus összegzi a zsákba helyezett tárgyak súlyát.
        public int OsszSuly(bool[] logika)
        {
            int eredmeny = 0;
            for (int i = 0; i < n; i++)
            {
                if (logika[i])
                {
                    eredmeny += w[i];
                }
            }
            return eredmeny;
        }

        // Egy pakolás összértékének kiszámítása (8.1.2., 8.1. Algoritmus):
        // a logikai tömb alapján összegzi a zsákba helyezett tárgyak értékét/hasznosságát (p_i).
        public float OsszErtek(bool[] logika)
        {
            float eredmeny = 0;
            for (int i = 0; i < n; i++)
            {
                if (logika[i])
                {
                    eredmeny += p[i];
                }
            }
            return eredmeny;
        }

        // Érvényes pakolás vizsgálata (8.1.2.): egy pakolás akkor érvényes, ha megfelel
        // a maximális kapacitás feltételének, azaz összsúlya nem nagyobb, mint Wmax.
        public bool Ervenyes(bool[] logika)
        {

            if (OsszSuly(logika) <= Wmax)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    // A „nyers erő” (teljes kipróbálás / generálj és tesztelj / leszámlálási eljárás)
    // optimalizációs stratégia általános alakja (8.1.1., 8.2., 8.3. Algoritmus).
    // Generikus T típusparamétere a megoldásjelöltek tetszőleges típusát képviseli;
    // a feladat specifikációját külső paramétereken/függvény referenciákon keresztül kapja meg.
    public class NyersEro<T>
    {
        // Az összes lehetséges megoldásjelölt száma: a nyers erő módszer alapkövetelménye,
        // hogy a lehetséges megoldásjelöltek száma véges legyen.
        public readonly int m;
        // Generátor függvény referencia (Generátor: N+ -> T, 2.4.3., 8.2.): a természetes számokhoz
        // hozzárendeli az i. lehetséges megoldásjelöltet (akár futásidőben generálva azt).
        public Func<int, T> generator;

        // Külső jóság/fitnessz függvény referencia (Jóság: T -> R, 8.1.1., 8.2.): minden lehetséges
        // megoldáshoz egy szám értéket rendel (minél nagyobb, annál jobb a megoldás), így az
        // „optimális” fogalma nincs belekódolva magába az algoritmusba.
        public Func<T, float> josag;

        // Írható/olvasható tulajdonság a megvizsgált lépések (iterációk) számának nyilvántartására.
        public int LepesSzam { get; set; }


        // Konstruktor: rögzíti a lehetséges megoldások számát (m), valamint eltárolja a
        // megoldásjelölteket előállító generátor és értékelő jóság függvény referenciákat.
        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        // A nyers erő módszer általános algoritmusa (8.3. Algoritmus – BruteForce):
        // szisztematikusan végigpróbálja mind az m megoldásjelöltet (maximumkiválasztás tétel),
        // így garantáltan megtalál egy optimális megoldást, minimális tárhelyigénnyel (mindig
        // csak két jelöltet, az eddigi legjobb o-t és az aktuális x-et tárolja).
        public T OptimalisMegoldas()
        {
            // Az első megoldásjelölt generálása és beállítása eddigi legjobb (o) megoldásként.
            T o = generator(1);
            // A fennmaradó (m - 1) megoldásjelölt végigpróbálása (2-től m-ig).
            for (int i = 2; i <= m; i++)
            {
                // A következő (i.) megoldásjelölt előállítása.
                T x = generator(i);
                LepesSzam++;
                // Ha az aktuális megoldásjelölt jósága nagyobb az eddigi legjobbnál,
                // akkor innentől ezt tekintjük a legjobb megoldásnak.
                if (josag(x) > josag(o))
                {
                    o = x;
                }
            }
            // Visszaadja az optimális megoldásjelöltet.
            return o;
        }
    }

    // A 0-1 hátizsák probléma megoldása a „nyers erő” stratégiával (8.2., 8.4–8.5. Algoritmus),
    // az általános NyersEro<T> osztály felhasználásával.
    public class NyersEroHatizsakPakolas
    {
        // Referencia a megoldandó 0-1 hátizsák probléma objektumára.
        public HatizsakProblema problema;
        // Kívülről csak olvasható tulajdonság a nyers erő keresés során végrehajtott lépések számára.
        public int LepesSzam { get; private set; }

        // Konstruktor: eltárolja a megoldandó probléma példányának referenciáját.
        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // A lehetséges pakolásokat előállító generátor függvény (8.2., 8.1. táblázat, 8.4. Algoritmus).
        // Az i (1..2^n) sorszámból képzett v = i - 1 (0..2^n - 1) egész szám kettes számrendszerbeli
        // (bináris) alakját vizsgálja: minden bithez egy tárgyat rendel; ha a j. bit 1, a j. tárgy
        // része a pakolásnak (igaz), ha 0, akkor nem (hamis). (i = 1 esetén az üres hátizsákot adja.)
        public bool[] Generator(int i)
        {
            bool[] parkolas = new bool[problema.n];
            int v = i - 1;
            for (int j = 0; j < problema.n; j++)
            {
                parkolas[j] = (v & (1 << j)) != 0;
            }
            return parkolas;
        }



        // Optimális pakolás megkeresése nyers erővel (8.2., 8.5. Algoritmus elve).
        // Garantáltan megtalálja az optimális pakolást, de a 2^n - 1 iteráció miatt futásideje
        // extrém magas (nagyobb n esetén a gyakorlatban nem használható).
        public bool[] OptimalisMegoldas()
        {

            // Mivel mind az n független tárgyról 2 lehetőség (igen/nem) közül döntünk,
            // az összes lehetséges megoldásjelölt száma m = 2^n.
            int m = (int)Math.Pow(2, problema.n);
            // A generikus NyersEro<bool[]> példányosítása a lehetséges pakolások számával (m),
            // valamint a Generator és Josag függvény referenciák átadásával.
            NyersEro<bool[]> o = new NyersEro<bool[]>(m, Generator, Josag);

            // Az összes megoldásjelölt végigpróbálása és az optimális pakolás meghatározása.
            bool[] optPakolas = o.OptimalisMegoldas();


            // A végrehajtott iterációk (lépések) számának átvétele a belső objektumból.
            this.LepesSzam = o.LepesSzam;

            return optPakolas;
        }

        // Egy optimális pakolás összértékének (p_opt, 8.1.2.) meghatározása: ez minden
        // optimális pakolás esetén ugyanannyi (akkor is, ha több optimális pakolás létezik).
        public float OptimalisErtek()
        {
            bool[] optPakolas = OptimalisMegoldas();
            return Josag(optPakolas);
        }

        // A 0-1 hátizsák probléma jóságfüggvénye (8.1.2., 8.2.): érvénytelen pakolás esetén
        // (amikor az összsúly meghaladja Wmax-ot) -1-et ad vissza, hogy az biztosan kizáródjon
        // (még a 0 értékű, biztosan érvényes üres hátizsáknál is rosszabb legyen); érvényes
        // pakolás esetén a pakolás összértéke a jóság.
        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;
            }
            return problema.OsszErtek(pakolas);
        }
    }
}