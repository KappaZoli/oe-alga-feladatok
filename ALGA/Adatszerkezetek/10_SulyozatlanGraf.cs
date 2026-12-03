using OE.ALGA.Paradigmak;
using System;

// Névtér (moduláris programozás): a névütközések problémájának megoldására szolgál.
namespace OE.ALGA.Adatszerkezetek
{
    // 10. heti labor feladat - Tesztek: 10_SulyozatlanGrafTesztek.cs

    // A g = Gráf<V, E> absztrakt adatszerkezet éleit (E) reprezentáló osztály (12.1.2., 12.2.2.).
    // Gráfoknál a csúcsok (V) egész szám azonosítók, az élek (E) pedig csúcspárok (saját osztályként
    // megvalósítva). A csúcsmátrixos gráf valójában nem tárol E típusú adatokat, ezt csak paraméterként
    // és visszatérési értékként használja. Az IComparable<EgeszGrafEl> az összehasonlíthatóságot
    // biztosítja a FaHalmaz<EgeszGrafEl> számára.
    public class EgeszGrafEl : GrafEl<int>, IComparable<EgeszGrafEl>
    {
        // Konstruktor: az él példányosításakor kötelezően lefut, és beállítja
        // az él kiinduló (Honnan) és cél (Hova) csúcsának egész azonosítóját.
        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        // Írható/olvasható tulajdonság az él kiinduló csúcsának tárolására.
        public int Honnan { get; set; }

        // Írható/olvasható tulajdonság az él célcsúcsának tárolására.
        public int Hova { get; set; }

        // Az IComparable interfész összehasonlító műveletének megvalósítása (a felelősség
        // delegálása magára az objektumra). A virtual jelölés miatt leszármazott osztályokban
        // (pl. súlyozott élnél) felülírható (metódus felülírás).
        public virtual int CompareTo(EgeszGrafEl obj)
        {
            // Ellenőrzi, hogy a kapott referencia nem ø (null) és valóban EgeszGrafEl típusú.
            if ((obj != null && obj is EgeszGrafEl b))
            {
                // Elsőként a kiinduló csúcsok, egyezés esetén a célcsúcsok alapján határozza meg a sorrendet.
                if (Honnan != b.Honnan)
                    return Honnan.CompareTo(b.Honnan);
                else
                    return Hova.CompareTo(b.Hova);
            }
            else
                // Nem összehasonlítható vagy üres paraméter esetén hibát jelez kivétellel.
                throw new InvalidOperationException();
        }

        // Metódus felülírás (overriding): az ősosztálytól örökölt egyenlőségvizsgálat új
        // implementációja. Az összetett típusoknál leírt elvhez hasonlóan két él akkor egyenlő,
        // ha mindkét adattagjuk (Honnan és Hova) külön-külön is egyenlő.
        public override bool Equals(object obj)
        {
            if (obj is EgeszGrafEl b)
                return Honnan == b.Honnan && Hova == b.Hova;
            return false;
        }

    }




    // Irányított, súlyozatlan gráf (SúlyozatlanGráf<V, E>) csúcsmátrixos megvalósítása (12.2.2.).
    // Akkor alkalmazható, ha a csúcsok számát (|V|) fixnek tekintjük, és két csúcs között legfeljebb
    // egy él lehet. Tárhelye mindig |V|^2 (kevés él esetén sok felesleges helyet foglal); sebesség
    // szempontjából az élek meglétének vizsgálata gyors (1 lépés), a szomszédok lekérdezése lassabb (|V| lépés).
    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        // Privát mező a gráf csúcsainak fix számának (|V|) tárolására; a csúcsokról ezen felül
        // nem tárolunk tartalmi információt, csak a közöttük lévő kapcsolatokat (éleket).
        int n;

        // Privát kétdimenziós logikai tömb (csúcsmátrix, 12.2.2.): sorainak és oszlopainak száma |V|.
        // Az M[i, j] logikai érték határozza meg, hogy az i. csúcsból vezet-e él a j. csúcsba.
        bool[,] M;

