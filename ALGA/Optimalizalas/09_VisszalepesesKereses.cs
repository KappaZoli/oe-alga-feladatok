using System;
using System.Linq;
using OE.ALGA.Optimalizalas;

// Névtér (moduláris programozás, 1.3.5.): elkülöníti az osztályokat más modulok azonos nevű elemeitől.
namespace OE.ALGA.Optimalizalas
{
    // Optimális megoldást visszaadó visszalépéses keresés általános alakja (10.1.2., 10.2.1., 10.10. Algoritmus).
    // Generikus osztály T típusparaméterrel: a lehetséges részmegoldások tetszőleges T típusúak lehetnek.
    // A módszer akkor hatékony, ha a feladat több részfeladatból áll, és már a részmegoldások egy részéből
    // is eldönthető, hogy az adott úton biztosan nem érhető el jó teljes megoldás (10.1.1.).
    public class VisszalepesesOptimalizacio<T>
    {
        // A megoldandó részfeladatok (szintek) száma.
        public int n;
        // M[szint]: a szint-edik részfeladatnál rendelkezésre álló lehetséges részmegoldások száma (M_szint).
        public int[] M;
        // R[szint, i]: a szint-edik részfeladat i. lehetséges részmegoldása (R_{szint,i}, kétdimenziós tömb).
        public T[,] R;
        // ft(szint, r) függvény referencia (függvény<egész, T -> logikai>): önmagában vizsgálja,
        // hogy a többi megoldástól függetlenül a szint-edik részfeladatra lehetséges megoldás-e az r.
        public Func<int, T, bool> ft;
        // fk(szint, r, E) függvény referencia (összetett kizárási feltétel, 10.1.2.): azt vizsgálja,
        // hogy az előző szinteken választott E részmegoldások ismeretében választható-e az r részmegoldás.
        public Func<int, T, T[], bool> fk;
        // Jóság(E) külső függvény referencia (8.1.1., 10.2.1.): minden teljes megoldáshoz egy számot rendel,
        // amely annál nagyobb, minél jobbnak tekintjük az adott megoldást.
        public Func<T[], float> josag;

        // Kívülről csak olvasható, de az osztály és leszármazottai számára (védett / # láthatóság, 1.4.3.)
        // írható tulajdonság a keresés során megtett lépések számának nyilvántartására.
        public int LepesSzam { get; protected set; }
        public T[] legjobbMegoldas;
        public float legjobbErtek;
        public T[] E; // aktuális megoldás

        // Konstruktor: az objektum példányosításakor inicializálja a visszalépéses optimalizálás
        // bemeneteit (részfeladatok száma, lehetséges részmegoldások) és a keresési/jósági függvény referenciákat.
        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        // Az optimális megoldást kereső visszalépéses keresés belépési pontja:
        // létrehozza az alapállapotú változókat (van: találtunk-e már teljes megoldást,
        // E: aktuális részmegoldások vektora, O: az eddig talált legjobb optimális eredmény),
        // majd elindítja a rekurziót a legelső (C# 0-tól indexelése miatt 0., a jegyzetben 1.) szintről.
        public T[] OptimalisMegoldas()
        {
            bool van = false;
            T[] E = new T[n];
            T[] O = new T[n];
            Backtrack(0, E, ref van, O);
            return O;
        }

