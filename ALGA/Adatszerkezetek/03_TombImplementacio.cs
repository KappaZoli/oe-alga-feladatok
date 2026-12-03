using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;

// Névtér (moduláris programozás): a névütközések elkerülésére szolgál.
namespace OE.ALGA.Adatszerkezetek
{

    internal class Program
    {
        static void Main()
        {

        }
    }
    // 3. heti labor feladat - Tesztek: 03_TombImplementacioTesztek.cs

    // Szekvenciális (tömb alapú) fizikai megvalósítás a Verem<T> absztrakt adattípus (interfész)
    // előírásaira. A jegyzet szerint a verem LIFO (last-in first-out) elvű: a kivétel során
    // mindig a legutoljára berakott elemet kapjuk vissza, a közbülső elemekhez nem férhetünk hozzá.
    public class TombVerem<T> : Verem<T> //Verem: FILO (First In Last Out) elv alapján tárolja az elemeket, az utolsóként betett elem kerül ki először. mint egy stóc papír
    {

        // A verem értékeit szekvenciálisan tároló tömb (C#-ban dinamikus tömb referencia).
        public T[] E; //maga az Verem

        // A veremben aktuálisan eltárolt elemek száma; minden behelyezéskor nő, kivételkor csökken.
        public int n; //verembe lévő elemek száma

        // A Verem interfész csak olvasható Üres tulajdonsága: akkor igaz, ha n értéke 0,
        // egyébként hamis.
        public bool Ures { get { return n == 0; } }

        // Konstruktor (a jegyzetben Létrehoz(méret) művelet): létrehozza a megadott maximális
        // méretű dinamikus E tömböt, és 0-ra állítja az n elemszámot (még nincs elem a veremben).
        // C#-ban az automatikus szemétgyűjtő miatt a jegyzetben szereplő Felszabadít() művelet elhagyható.
        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        // A Felső() művelet: visszaadja a legutoljára berakott elemet anélkül, hogy megváltoztatná
        // az n értékét (nem törli a veremből). A 0-tól való indexelés miatt az utolsó elem az E[n - 1]
        // helyen áll (a jegyzet specifikációja üres verem esetén "Nincs elem" hibát is előír).
        public T Felso()
        {
            return E[n - 1];
        }

        // A Verembe(érték) (push) művelet: új elemet helyez a verembe.
        public void Verembe(T ertek)
        {
            // Ellenőrzi, hogy elfér-e még az új elem a tömb fix maximális méretében.
            if (n < E.Length)
            {
                // 0-tól való indexelés mellett az n éppen a következő üres helyre mutat;
                // ide kerül az új érték, majd eggyel növeljük az elemszámot.
                E[n] = ertek;
                n++;
            }
            else
            {
                // Ha a verem megtelt, "Nincs hely" hibát jelez kivétel eldobásával,
                // és nem helyezi el az értéket.
                throw new NincsHelyKivetel();

            }

        }