        // Konstruktor: rögzíti a csúcsok számát és dinamikusan létrehozza az n x n méretű
        // logikai csúcsmátrixot (kezdetben minden eleme hamis, azaz nincs él a gráfban).
        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            M = new bool[n, n];
        }

        // A Gráf interfész csak olvasható ({olvasható}) CsúcsokSzáma tulajdonsága:
        // visszaadja a gráf csúcsainak számát (|V|).
        public int CsucsokSzama { get { return n; } }

        // A Gráf interfész csak olvasható ÉlekSzáma tulajdonsága (számított tulajdonság):
        // nem mezőben tárolja az élek számát, hanem lekérdezéskor számítja ki a privát segédmetódussal.
        public int ElekSzama { get { return ElekSz(); } }

        // Privát láthatóságú (csak az osztály számára elérhető, az egységbezárást segítő)
        // segédmetódus: végigjárja az M csúcsmátrix minden celláját, és megszámolja az igaz elemeket.
        private int ElekSz()
        {
            int eredmeny = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (M[i, j]) eredmeny++;
                }
            }
            return eredmeny;
        }

        // A Gráf interfész Csúcsok : Halmaz<V> tulajdonsága (12.2.2.):
        // mivel magukról a csúcsokról nem tárolunk információt, egy halmazban visszaadja
        // a csúcsazonosítókat (a jegyzetben 1..|V|, C# 0-tól indexelése miatt 0..n-1).
        public Halmaz<int> Csucsok
        {
            get
            {
                // Polimorfizmus interfészen keresztül: Halmaz<int> referencia FaHalmaz<int> objektumra.
                Halmaz<int> eredmeny = new FaHalmaz<int>();

                for (int i = 0; i < n; i++)
                {
                    ;
                    eredmeny.Beszur(i);
                }
                return eredmeny;
            }
        }

        // A Gráf interfész Élek : Halmaz<E> tulajdonsága (12.2.2.):
        // két egymásba ágyazott ciklussal átnézi az M mátrix minden elemét, és összegyűjti
        // azokat az (i, j) párokat (EgeszGrafEl objektumokat), ahol M[i, j] értéke igaz.
        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                Halmaz<EgeszGrafEl> eredmeny = new FaHalmaz<EgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            eredmeny.Beszur(new EgeszGrafEl(i, j));
                        }
                    }
                }

                return eredmeny;
            }
        }

        // A Gráf interfész Szomszédai(csúcs : V) : Halmaz<V> művelete (12.2.2.):
        // csúcsmátrixnál erőforrás-igényesebb (|V| lépéses) művelet: végignézi a csúcs-hoz tartozó
        // sort az M mátrixban, és kiválogatja azokat az oszlopokat, amelyeknél a mátrix értéke igaz.
        public Halmaz<int> Szomszedai(int csucs)
        {
            Halmaz<int> eredmeny = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (M[csucs, i])
                    eredmeny.Beszur(i);
            }
            return eredmeny;
        }

        // A SúlyozatlanGráf interfész ÚjÉl(honnan : V, hova : V) művelete (12.2.2.):
        // egy él felvétele az M[honnan, hova] mátrixelem igazra állítását jelenti.
        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        // A Gráf interfész VezetÉl(honnan : V, hova : V) : logikai művelete (12.2.2.):
        // a csúcsmátrix legnagyobb sebességbeli előnye: egyetlen lépésben ellenőrzi
        // az M[honnan, hova] cellát, hogy vezet-e él a honnan csúcsból a hova csúcsba.
        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];
        }
    }


    // Gráfbejárási algoritmusok (12.3.): mivel a bejárások csak a gráf publikus interfész-műveleteit
    // használják, külső műveletekként valósítjuk meg őket. A listával és fával ellentétben a gráfnak
    // nincs kitüntetett kezdőpontja, így a bejárás bármelyik csúcsból indítható, és csak az abból
    // elérhető csúcsokat (egy összefüggő komponenst) dolgozza fel.
    public class GrafBejarasok
    {
        // Gráf szélességi bejárása (12.3.1., 12.1. algoritmus).
        // Alapelve: először a kiindulóponthoz legközelebbi csúcsokat dolgozza fel (1, majd 2, ... élnyi
        // távolságra lévőket, egy hullám terjedéséhez hasonlóan). A where V : IComparable<V> megszorítás
        // a belső FaHalmaz<V> használatához szükséges.
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> G, V start, Action<V> muvelet) where V : IComparable<V>
        {
            // S (Sor<V>): a már elért, de még feldolgozásra váró csúcsokat tárolja (FIFO);
            // működése garantálja, hogy mindig az egyik legközelebbi csúcsot veszi ki először.
            // Első lépésként elhelyezi benne a start kiinduló csúcsot.
            Sor<V> S = new LancoltSor<V>();
            S.Sorba(start);
            // F (Halmaz<V>): a már „elért” (feldolgozott vagy sorban várakozó) elemek halmaza;
            // megakadályozza egy csúcs többszöri feldolgozását és a végtelen ciklust.
            Halmaz<V> F = new FaHalmaz<V>();
            F.Beszur(start);
            // A ciklus addig fut, amíg van feldolgozásra váró csúcs a sorban (S != ø).
            // Üres sor esetén nincs több elérhető, még fel nem dolgozott csúcs.
            while (!S.Ures)
            {
                // Kiveszi a sorból a soron következő (legközelebbi) k csúcsot, majd elvégzi rajta
                // a paraméterként kapott feldolgozási műveletet (minden elért csúcsra pontosan egyszer).
                V k = S.Sorbol();
                muvelet(k);

                // Megvizsgálja a k csúcs minden x szomszédját a G.Szomszédai(k) halmaz bejárásával.
                G.Szomszedai(k).Bejar(x =>
                {
                    // Ha az x szomszédot még nem értük el (x ∉ F), nem lép rá azonnal, hanem
                    // elhelyezi az S sorban későbbi feldolgozásra, és rögzíti az F halmazban is.
                    if (!F.Eleme(x))
                    {
                        S.Sorba(x);
                        F.Beszur(x);
                    }
                });
            }


            // Visszatérési értéke a start csúcsból elérhető (bejárt) csúcsok F halmaza.
            return F;

        }


        // Gráf mélységi bejárásának rekurzív eljárása (12.3.2., 12.2. algoritmus).
        // Alapelve: elindul egy úton, és addig halad előre a szomszédokon, amíg zsákutcába nem jut;
        // ekkor visszalép egy szintet és másik feldolgozatlan szomszédot keres (hasonlóan a visszalépéses
        // kereséshez). A bejárt út tárolásához szükséges vermet itt a rekurzió valósítja meg.
        public static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet) where V : IComparable<V>
        {
            // Eltárolja az aktuálisan vizsgált k csúcsot a rekurziós szintek között megosztott
            // F halmazban (már elért csúcsok), majd elvégzi rajta a feldolgozási műveletet.
            F.Beszur(k);
            muvelet(k);

            // Megvizsgálja k szomszédait: amelyik x szomszéd még nincs benne F-ben (még nem dolgoztuk fel),
            // azt a szélességi bejárással ellentétben nem sorba teszi, hanem rekurzívan azonnal átlép rá.
            g.Szomszedai(k).Bejar(x =>
            {
                if (!F.Eleme(x))
                {
                    MelysegiBejarasRekurzio(g, x, F, muvelet);
                }
            });

        }

        // A mélységi bejárás indító függvénye (12.3.2., 12.2. algoritmus):
        // inicializálja a kezdetben üres F halmazt, elindítja a rekurziót a start csúcsból,
        // majd visszaadja a bejárás során elért csúcsok halmazát (egy összefüggő komponenst).
        public static Halmaz<V> MelysegiBejaras<V, E>(Graf<V, E> G, V start, Action<V> muvelet) where V : IComparable<V>
        {
            Halmaz<V> F = new FaHalmaz<V>();
            MelysegiBejarasRekurzio(G, start, F, muvelet);
            return F;
        }




    }
}