        // A rekurzív visszalépéses optimalizáló eljárás (10.2.1., 10.10. Algoritmus).
        // A virtual jelölés lehetővé teszi a leszármazott osztályban való felülírást (metódus felülírás, 1.4.4.).
        // A ref bool van címszerinti paraméterátadás, a tömbök (E, O) pedig C#-ban dinamikus tömbként
        // referenciával adódnak át, így a módosítások minden rekurziós szinten érvényesülnek (1.3.4., 4.1.3.).
        public virtual void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            // A lokális i változó vizsgálja végig az aktuális szint lehetséges részmegoldásait.
            int i = -1;
            // Az optimalizáló változatban (10.10. algoritmus) nincs ¬van feltétel a ciklusban, mert
            // az első teljes megoldás megtalálása után nem áll le a keresés, hanem tovább vizsgálja
            // a többi lehetőséget is a legjobb megoldás megtalálásához.
            while (i < M[szint] - 1)
            {
                LepesSzam++;
                i++;
                // 1. ellenőrzés (ft): az R[szint, i] részmegoldás önmagában elfogadható-e ezen a szinten?
                if (ft(szint, R[szint, i]))
                {
                    // 2. ellenőrzés (fk): az előző szintek részmegoldásai (E) nem zárják-e ki ezt a választást?
                    if (fk(szint, R[szint, i], E))
                    {
                        // Mindkét feltétel teljesült: rögzíti a részmegoldást az E vektor aktuális szintjén.
                        E[szint] = R[szint, i];
                        // Ellenőrzi, hogy az utolsó szinten jár-e (C# 0-tól indexelésénél n - 1, a jegyzetben n).
                        if (szint == n - 1)
                        {
                            // Teljes megoldást talált (10.10. algoritmus 9-12. sor): ha ez az első megoldás (!van),
                            // vagy jósága nagyobb az eddig talált legjobb O megoldásénál, felülírja O tartalmát E-vel.
                            // (C#-ban az Array.Copy azért kell, mert az O = E csak a tömb referenciáját másolná, 4.1.3.)
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, E.Length);

                            }
                            // Rögzíti, hogy már találtunk legalább egy teljes megoldást.
                            van = true;
                        }
                        else
                        {

                            // Még nem oldottuk meg az összes részfeladatot: rekurzív hívással továbblép
                            // a következő (szint + 1) részfeladatra. Ha azon a szinten nem jut eredményre,
                            // visszatér ide (visszalépés) és a ciklus a következő részmegoldással próbálkozik.
                            Backtrack(szint + 1, E, ref van, O);
                        }
                    }
                }

            }

        }
    }

    // A 0-1 hátizsák probléma megoldása visszalépéses kereséssel (10.1.3., 10.2.2.).
    // A jegyzet osztályozása (10.2. ábra) szerint ez „összetett feltételű, logikai” feladat:
    // n részfeladat van (minden tárgyról egy igaz/hamis döntés), és az elfogadhatóságot
    // az eddig választott tárgyak összsúlya határozza meg.
    public class VisszalepesesHatizsakPakolas
    {
        // Védett (# láthatóságú) mező: csak az osztály és leszármazottai számára érhető el (1.4.3.).
        protected HatizsakProblema problema;
        // Kívülről csak olvasható, leszármazottakból is írható lépésszám tulajdonság.
        public int LepesSzam { get; protected set; }

        // Konstruktor: eltárolja a megoldandó 0-1 hátizsák probléma objektum referenciáját.
        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // A 0-1 hátizsák probléma visszavezetése az általános VisszalepesesOptimalizacio<bool>
        // algoritmusra (a virtual jelölés miatt leszármazott osztályban felülírható).
        public virtual bool[] OptimalisMegoldas()
        {
            // Minden szinten (mind az n tárgynál) M[i] = 2 lehetséges logikai részmegoldás van:
            // R[i, 0] = true (berakjuk a tárgyat), R[i, 1] = false (nem rakjuk be).
            // A jegyzet (10.2.2., 254. o. megjegyzés) kiemeli az igaz -> hamis sorrend fontosságát:
            // így egy szintről való visszalépéskor E[szint] értéke mindig hamis marad, ezért a visszalépés
            // után a későbbi szintek elemei nem torzítják az OsszSuly és OsszErtek számítását.
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                for (int j = 0; j < 2; j++)
                {
                    R[i, j] = (j == 0);
                }
            }
            // A generikus visszalépéses optimalizáló példányosítása T = bool típusparaméterrel
            // és névtelen λ-kifejezésekkel (2.4.4.) az ft, fk és jóság függvények megadására:
            // - ft: azonosan igaz, mert minden tárgy berakható és el is hagyható (10.1.3.);
            // - fk: összetett kizárási feltétel – az összsúly a vizsgált döntéssel együtt sem haladhatja meg Wmax-ot;
            // - jóság: a pakolás összértéke (OsszErtek).
            VisszalepesesOptimalizacio<bool> optimalizacio = new VisszalepesesOptimalizacio<bool>(
                problema.n,
                M,
                R,
                (szint, r) => true,
                (szint, r, E) =>
                {
                    float sum = problema.OsszSuly(E);
                    if (r)
                    {
                        sum += problema.w[szint];
                    }
                    return sum <= problema.Wmax;
                },
                r => problema.OsszErtek(r));
            // A keresés elindítása, a lépésszám átvétele és az optimális pakolás visszaadása.
            bool[] O = optimalizacio.OptimalisMegoldas();
            LepesSzam = optimalizacio.LepesSzam;
            return O;
        }

        // Meghatározza az optimális pakolást, majd visszaadja annak összértékét.
        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    // A „szétválasztás és korlátozás” (branch and bound) technika általános optimalizáló megvalósítása
    // (10.3.1., 10.3.3., 10.13. Algoritmus). Örökléssel kiterjeszti a VisszalepesesOptimalizacio<T>
    // osztályt: a továbblépés előtt felső becsléssel kiszűri (levágja) azokat az ágakat is, amelyek
    // ugyan teljes megoldáshoz vezethetnének, de biztosan nem lesznek jobbak az eddigi optimumnál.
    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        // Privát, csak konstruktorban beállítható korlátozó függvény referencia: fb(szint, E).
        // Felső becslést ad arra, hogy az E-ben már rögzített (aktuális szintig tartó) részmegoldások
        // mellett a maradék részfeladatok megoldásával mennyivel tud növekedni a jósági érték (10.3.3.).
        readonly Func<int, T[], float> fb;

        // Konstruktor: meghívja az ősosztály konstruktorát a közös mezők inicializálásához,
        // és eltárolja az új fb korlátozó függvény referenciát.
        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<int, T[], float> fb, Func<T[], float> josag)
            : base(n, m, r, ft, fk, josag)
        {
            this.fb = fb;
        }

        // Metódus felülírás (overriding, 1.4.4.): az ősosztály Backtrack műveletének kiegészítése
        // a korlátozó (bound) feltétellel (10.13. Algoritmus – VisszalépésesBnB).
        public override void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = -1;
            while (i < M[szint] - 1)
            {
                LepesSzam++;
                i++;
                if (ft(szint, R[szint, i]))
                {
                    if (fk(szint, R[szint, i], E))
                    {

                        // Az E tömb a korlátozó fb hívásakor már tartalmazza az aktuális szint döntését is (10.3.2.).
                        E[szint] = R[szint, i];
                        if (szint == n - 1)
                        {
                            // Utolsó szinten teljes megoldást talált: ha ez az első vagy jobb az eddigi O-nál,
                            // frissíti az optimális megoldást.
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, E.Length);

                            }
                            van = true;

                        }
                        else
                        {
                            // Korlátozás (10.13. Algoritmus 14. sor): csak akkor lép tovább rekurzívan
                            // a következő szintre, ha az eddig elért jóság + a maradék szinteken elérhető
                            // növekmény felső becslése (fb) nagyobb az eddigi legjobb O megoldás jóságánál.
                            // Ellenkező esetben levágja ezt az ágat, mert biztosan nem vezet jobb megoldáshoz.
                            if (josag(E) + fb(szint, E) > josag(O))
                            {
                                Backtrack(szint + 1, E, ref van, O);

                            }
                        }
                    }
                }

            }

        }
    }

    // A 0-1 hátizsák probléma megoldása „szétválasztás és korlátozás” technikával (10.3.4., 10.14. Algoritmus).
    // Örökléssel specializálja a VisszalepesesHatizsakPakolas osztályt, felülírva az OptimalisMegoldas műveletet.
    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        // Konstruktor: átadja a probléma objektumot az ősosztály konstruktorának.
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {

        }

        // Metódus felülírás (overriding): a visszalépéses megoldást kiegészíti a hátizsák problémára
        // megadott felső becslő (fb) korlátozó függvénnyel, hogy kiszűrje a jobb eredményt nem ígérő ágakat.
        public override bool[] OptimalisMegoldas()
        {

            // A részfeladatok lehetséges logikai részmegoldásainak (igaz, majd hamis) beállítása.
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                for (int j = 0; j < 2; j++)
                {
                    R[i, j] = (j == 0);
                }
            }
            // A SzetvalasztasEsKorlatozasOptimalizacio<bool> példányosítása az ft, fk, fb és jóság
            // névtelen λ-kifejezésekkel.
            SzetvalasztasEsKorlatozasOptimalizacio<bool> optimalizacio = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(
                problema.n,
                M,
                R,
                (szint, r) => true,
                (szint, r, E) =>
                {
                    float sum = problema.OsszSuly(E);
                    if (r)
                    {
                        sum += problema.w[szint];
                    }
                    return sum <= problema.Wmax;
                },
                // Korlátozó függvény (fb, 10.3.4., 10.14. Algoritmus): a precízebb felső becslés, amely
                // figyelembe veszi a maradék szabad helyet is – végignézi a hátralévő tárgyakat, és minden
                // olyan tárgy értékét (p[i]) összeadja, amely önmagában még befér a zsákba (OsszSuly(E) + w[i] <= Wmax).
                // (Megjegyzés a jegyzet 10.14. algoritmusának 6. sorához képest, a kód módosítása nélkül:
                // ott a ciklus a hátralévő, szint + 1-től kezdődő tárgyakon fut, itt i = szint-től indul.)
                (szint, E) =>
                {
                    float bena = 0;
                    for (int i = szint; i < problema.n; i++)
                    {
                        if (problema.OsszSuly(E) + problema.w[i] <= problema.Wmax)
                        {
                            bena += problema.p[i];
                        }
                    }
                    return bena;
                },
                r => problema.OsszErtek(r));
            // A keresés futtatása, a lépésszám átvétele és az optimális pakolás visszaadása.
            bool[] O = optimalizacio.OptimalisMegoldas();
            LepesSzam = optimalizacio.LepesSzam;
            return O;
        }




    }
}