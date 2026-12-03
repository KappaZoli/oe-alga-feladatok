using System;
using System.ComponentModel.Design;

// Névtér (moduláris programozás): a névütközések elkerülésére szolgál.
namespace OE.ALGA.Adatszerkezetek
{
    // A bináris keresőfa egy csomópontját (FaElem<T>, 6.1.2.) megvalósító generikus osztály.
    // A megszorítás (where T : IComparable<T>) kényszeríti ki a jegyzetben előírt
    // "T; ahol T összehasonlítható" feltételt (konkrét nyelven interfész megvalósításával),
    // ami a keresőfában való rendezett tárolás előfeltétele.
    public class FaElem<T> where T : IComparable<T>
    {
        // Tartalmi rész: a fában eltárolni kívánt T típusú adat. Két fa elem összehasonlításának
        // eredménye a tartalmak összehasonlításának eredménye.
        public T tart { get; set; }
        // Bal hivatkozás rész: referencia a baloldali részfa első elemére (baloldali gyerekre);
        // ha nincs baloldali részfa, értéke ø (null). A bináris keresőfa szabálya szerint
        // a baloldali részfában a csomópontnál kisebb elemek találhatók.
        public FaElem<T> bal { get; set; }
        // Jobb hivatkozás rész: referencia a jobboldali részfa első elemére (jobboldali gyerekre);
        // ha nincs jobboldali részfa, értéke ø (null). A bináris keresőfa szabálya szerint
        // a jobboldali részfában a csomópontnál nagyobb elemek találhatók.
        public FaElem<T> jobb { get; set; }

    }

    // A Halmaz<T> absztrakt adattípus (interfész) megvalósítása bináris keresőfával (6.2.).
    // A halmazban nincs sorrend és egy elem csak egyszer szerepelhet; a bináris keresőfa
    // rendezett tárolással támogatja a gyorsabb elem-ellenőrzést (ehhez kell T összehasonlíthatósága).
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        // A fa kitüntetett csomópontjára (gyökérelemre) mutató külső hivatkozás (szerepe
        // a láncolt lista fejével azonos); üres fa esetén értéke ø (null).
        public FaElem<T> gyoker;

        // Konstruktor (FaHalmaz.Létrehoz): példányosításkor üres fát hoz létre (gyoker = ø / null).
        // C#-ban az automatikus szemétgyűjtő miatt a jegyzetben szereplő Felszabadít() művelet elhagyható.
        public FaHalmaz()
        {
        }

        // A Halmaz interfész Bejár(művelet: eljárás<T>) művelete (6.4. algoritmus):
        // „belépési pontként” szolgál a rekurzív részfa-bejáráshoz, hogy a külső hívónak
        // ne kelljen (és adatrejtés miatt ne is tudja) átadni a gyökér mezőt.
        public void Bejar(Action<T> muvelet)
        {
            BejarasPreorder(gyoker, muvelet);

        }

        // Részfa „preorder” rekurzív bejárása (6.2.2.): a jegyzet szerint a pre-, in- és postorder
        // bejárások során a p mutató ugyanazt az utat járja be, a különbség a feldolgozás ideje:
        // preorder esetén akkor dolgozza fel az elemet, amikor rálép (utána a bal, majd a jobb részfát).
        public void BejarasPreorder(FaElem<T> p, Action<T> muvelet)
        {
            // A p != ø (null) vizsgálat állítja meg a rekurziót a levélelemek alatt,
            // és biztosítja a helyes működést üres fa esetén is.
            if (p != null)
            {
                // 1. Az aktuális csomópont tartalmának feldolgozása,
                // 2. a baloldali részfa, 3. a jobboldali részfa rekurzív bejárása.
                muvelet(p.tart);
                BejarasPreorder(p.bal, muvelet);
                BejarasPreorder(p.jobb, muvelet);
            }

        }

        // A Halmaz interfész Beszúr(érték: T) művelete (6.8. algoritmus):
        // belépési pont a rekurzív beszúráshoz; a visszatérési értékkel felülírja a gyökér mezőt,
        // ami üres fa esetén automatikusan elvégzi az első elem gyökérként való beláncolását.
        public void Beszur(T ertek)
        {

            gyoker = ReszhalmazBeszur(gyoker, ertek);

        }

