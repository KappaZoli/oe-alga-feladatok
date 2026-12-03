using System;
using System.Collections.Generic;

// Névtér (moduláris programozás): a névütközések problémájának megoldására szolgál,
// elkülönítve az itt definiált típusokat más modulok azonos nevű elemeitől.
namespace OE.ALGA.Paradigmak
{
    // 1. heti labor feladat - Tesztek: 01_ImperativParadigmaTesztek.cs
    //Zalan

    // Publikus láthatóságú (minden osztály számára elérhető) osztály, amely az Exception
    // ősosztályból örököl. A jegyzet szerint hiba jelzése (pl. megtelt tömb esetén)
    // tipikusan kivétel eldobásával történik.
    public class TaroloMegteltKivetel : Exception
    {
        // Konstruktor: az objektumpéldány létrehozásakor kötelező módon, egyszer fut le;
        // külső paraméterként egy szöveg típusú üzenetet kap.
        public TaroloMegteltKivetel(string msg)
        {
            Console.WriteLine(msg);
        }
    }

    // Interfész nyelvi elem: egy szerződést/követelményrendszert határoz meg.
    // Sem mezőket, sem metódus-implementációt nem tartalmaz, csak tulajdonságokat/műveleteket ír elő.
    public interface IFuggo
    {
        // Csak olvasható, logikai típusú tulajdonság: segíti az egységbezárást, mivel
        // adat olvasható ki rajta keresztül anélkül, hogy az kívülről módosítható lenne.
        public bool FuggosegTeljesul { get; }


    }

    // Interfész, amely egy képességet szimbolizál: minden ezt megvalósító osztály
    // vállalja, hogy rendelkezni fog a Vegrehajtas() metódussal.
    public interface IVegrehajthato
    {
        // Metódus szignatúra (név, paraméterek, visszatérési érték) implementáció nélkül.
        void Vegrehajtas();
    }

    // Generikus interfész T típusparaméterrel: a Bejáró tervezési minta (IBejárható<T>)
    // megfelelője, amely szabványos módot kínál az adatszerkezet elemeinek egyesével való elérésére.
    public interface IEnumerable<T>
    {
        // A felelősség delegálásának elvét alkalmazva maga az adatszerkezet hozza létre
        // és adja vissza a saját belső felépítéséhez illeszkedő bejáró (IBejáró<T>) objektumot.
        public IEnumerator<T> GetEnumerator();
    }


    // Generikus osztály (T típusparaméterrel), amely megvalósítja az IEnumerable<T> interfészt.
    // A megszorítás (where T : IVegrehajthato) biztosítja a szigorúan típusos működést:
    // a T csak az IVegrehajthato interfészt megvalósító típus lehet, így a fordító engedélyezi
    // a Vegrehajtas() metódus meghívását a T típusú elemeken.
    public class FeladatTarolo<T> : IEnumerable<T> where T : IVegrehajthato
    {
        // Írható/olvasható tulajdonság, amely egy T típusú elemeket szekvenciálisan tároló
        // tömb referenciáját kezeli (C#-ban a tömbök dinamikus megvalósításúak).
        public T[] Tarolo { get; set; }

        // Publikus, egyszerű egész típusú (statikus / érték szerinti) mező:
        // a tömbben aktuálisan eltárolt elemek számát tartja nyilván, kezdetben 0.
        public int n = 0;

        // Konstruktor: példányosításkor inicializálja az objektum belső állapotát,
        // futásidőben (dinamikusan) létrehozva a megadott méretű T típusú tömböt.
        public FeladatTarolo(int n)
        {
            Tarolo = new T[n];

        }

        // Publikus metódus (eljárás) új T típusú elem felvételére a tömb alapú tárolóba.
        public void Felvesz(T feladat)
        {
            // Feltételes elágazás: ellenőrzi, hogy elfér-e még az új elem a tömb fix méretében.
            if (n < Tarolo.Length)
            {
                // Az elem elhelyezése a következő szabad helyre (C#-ban 0-tól való indexeléssel),
                // majd az aktuális elemszám növelése eggyel.
                Tarolo[n] = feladat;
                n++;
            }
            else
            {
                // Ha a tömb megtelt, hibaüzenetet küld a kivétel példányosításával és eldobásával.
                throw new TaroloMegteltKivetel("baj van");
            }
        }

        // Publikus metódus az adatszerkezetben lévő összes elem feldolgozására.
        public void MindentVegrehajt()
        {
            // Ciklus segítségével végighalad a tömb aktuálisan tárolt n darab elemén.
            for (int i = 0; i < n; i++)
            {
                // Polimorfizmus interfészen keresztül: a T típus megszorítása garantálja a metódus
                // meglétét, és minden elemnél az adott objektum saját implementációja fut le.
                Tarolo[i].Vegrehajtas();
            }
        }

        // Az IEnumerable<T> interfész előírásának megvalósítása (bejáró létrehozása):
        // az implementációs részleteket (tömbös tárolást) elrejtve, egyesével adja vissza az elemeket.
        public IEnumerator<T> GetEnumerator()
        {
            // Végiglépeget a tárolt elemeken, és minden lépésben a soron következő elemet szolgáltatja.
            for (int i = 0; i < n; i++)
            {
                yield return Tarolo[i];
            }
        }
    }

    // Leszármazott generikus osztály (öröklés): örökli a FeladatTarolo<T> ősosztály elemeit
    // (kódújrafelhasználás), és tovább szűkíti a T típusparaméterre vonatkozó megszorítást:
    // T-nek egyszerre kell megvalósítania az IVegrehajthato és az IFuggo interfészt is
    // (többszörös polimorfizmus interfészeken keresztül).
    public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {

        // A leszármazott osztály konstruktora: meghívja az ősosztály konstruktorát
        // az örökölt tömb megfelelő méretű inicializálása érdekében.
        public FuggoFeladatTarolo(int n) : base(n)
        {

        }

        // Az örökölt MindentVegrehajt metódus új implementációja a leszármazott osztályban,
        // amely már figyelembe veszi az IFuggo interfész által előírt feltételt is.
        public void MindentVegrehajt()
        {
            // Végigjárja a tárolóban elhelyezett elemeket.
            for (int i = 0; i < n; i++)
            {
                // Feltételes elágazás: lekérdezi az elem csak olvasható FuggosegTeljesul tulajdonságát.
                if (Tarolo[i].FuggosegTeljesul)
                {
                    // Csak akkor hívja meg a végrehajtást, ha a függőségi feltétel igaz.
                    Tarolo[i].Vegrehajtas();
                }
            }

        }


    }




}