        // A Veremből() (pop) művelet: kiveszi és visszaadja a legutoljára berakott elemet.
        public T Verembol()
        {
            // Ellenőrzi, hogy van-e elem a veremben; ha nincs, "Nincs elem" hibát jelez.
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                // Csökkenti az n értékét, majd visszaadja az utolsó elemet.
                // Az érték fizikailag a tömbben marad, de az n csökkentésével jelezzük,
                // hogy már nem része a veremnek.
                n--;
                return E[n];
            }
        }
    }

    // Szekvenciális (tömb alapú) megvalósítás a Sor<T> absztrakt adattípusra (interfészre).
    // A sor FIFO (first-in first-out) elvű: a kiolvasás a berakás sorrendjében történik,
    // a közbülső elemek közvetlenül nem érhetők el. Fix maximális méretű.
    public class TombSor<T> : Sor<T> //Sor: olyan sorrendbe tartja az elemeket, ahogy bekerültek, FIFO (First In First Out) elv alapján és kiolvassa őket. Az elsőként betett elem kerül ki először.
    {
        // A sor elemeit tároló dinamikus tömb.
        public T[] E;  //maga a sor
        // A sorban lévő elemek aktuális száma: erre azért van szükség, mert a körbefutó indexelés
        // miatt az e == u állapot üres és teljesen teli sort is jelenthetne (n == 0: üres, n == E.Length: tele).
        public int n; //sorba lévő elemek aktuális száma
        // Az utoljára elhelyezett (beszúrt) elem indexe.
        public int u; //utolso elem indexe

        // A legutóbb kiolvasott elem indexe (a legkorábban elhelyezett, még sorban lévő elem előtt áll).
        public int e; //elso elem indexe
        // A Sor interfész csak olvasható Üres tulajdonsága: igaz, ha nincs elem a sorban (n == 0).
        public bool Ures { get { return n == 0; } }


        // Konstruktor (Létrehoz(méret)): létrehozza a megadott maximális méretű E tömböt,
        // és 0-ra állítja az elemszámot (n), valamint a két indexváltozót (e, u).
        public TombSor(int meret)
        {
            E = new T[meret];
            n = 0;
            e = 0;
            u = 0;
        }

        // A Sorba(érték) (enqueue) művelet: új elemet helyez a sor végére.
        public void Sorba(T ertek)
        {
            // Ellenőrzi, hogy van-e még szabad hely a tömbben.
            if (n < E.Length)
            {
                // Növeli a sorban lévő elemek számát.
                n++;
                // Körbefutó léptetés maradékos osztással (C# 0-tól való indexeléshez igazítva;
                // a jegyzet 1-től indexelt képlete: (u mod E.méret) + 1): ha az u túlcímezné a tömböt,
                // visszalép az elejére.
                u = (u + 1) % E.Length;
                // Az új érték eltárolása a léptetett u pozíción.
                E[u] = ertek;


            }
            else
            {
                // Ha a sor megtelt, "Nincs hely" hibát jelez kivétel eldobásával.
                throw new NincsHelyKivetel();

            }
        }

        // A Sorból() (dequeue) művelet: kiveszi és visszaadja a legrégebben berakott, még sorban lévő elemet.
        public T Sorbol()
        {
            // Ellenőrzi, hogy van-e elem a sorban.
            if (n > 0)
            {
                // Csökkenti az elemszámot.
                n--;
                // Az e index körbefutó növelése maradékos osztással a következő kiolvasandó elemre.
                e = (e + 1) % E.Length;
                // Visszaadja a kivett elemet (az érték a tömbben marad, de már nem része a sornak).
                return E[e];

            }
            else
            {
                // Üres sor esetén "Nincs elem" hibát jelez.
                throw new NincsElemKivetel();

            }
        }

        // Az Első() (first) művelet: visszaadja a legrégebben behelyezett elemet annak kivétele nélkül.
        public T Elso()
        {

            // Ellenőrzi, hogy van-e elem a sorban.
            if (n > 0)
            {

                // A Sorból művelettel megegyező indexről olvas, de nem módosítja sem az e, sem az n mezőt.
                return E[(e + 1) % E.Length];
            }
            else
            {
                // Üres sor esetén "Nincs elem" hibát jelez.
                throw new NincsElemKivetel();
            }
        }
    }

    // Szekvenciális (tömb alapú) megvalósítás a Lista<T> absztrakt adattípusra, kiegészítve
    // az IEnumerable<T> (IBejárható<T>) interfésszel. A lista sorrendet megőrző, indexelhető,
    // változó méretű tároló, amelyben egy elem többször is szerepelhet.
    public class TombLista<T> : Lista<T>, IEnumerable<T> //Lista: olyan adatszerkezet, amely lehetővé teszi az elemek dinamikus tárolását és kezelését. Az elemeket sorban tárolja, és lehetővé teszi az elemek hozzáadását, eltávolítását és elérését.
    {
        // Az elemeket tároló belső tömb (alapértelmezett 5-ös induló kapacitással);
        // betelés esetén a lista használója számára láthatatlanul új, nagyobb tömböt kap.
        public T[] E = new T[5];
        // A listában aktuálisan lévő elemek darabszáma, kezdetben 0.
        public int n = 0;

        // Csak az osztályon belülről írható, kívülről olvasható logikai tulajdonság.
        public bool Ures { get; private set; }



        // A Lista interfész csak olvasható Elemszám tulajdonsága: visszaadja az n értékét.
        public int Elemszam { get { return n; } }

        // Konstruktor (Létrehoz): az E és n mezők alapértelmezett inicializálása mellett fut le.
        public TombLista()
        {

        }


        // A Kiolvas(index) művelet: mivel a listabeli index megegyezik a tömbbeli pozícióval,
        // közvetlen eléréssel visszaadja az index. helyen lévő elemet (a jegyzet túlcímzés esetén
        // "Hibás index" hiba jelzését írja elő).
        public T Kiolvas(int index)
        {
            return E[index];
        }

        // A Módosít(index, érték) művelet: közvetlen eléréssel felülírja az index. helyen lévő
        // elem értékét (a jegyzet itt is előírja a túlcímzés ellenőrzését "Hibás index" hibával).
        public void Modosit(int index, T ertek)
        {
            E[index] = ertek;
        }

        // A Hozzáfűz(érték) művelet: az új elemet a lista végére veszi fel, eggyel növelve a méretet.
        // (A jegyzetben kódduplikáció elkerülése végett a Beszúr-ra van visszavezetve, itt önállóan szerepel.)
        public void Hozzafuz(T ertek)
        {
            // Ellenőrzi, hogy megtelt-e a belső tömb.
            if (n >= E.Length)
            {
                // A MéretNövel() elve: mivel egy tömb mérete létrehozás után nem változtatható,
                // egy dupla akkora új tömböt hoz létre, átmásolja bele a meglévő n elemet,
                // majd az E referenciát az új tömbre állítja (a régi tömböt C#-ban a szemétgyűjtő szabadítja fel).
                T[] ujE = new T[E.Length * 2];
                for (int i = 0; i < n; i++)
                {
                    ujE[i] = E[i];
                }
                E = ujE;

            }

            // Elhelyezi az új értéket a lista végén lévő szabad pozícióra, és növeli az elemszámot.
            E[n] = ertek;
            n++;


        }


        // A Beszúr(index, érték) művelet: az új értéket a megadott indexű helyre szúrja be.
        public void Beszur(int index, T ertek)
        {
            // Ellenőrzi, hogy az index érvényes-e (0-tól indexelve legfeljebb n lehet, ami a végére beszúrás;
            // a jegyzet 1-től indexelt változatában index <= n + 1).
            if (index <= n && index >= 0)
            {
                // Ha a tömb megtelt, elvégzi a kapacitás duplázását (MéretNövel) a meglévő elemek átmásolásával.
                if (E.Length <= n)
                {
                    T[] ujE = new T[E.Length * 2];
                    for (int i = 0; i < n; i++)
                    {
                        ujE[i] = E[i];
                    }
                    E = ujE;

                }
                // Eggyel növeli a listában lévő elemek számát.
                n++;
                // Ha nem a lista végére szúrunk be, helyet kell csinálni az új elemnek:
                // hátulról előrefelé haladva eggyel hátrébb másolja az index-től kezdődő elemeket,
                // így nem írja felül a még nem másolt adatokat.
                for (int i = n - 1; i > index; i--)
                {
                    E[i] = E[i - 1];
                }
                // Az új érték elhelyezése a megadott indexű pozíción.
                E[index] = ertek;
            }
            else
            {
                // Érvénytelen index esetén "Hibás index" hibát jelez kivétel eldobásával.
                throw new HibasIndexKivetel();
            }
        }

        // A Töröl(érték) művelet: megkeresi és eltávolítja a paraméterként kapott érték
        // minden előfordulását a listából (a tömb kapacitását törléskor nem csökkentjük).
        public void Torol(T ertek)
        {
            // A ciklus futása közben megtalált törlendő elemek számát tároló segédváltozó.
            int db = 0;
            // Egyetlen ciklussal végignézi a tömb tárolt elemeit az elsőtől az utolsóig.
            for (int i = 0; i < n; i++)
            {
                // Egyenlőség vizsgálata: ha az aktuális elem törlendő, csak növeli a db számlálót.
                if (object.Equals(E[i], ertek))
                {
                    db++;
                }
                else
                {
                    // A nem törlendő elemet db pozícióval előrébb másolja, ezzel felülírva a törlendőket.
                    E[i - db] = E[i];
                }
            }
            // Csökkenti az elemszámot a törölt elemek darabszámával; a hátramaradó tömbpozíciókat
            // ettől kezdve már nem tekintjük a lista részének.
            n = n - db;


        }

        // A Bejár(művelet) művelet: eljárás<T> típusú eljárás referenciát vár paraméterként
        // (visszatérési érték nélküli eljárás T paraméterrel), és minden elemre meghívja azt.
        public void Bejar(Action<T> muvelet)
        {
            // Ciklussal végighalad az n darab eltárolt elemen.
            for (int i = 0; i < n; i++)
            {
                // A paraméterként átadott eljárás meghívása az aktuális elemre.
                muvelet(E[i]);
            }
        }

        // Az IEnumerable<T> (IBejárható<T>) interfész BejáróLétrehozás műveletének megvalósítása:
        // egyesével szolgáltatja a lista elemeit a belső tömbös tárolás elrejtésével.
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < n; i++)
            {
                yield return E[i];
            }
        }

        // A nem-generikus IEnumerable interfész metódusának megvalósítása (delegálás a generikus változatra).
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Különálló generikus osztály a tömb alapú lista bejárásához (a Bejáró tervezési mintában
    // az adatszerkezet bejárási logikája külön objektumba szervezhető; a metódusok még nincsenek implementálva).
    public class TombListaBejaro<T> : IEnumerable<T>
    {
        public IEnumerator<T> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}