        // Részfába új elem beszúrása rekurzívan (6.2.4., 6.7. algoritmus).
        // Nem módosítja a meglévő elemek egymáshoz viszonyított helyzetét, hanem az új elemet
        // a rendezettségnek megfelelő üres bal vagy jobb hivatkozáshoz láncolja hozzá.
        // A kialakuló fa szerkezete (és így a keresés hatékonysága) függ a beszúrás sorrendjétől.
        public FaElem<T> ReszhalmazBeszur(FaElem<T> p, T ertek)
        {
            // Triviális eset (p = ø): vagy üres a fa, vagy egy alsó csomópont ø gyerekmutatójához
            // jutottunk. Létrehoz egy új csomópontot (bal = ø, jobb = ø), és visszaadja annak
            // referenciáját, amivel a hívó szint felülírja a szülő mutatóját (vagy a gyökeret).
            if (p == null)
            {
                p = new FaElem<T>() { tart = ertek, bal = null, jobb = null };
                return p;
            }
            else
            {


                // Általános eset: ha p tartalma nagyobb a beszúrandó értéknél, a rendezettség alapján
                // a baloldali részfába lép, és a visszatérési értékkel felülírja p.bal-t (beláncolás).
                if (p.tart.CompareTo(ertek) > 0)
                {

                    p.bal = ReszhalmazBeszur(p.bal, ertek);


                }
                else
                {


                    // Ha p tartalma kisebb a beszúrandó értéknél, a jobboldali részfába lép, és
                    // felülírja p.jobb-ot. Egyenlőség esetén egyik ág sem fut le: a halmazban egy
                    // elem csak egyszer szerepelhet, így a fa módosítása nélkül ér véget a rekurzió.
                    if (p.tart.CompareTo(ertek) < 0)
                    {

                        p.jobb = ReszhalmazBeszur(p.jobb, ertek);


                    }
                }

                // A p != ø ág mindig a kapott p-t adja vissza, így ahol csak keresés történt,
                // a szülők gyerekmutatói és a gyökér változatlanok maradnak.
                return p;

            }
        }

        // A Halmaz interfész Eleme(érték: T): logikai művelete (6.6. algoritmus):
        // külső belépési pont, amely a gyökérelemtől indítja a rekurzív keresést.
        public bool Eleme(T ertek)
        {

            return ReszhalmazEleme(gyoker, ertek);
        }

        // Bináris keresőfában való rekurzív keresés (6.2.3., 6.5. algoritmus).
        // Lépésszáma kiegyensúlyozott fa esetén O(log2 n), nem kiegyensúlyozott (elfajult,
        // láncolt listához hasonló) esetben legrosszabb esetben O(n).
        public bool ReszhalmazEleme(FaElem<T> p, T ertek)
        {
            if (p != null)
            {
                // 2. triviális eset: a részfa gyökere tartalmazza a keresett értéket -> igaz.
                if (p.tart.CompareTo(ertek) == 0)
                {
                    return true;
                }
                // Általános eset: a keresett érték kisebb, mint p.tart -> baloldali részfában keres
                // tovább, és minden rekurziós szint továbbítja a visszatérési értéket a hívónak.
                else if (p.tart.CompareTo(ertek) > 0)
                {
                    return ReszhalmazEleme(p.bal, ertek);
                }
                // A keresett érték nagyobb, mint p.tart -> jobboldali részfában keres tovább,
                // és visszaadja az ott kapott eredményt.
                else
                {
                    return ReszhalmazEleme(p.jobb, ertek);
                }
            }
            else
            {
                // 1. triviális eset (p = ø): üres részfa (vagy eljutottunk egy levél ø mutatójához),
                // tehát a keresett érték biztosan nincs a részfában -> hamis.
                return false;
            }
        }

        // A Halmaz interfész Töröl(érték: T) művelete (6.10. algoritmus):
        // a visszatérési értékkel felülírja a gyökér mezőt, így a gyökérelem (akár az utolsó
        // elem) törlése is külön esetkezelés nélkül helyesen frissíti a gyökeret.
        public void Torol(T ertek)
        {
            gyoker = ReszhalmazTorol(gyoker, ertek);

        }

