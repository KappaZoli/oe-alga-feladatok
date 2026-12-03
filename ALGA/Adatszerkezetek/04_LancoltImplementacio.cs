using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

// Névtér (moduláris programozás): a névütközések elkerülésére szolgál.
namespace OE.ALGA.Adatszerkezetek
{
    // Egyszeresen, egyirányúan láncolt szerkezet egy elemének (LáncElem<T>) generikus osztálya.
    // A láncolt megvalósítás elemei a memóriában szétszórva, egymástól független objektumokként
    // helyezkednek el, a köztük lévő logikai sorrendet a következő elemre mutató hivatkozás adja.
    public class LancElem<T>
    {
        // Tartalmi rész: magát az eltárolni kívánt, tetszőleges T típusú adatot tartalmazza.
        public T tart;
        // Következő elemre hivatkozó rész (objektum referencia egy másik LáncElem<T> objektumra);
        // a lánc legutolsó eleménél értéke a speciális lezáró érték (ø, C#-ban null).
        public LancElem<T> kov;

        // Konstruktor (Létrehoz(tart, köv)): az új láncelem létrehozásakor inicializálja
        // a tartalmi és a következő elemre mutató mezőt.
        public LancElem(T tartalom, LancElem<T> kovetkezo)
        {
            tart = tartalom;
            kov = kovetkezo;
        }
    }

    // A Verem<T> absztrakt adattípus (interfész) dinamikus, egyszeresen láncolt megvalósítása.
    // Előnye a tömbbel szemben, hogy nem kell előre megadni a maximális méretét, és mindig
    // pontosan annyi memóriát foglal, amennyi elem aktuálisan benne van.
    public class LancoltVerem<T> : Verem<T>
    {
        // Külső hivatkozás a lánc legelső elemére (üres verem esetén értéke a lezáró ø / null).
        public LancElem<T>? fej;
        // A Verem interfész csak olvasható Üres tulajdonsága: akkor igaz, ha a fej értéke ø (null).
        public bool Ures { get { return fej == null; } }


        // Konstruktor (LáncoltVerem.Létrehoz): inicializálja a fej mezőt ø (null) értékre;
        // elemeket itt még nem kell létrehozni. (C#-ban az automatikus szemétgyűjtő miatt a jegyzetben
        // szereplő LáncoltVerem.Felszabadít művelet elhagyható.)
        public LancoltVerem()
        {
            fej = null;
        }

        // A Felső() művelet: visszaadja a legutoljára berakott (a lánc elején álló) elem tartalmát
        // a fej mező módosítása, tehát az elem kivétele nélkül.
        public T Felso()
        {
            // Ellenőrzi, hogy van-e elem a láncban (fej != ø).
            if (fej != null)
            {
                return fej.tart;
            }
            else
            {
                // Üres verem esetén "Nincs elem" hibát jelez kivétel eldobásával.
                throw new NincsElemKivetel();
            }
        }

        // A Verembe(érték) művelet: lánc elejére beszúrás. Egyirányú láncolt szerkezetnél ez a
        // legegyszerűbb módosítás: a lánc méretétől függetlenül, konstans időben (2 lépésben) elvégezhető.
        public void Verembe(T ertek)
        {
            // Új láncelem létrehozása: tartalma a beszúrandó érték, kov mezője pedig a jelenlegi fej.
            // Ez üres láncnál (első elem felvétele: kov = null/ø) és nem üres láncnál (első elem elé
            // beszúrás) egyaránt helyesen működik.
            LancElem<T> ujElem = new LancElem<T>(ertek, fej);
            // A fej átirányítása az újonnan létrehozott első elemre.
            fej = ujElem;
        }

