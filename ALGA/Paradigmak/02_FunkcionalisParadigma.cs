using System;
using System.Collections;
using System.Collections.Generic;

// Névtér (moduláris programozás): a névütközések elkerülésére szolgál.
namespace OE.ALGA.Paradigmak
{
    // Leszármazott generikus osztály (öröklés és kiterjesztés): örökli a FeladatTarolo<T>
    // ősosztály elemeit, megvalósítja az IEnumerable<T> (IBejárható<T>) interfészt,
    // és megszorítással rögzíti, hogy a T típusparaméternek implementálnia kell az IVegrehajthato interfészt.
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T>, IEnumerable<T> where T : IVegrehajthato
    {

        // Hibrid megvalósítás (funkcionális jellemző OOP nyelven): függvény referenciát tároló,
        // írható/olvasható tulajdonság. A jegyzet jelölésével függvény<T -> logikai> típusú,
        // azaz egy T paramétert váró és logikai értéket visszaadó függvényre (vagy lambda-kifejezésre) hivatkozhat.
        public Func<T, bool> BejaroFeltetel { get; set; }
        // Konstruktor: az objektumpéldány létrehozásakor meghívja az ősosztály konstruktorát
        // az örökölt tömb megfelelő méretű inicializálása érdekében.
        public FeltetelesFeladatTarolo(int n) : base(n)
        {

        }

        // Az IEnumerable<T> (IBejárható<T>) interfész BejáróLétrehozás műveletének megvalósítása,
        // amely az adatszerkezet elemeit egyesével szolgáltatja a belső tárolás elrejtésével.
        public IEnumerator<T> GetEnumerator()
        {
            // Referencia összehasonlítása a speciális üres (ø) értékkel:
            // megvizsgálja, hogy van-e függvény referencia rendelve a tulajdonsághoz.
            if (BejaroFeltetel == null)
            {
                // Ha nincs megadva feltétel, ciklussal végiglépeget az összes eltárolt elemen.
                for (int i = 0; i < n; i++)
                {
                    yield return Tarolo[i];
                }
            }
            else
            {
                // Ha van megadott függvény referencia, végighalad a tömb elemein.
                for (int i = 0; i < n; i++)
                {
                    // Függvény meghívása a tárolt függvény referencián keresztül:
                    // csak azokat az elemeket adja vissza, amelyekre a feltétel függvény igaz értéket ad.
                    if (BejaroFeltetel(Tarolo[i]))
                    {
                        yield return Tarolo[i];
                    }
                }
            }
        }

        // Függvény referencia átadása paraméterként (hibrid megvalósítás, a magasabb rendű
        // függvények elvéhez hasonlóan): a szigorú típusellenőrzés miatt a fuggoseg paraméter
        // csak egy T paramétert váró, logikai értékkel visszatérő függvény vagy lambda-kifejezés lehet.
        public void FeltetelesVegrehajtas(Func<T, bool> fuggoseg)
        {
            // Ciklus az aktuálisan tárolt n darab elem feldolgozására.
            for (int i = 0; i < n; i++)
            {
                // A paraméterként átadott függvény meghívása az aktuális elemre.
                if (fuggoseg(Tarolo[i]))
                {
                    // A T típusparaméterre vonatkozó megszorítás garantálja a Vegrehajtas() metódus meglétét.
                    Tarolo[i].Vegrehajtas();
                }
            }
        }




    }

    // Bejáró tervezési minta (IBejáró<T> interfész megvalósítása): különálló generikus osztály,
    // amely az adatszerkezettől elkülönítve tartalmazza a bejáráshoz szükséges segédadatokat és algoritmust.
    public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {

        // Mezők, amelyek a bejáró objektum belső állapotát tárolják:
        // n: a bejárandó elemek aktuális száma (egyszerű egész típus, közvetlen/érték szerinti tárolás).
        int n;
        // A bejáró belső „kurzora”: alaphelyzetben (-1) a legelső feldolgozandó elem előtt áll,
        // hogy az első Következő (MoveNext) híváskor pont az első (0. indexű) elemre lépjen.
        int index = -1;
        // Referencia a bejárandó adatszerkezet objektumra.
        FeltetelesFeladatTarolo<T> tarolo;
        // Függvény referencia (függvény<T -> logikai>) a bejárás feltételének tárolására.
        Func<T, bool> BejaroFeltetel;


        // Konstruktor: az objektum példányosításakor kötelezően lefut, és a külső paraméterek
        // alapján megfelelő kezdőállapotba inicializálja a bejáró belső mezőit.
        public FeltetelesFeladatTaroloBejaro(FeltetelesFeladatTarolo<T> tarolo, int n, Func<T, bool> BejaroFeltetel)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.BejaroFeltetel = BejaroFeltetel;
        }
        // Az IBejáró<T> interfész Aktuális: T csak olvasható tulajdonsága:
        // ezen keresztül olvasható ki a kurzor által éppen mutatott T típusú elem (ezért generikus a bejáró).
        public T Current { get; }

        // A nem-generikus IEnumerator interfész tulajdonságának megvalósítása (polimorfizmus interfészen keresztül),
        // amely a fenti generikus Current tulajdonság értékét adja tovább.
        object IEnumerator.Current => Current;

        // A bejáróhoz kapcsolódó erőforrások felszabadítására (a jegyzetben Felszabadít / destruktor szerepkör)
        // szolgáló interfész-metódus (implementációja még hiányzik, kivételt dob).
        public void Dispose()
        {
            throw new NotImplementedException();
        }

        // Az IBejáró<T> interfész Következő(): logikai metódusa:
        // feladata a belső kurzor átléptetése a következő elemre (igazat ad vissza, ha van következő elem,
        // és hamisat, ha már az utolsó elemen állt; jelenleg még nincs implementálva).
        public bool MoveNext()
        {
            throw new NotImplementedException();
        }

        // Az IBejáró<T> interfész Alaphelyzet() metódusa:
        // feladata a bejáró alaphelyzetbe állítása, amikor a belső kurzor újra a legelső
        // feldolgozandó elem elé kerül (jelenleg még nincs implementálva).
        public void Reset()
        {
            throw new NotImplementedException();
        }
    }



}