        // Részfából elem törlése rekurzívan (6.2.5., 6.9. algoritmus).
        // A csomópontok nem tárolnak szülőre mutató hivatkozást, ezért a beszúráshoz hasonlóan
        // a rekurzív hívások visszatérési értékével írja felül a szülő megfelelő gyerekmutatóját.
        public FaElem<T> ReszhalmazTorol(FaElem<T> p, T ertek)
        {
            if (p != null)
            {

                // Keresési szakasz: a rendezettség alapján megkeresi a törlendő csomópontot;
                // a visszatérési érték felülírja a továbbhaladáshoz használt gyerekmutatót (kiláncolás).
                if (p.tart.CompareTo(ertek) < 0)
                {
                    p.jobb = ReszhalmazTorol(p.jobb, ertek);
                }
                else
                {
                    if (p.tart.CompareTo(ertek) > 0)
                    {
                        p.bal = ReszhalmazTorol(p.bal, ertek);
                    }
                    else
                    {
                        // Megtaláltuk a törlendő csomópontot (p): a gyerekek száma alapján három eset
                        // lehetséges (levél / 0 gyerek, 1 gyerek, 2 gyerek).
                        // 1. eset (nincs baloldali gyerek): kezeli a csak jobboldali gyerekkel rendelkező
                        // csomópontot és speciális esetként a levelet is (ekkor p.jobb = ø, így a szülő
                        // mutatója visszatéréskor ø-ra állítódik). A jegyzetben q a Felszabadít(q)-hoz
                        // kell, de automatikus szemétgyűjtés esetén (C#) q valójában elhagyható.
                        if (p.bal == null)
                        {
                            FaElem<T> q = p;
                            p = p.jobb;


                        }
                        else
                        {
                            // 2. eset (van baloldali gyerek, de nincs jobboldali): az előző ág tükörképe,
                            // a p átlép a baloldali gyerekre, amellyel visszatéréskor a szülő mutatója felülíródik.
                            if (p.jobb == null)
                            {
                                FaElem<T> q = p;
                                p = p.bal;



                            }
                            else
                            {

                                // 3. eset (két gyereke van): mivel a szülőből egy mutató jön, alatta pedig
                                // két részfa van, nem láncolható ki egyszerűen; a baloldali részfa legnagyobb
                                // (legjobboldalibb) elemével helyettesíti p tartalmát, majd kiláncolja azt.
                                p.bal = KetGyerekesTorles(p, p.bal);
                            }
                        }

                    }


                }
                // Visszaadja a módosított (vagy keresésnél változatlan) részfa gyökerét a szülőnek.
                return p;
            }
            else
            {

                // Ha p = ø (üres részfa), a törlendő elem nem található meg a fában: "Nincs elem" hiba.
                throw new NincsElemKivetel();
            }
        }

        // Két gyerekkel rendelkező csomópont törlésének segédmetódusa (6.2.5., 6.9. algoritmus).
        // Paraméterek: e végig a törlendő elemre mutat, r pedig megkeresi e baloldali részfájának
        // legjobboldalibb elemét (a törlendőnél kisebbek közül a legnagyobbat), amelynek biztosan
        // nincs két gyereke, ezért tartalma a rendezettség megsértése nélkül felmásolható e-be,
        // maga r pedig kiláncolható az r.bal visszaadásával.
        public FaElem<T> KetGyerekesTorles(FaElem<T> e, FaElem<T> r)
        {

            // Megjegyzés a jegyzet 6.9. algoritmusának 30. sorához képest (a kód módosítása nélkül):
            // a jegyzetben itt "ha r.jobb ≠ ø" (r.jobb != null) szerepel, mert addig kell jobbra
            // lépkedni rekurzívan, amíg létezik jobboldali gyerek; ha már nincs (r.jobb == null),
            // akkor fut le a tartalom átmásolása (e.tart = r.tart) és r kiláncolása (r = r.bal).
            if (r.jobb == null)
            {
                r.jobb = KetGyerekesTorles(e, r.jobb);
                return r;
            }
            else
            {
                // A legjobboldalibb elem tartalmának átmásolása a törlendő e csomópontba,
                // majd r helyettesítése a baloldali gyerekével (ha levél volt, ø-val);
                // a jegyzetben q az r felszabadításához kellett (C#-ban szemétgyűjtő végzi).
                e.tart = r.tart;
                FaElem<T> q = r;
                r = r.bal;


            }
            return r;
        }
    }
}