        // A Veremből() művelet: kiveszi és visszaadja a legutoljára berakott (legelső) elemet.
        public T Verembol()
        {
            // Ellenőrzi, hogy van-e elem a láncban.
            if (fej != null)
            {
                // Az első elem tartalmának elmentése a kiláncolás előtt.
                T ertek = fej.tart;
                // Az első elem kiláncolása: a fej a második elemre (vagy egyetlen elem esetén ø / null-ra,
                // azaz üres listára) lép. A régi elem felszabadítását C#-ban a szemétgyűjtő végzi.
                fej = fej.kov;
                return ertek;
            }
            else
            {

                // Üres verem esetén "Nincs elem" hibát jelez.
                throw new NincsElemKivetel();
            }
        }
    }

    // A Sor<T> absztrakt adattípus (interfész) dinamikus, láncolt megvalósítása.
    // A felvétel a lánc végére fűzéssel, a kivétel a lánc első elemének eltávolításával történik.
    public class LancoltSor<T> : Sor<T>
    {
        // Külső hivatkozás a láncolt sor első elemére (üres sornál ø / null).
        public LancElem<T> fej;
        // Kiegészítő hivatkozás a lánc utolsó elemére (üres sornál ø / null): azért vezetjük be,
        // hogy a végére fűzéshez ne kelljen minden alkalommal ciklussal végigjárni a teljes láncot.
        // A fej és a vege mutatóknak mindig szinkronban kell lenniük.
        public LancElem<T> vege;
        // A Sor interfész csak olvasható Üres tulajdonsága: igaz, ha a fej értéke ø (null).
        public bool Ures { get { return fej == null; } }

        // Az Első() művelet: visszaadja a sorba legrégebben felvett (legelső) elem tartalmát
        // kivétel nélkül; megegyezik a LáncoltVerem.Felső() műveletével.
        public T Elso()
        {
            if (fej != null)
            {
                return fej.tart;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        // A Sorba(érték) művelet: az új elemet a lánc végére fűzi a vege mutató segítségével.
        public void Sorba(T ertek)
        {
            // Ha a sor üres, az új elem egyszerre lesz a lánc első és utolsó eleme,
            // így a fej és a vege hivatkozás is erre az új (kov = null/ø) elemre fog mutatni.
            if (fej == null)
            {
                fej = new LancElem<T>(ertek, null);
                vege = fej;
            }
            else
            {
                // Nem üres sor esetén az eddigi utolsó elem mögé fűzi az új elemet,
                // majd a vege mutatót átirányítja erre az új utolsó elemre.
                vege.kov = new LancElem<T>(ertek, null);
                vege = vege.kov;
            }

        }

        // A Sorból() művelet: kiveszi és visszaadja a sor legelső (legrégebben felvett) elemét.
        public T Sorbol()
        {
            // Üres sor esetén "Nincs elem" hibát jelez.
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                // Az első elem tartalmának elmentése, majd az első elem kiláncolása
                // (a felszabadítást C#-ban az automatikus szemétgyűjtő végzi).
                T ertek = fej.tart;
                fej = fej.kov;
                // Ha az utolsó elemet vettük ki (fej == null), a vege mutatót is ø (null) értékre
                // kell állítani, hogy a fej és vege szinkronban maradjon a következő beszúrásra.
                if (fej == null)
                {
                    vege = null;
                }
                return ertek;
            }
        }
    }

    // A Lista<T> absztrakt adattípus és az IEnumerable<T> (IBejárható<T>) interfész megvalósítása
    // egyszeresen, egyirányúan láncolt szerkezettel.
    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        // Külső hivatkozás a láncolt lista első elemére (üres listánál ø / null).
        public LancElem<T> fej;
        // A Lista interfész csak olvasható Elemszám tulajdonsága:
        // a jegyzetben említett bejárásos megoldással végiglépeget a teljes listán a fej-től
        // a lezáró ø (null) értékig, és megszámolja a lépések (elemek) számát.
        public int Elemszam
        {
            get
            {
                int count = 0;
                LancElem<T> p = fej;

                while (p != null)
                {
                    count++;
                    p = p.kov;
                }
                return count;
            }
        }

        // A Bejár(művelet) művelet: a lánc valamennyi elemét pontosan egyszer eléri és feldolgozza
        // a paraméterként átadott eljárás<T> hívásával.
        public void Bejar(Action<T> muvelet)
        {
            // A p segédváltozó felveszi a fej hivatkozást (üres listánál null, a ciklus le sem fut).
            LancElem<T> p = fej;
            // Addig ismétli a feldolgozást és léptetést, amíg el nem éri a lánc végét (ø / null).
            while (p != null)
            {
                // Az aktuális elem tartalmának feldolgozása.
                muvelet(p.tart);
                // Továbblépés a lánc következő elemére.
                p = p.kov;
            }
        }

        // A Beszúr(index, érték) művelet: új elem beláncolása a lista megadott (0-tól indexelt) helyére.
        public void Beszur(int index, T ertek)
        {
            // Első eset: üres listába vagy az első helyre (C#-ban index == 0, a jegyzetben index == 1)
            // beszúrás, ami a fej hivatkozás módosításával jár.
            if (fej == null || index == 0)
            {
                LancElem<T> ujElem = new LancElem<T>(ertek, fej);
                fej = ujElem;
            }
            else
            {
                // Második eset: közbülső vagy utolsó elem mögé beszúrás.
                // Ciklussal megkeresi az (index - 1). elemet (amely után az új elemet be kell láncolni),
                // miközben ügyel arra, hogy ne lépjen túl a lista utolsó elemén (p.kov != null).
                LancElem<T> p = fej;
                int i = 1;
                while (p.kov != null && i < index)
                {
                    p = p.kov;
                    i++;
                }

                // Ellenőrzi, hogy az index nem lépte-e túl a lista méretét.
                if (index == i)
                {
                    // Az új elem kov mezője a p utáni elemre (utolsó elem mögé beszúrásnál ø / null-ra)
                    // mutat, majd a p.kov átirányításával beláncolja az új elemet.
                    LancElem<T> ujElem = new LancElem<T>(ertek, p.kov);
                    p.kov = ujElem;
                }
                else
                {
                    // Túlcímzés esetén "Hibás index" hibát jelez.
                    throw new HibasIndexKivetel();
                }
            }
        }

        // Az IEnumerable<T> (IBejárható<T>) interfész BejáróLétrehozás műveletének megvalósítása:
        // a láncolt lista bejárásának logikájával egyesével szolgáltatja az elemek tartalmát.
        public IEnumerator<T> GetEnumerator()
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                yield return p.tart;
                p = p.kov;
            }
        }

        // A Hozzáfűz(érték) művelet: új elem felvétele a láncolt lista utolsó eleme mögé.
        // Mivel külső hivatkozással csak a fej érhető el, nem üres listánál végig kell lépkedni
        // a lánc elemein az utolsó elem megtalálásáig.
        public void Hozzafuz(T ertek)
        {
            // Az új elem a lista végére kerül, ezért a kov mezője minden esetben a lezáró ø (null).
            LancElem<T> ujElem = new LancElem<T>(ertek, null);
            // Speciális eset: üres lista esetén a fej hivatkozást kell az új elemre állítani.
            if (fej == null)
            {
                fej = ujElem;
            }
            else
            {
                // Általános eset: p a fej-től indulva addig lépked, amíg el nem éri az utolsó elemet
                // (amelynek jellemzője, hogy a kov mezője ø / null).
                LancElem<T> p = fej;
                while (p.kov != null)
                {
                    p = p.kov;
                }
                // Az eddigi utolsó elem kov hivatkozásának átirányítása az új elemre (beláncolás).
                p.kov = ujElem;

            }

        }

        // A Kiolvas(index) művelet: közvetlen (véletlen) elérés hiányában a fej-től indulva
        // lépésenként kell végiglépegetni a kov hivatkozásokon a keresett indexű elemig.
        public T Kiolvas(int index)
        {
            LancElem<T> p = fej;

            // Üres lista esetén nem olvasható ki elem, "Hibás index" hibát jelez.
            // (A jegyzet 5.6. algoritmusa a ciklusban is figyeli a p != null feltételt a túlcímzés elkerülésére.)
            if (p != null)
            {
                for (int i = 0; i < index; i++)
                {
                    p = p.kov;
                }
                return p.tart;
            }
            else
            {
                throw new HibasIndexKivetel();
            }

        }

        // A Módosít(index, érték) művelet: a kiolvasáshoz hasonlóan lépésenként megkeresi
        // az index. elemet, majd felülírja annak tart mezőjét.
        public void Modosit(int index, T ertek)
        {
            LancElem<T> p = fej;
            int i = 0;
            // A p lépeget előre, az i számlálja az aktuális pozíciót; megáll a keresett elemnél
            // vagy a lista végén (p == null, túlcímzés elkerülése).
            while (p != null && i < index)
            {
                p = p.kov;
                i++;
            }
            // Ha létező elemen áll a p, módosítja annak tartalmát; különben "Hibás index" hibát jelez.
            if (p != null)
            {
                p.tart = ertek;
            }
            else
            {
                throw new HibasIndexKivetel();
            }
        }

        // A Töröl(érték) művelet: megkeresi és kiláncolja a megadott tartalmú elemek minden előfordulását.
        public void Torol(T ertek)
        {
            // p lépeget a listában a törlendő elemet keresve; e egy elem késéssel követi p-t,
            // mivel egyirányú láncban nem lehet visszalépni, de a kiláncoláshoz kell az előző elem.
            LancElem<T> p = fej;
            LancElem<T> e = null;
            // Külső hátultesztelős ciklus: biztosítja, hogy a lista összes egyező elemét eltávolítsa.
            do
            {
                // Belső ciklus: megkeresi a következő törlendő elemet, amíg a lista végére nem ér.
                while (p != null && !p.tart.Equals(ertek))
                {
                    e = p;
                    p = p.kov;
                }
                // Ha p != null, akkor találtunk törlendő elemet (ellenkező esetben a lista végén állunk).
                if (p != null)
                {
                    // A q segédváltozó eltárolja a törlendő utáni elemet a kiláncoláshoz és továbblépéshez.
                    LancElem<T> q = p.kov;
                    // Ha e == null, a kereső ciklus nem lépett (az első elemet kell törölni),
                    // ezért a fej mutatót léptetjük a második elemre.
                    if (e == null)
                    {
                        fej = q;
                    }
                    else
                    {
                        // Középső vagy utolsó elem kiláncolása: az előző elem kov hivatkozása
                        // átugorja a p elemet, és a q-ra (utolsó elemnél ø / null-ra) mutat.
                        e.kov = q;
                    }
                    // A p továbbléptetése a törölt utáni elemre a keresés folytatásához
                    // (a kiláncolt elem felszabadítását C#-ban az automatikus szemétgyűjtő végzi).
                    p = q;
                }

            } while (p != null);
        }

        // A nem-generikus IEnumerable interfész metódusának megvalósítása (delegálás a generikus változatra).
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Bejáró tervezési minta (IBejáró<T> interfész): különálló bejáró osztály a láncolt lista
    // elemeinek egyesével való eléréséhez (a metódusok implementációja még hiányzik).
    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        // Az IBejáró<T> Aktuális tulajdonsága: a kurzor által mutatott aktuális T típusú elem kiolvasása.
        public T Current => throw new NotImplementedException();

        // A nem-generikus IEnumerator.Current tulajdonság delegálása a generikus változatra.
        object IEnumerator.Current => Current;

        // A bejáróhoz kapcsolódó erőforrások felszabadítása.
        public void Dispose()
        {
            throw new NotImplementedException();
        }

        // Az IBejáró<T> Következő() metódusa: a belső kurzor átléptetése a következő elemre.
        public bool MoveNext()
        {
            throw new NotImplementedException();
        }

        // Az IBejáró<T> Alaphelyzet() metódusa: a kurzor visszaállítása az első elem elé.
        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}