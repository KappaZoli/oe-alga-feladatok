using System;
using System.Numerics;

// Névtér (moduláris programozás): a névütközések problémájának megoldására szolgál.
namespace OE.ALGA.Adatszerkezetek
{
    // 6. heti labor feladat - Tesztek: 06_SzotarTesztek.cs

    // Generikus osztály két, egymástól teljesen független típusparaméterrel (K, T):
    // a Szótár kulcs-érték párjának tárolására szolgáló elem (K: a kulcs típusa,
    // T: az eltárolni kívánt tartalom típusa).
    public class SzotarElem<K, T>
    {
        // Konstruktor: az objektumpéldány létrehozásakor kötelezően lefut, és beállítja
        // a kulcs és a tartalom kezdőértékét.
        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }

        // Írható/olvasható tulajdonság az adatot egyértelműen azonosító, K típusú kulcs eléréséhez.
        public K kulcs { get; set; }
        // Írható/olvasható tulajdonság a kulcshoz rendelt, T típusú eltárolt tartalom eléréséhez.
        public T tart { get; set; }


    }

    // A Szótár<K, T> absztrakt adattípus (interfész) megvalósítása hasító táblázattal és
    // túlcsordulási területtel. A jegyzet Bevezetése szerint a hasító táblázat a hagyományos tömbök
    // általánosítása: egy függvény a kulcs alapján meghatározza az elem helyét.
    // (Megjegyzés: a jegyzet 7. fejezete – köztük a 7.5.3. Túlcsordulási terület alfejezet –
    // a betöltött 142 PDF-oldal után található, ezért a kommentek az elérhető 1–5. fejezetekre,
    // a 3.2.7. Szótár specifikációra és magára a kódra épülnek.)
    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        // A hasító táblázatot reprezentáló dinamikus tömb tulajdonsága; mivel a SzotarElem<K, T>
        // összetett típus (osztály), a tömb referenciákat tárol az egyes elemekre (üres helyen ø / null).
        public SzotarElem<K, T>[] E { get; set; }
        // Hibrid megvalósítás (függvény referencia): a jegyzet jelölésével függvény<K -> egész> típusú
        // tulajdonság, amely a kulcsból a tömb megfelelő indexét meghatározó függvényre hivatkozik.
        public Func<K, int> H { get; set; }
        // A túlcsordulási területet (ütköző kulcsú elemeket) tároló, már megismert LancoltLista<T>
        // dinamikus adatszerkezet, amely SzotarElem<K, T> elemeket tartalmaz.
        public LancoltLista<SzotarElem<K, T>> U { get; set; }

        // Konstruktor (külső hasítófüggvény referenciával): dinamikusan létrehozza a megadott
        // méretű E tömböt, egy névtelen λ-kifejezéssel beállítja a H függvény referenciát
        // (a visszaadott egész szám abszolút értékét maradékos osztással a tömb index-tartományába képezi),
        // és példányosítja az üres U láncolt listát.
        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            this.E = new SzotarElem<K, T>[meret];
            this.H = (t => Math.Abs(hasitoFuggveny(t)) % E.Length);
            this.U = new LancoltLista<SzotarElem<K, T>>();
        }

        // Túlterhelt konstruktor (alapértelmezett hasítófüggvénnyel): ugyanazt az inicializálást végzi,
        // de a H függvény referenciát egy olyan λ-kifejezésre állítja, amely a kulcs objektum saját
        // GetHashCode() metódusának eredményét képezi le a tömb méretére.
        public HasitoSzotarTulcsordulasiTerulettel(int meret)
        {
            this.E = new SzotarElem<K, T>[meret];
            this.H = (t => Math.Abs(t.GetHashCode()) % E.Length);
            this.U = new LancoltLista<SzotarElem<K, T>>();
        }

        // Privát láthatóságú (csak az osztály számára elérhető, az egységbezárást segítő)
        // segédmetódus: megkeresi a megadott kulcshoz tartozó SzotarElem<K, T> objektumot.
        private SzotarElem<K, T> KulcsKeres(K kulcs)
        {
            // A H függvény referencián keresztül kiszámítja a kulcs helyét az E tömbben.
            // Ha ott van elem (!= ø) és annak kulcsa megegyezik a keresett kulccsal, visszaadja azt.
            if (E[H(kulcs)] != null && object.Equals(E[H(kulcs)].kulcs, kulcs))
            {
                return E[H(kulcs)];
            }
            else
            {
                // Ha a tömb adott pozícióján nincs meg a kulcs, az U láncolt listában keres tovább.
                SzotarElem<K, T> e = null;
                // A LáncoltLista.Bejár művelet meghívása névtelen eljárással (λ-kifejezéssel):
                // végiglépeget az U összes elemén, és egyező kulcs esetén elmenti a referenciát az e változóba.
                U.Bejar(x => {
                    if (object.Equals(x.kulcs, kulcs))
                    {
                        e = x;
                    }
                });
                // Visszaadja a megtalált elem referenciáját, vagy ø (null) értéket, ha nem szerepelt.
                return e;
            }
        }

        // A Szótár interfész Beír(kulcs: K, érték: T) művelete: elhelyezi az értéket a kulccsal
        // azonosítva; ha már létezett ilyen kulcsú elem, felülírja a tartalmát.
        public void Beir(K kulcs, T ertek)
        {
            // Ellenőrzi a privát kereső segédmetódussal, hogy szerepel-e már a kulcs a szótárban.
            SzotarElem<K, T> meglevo = KulcsKeres(kulcs);
            // Ha a kulcs már létezik (meglevo != ø), a Szótár specifikációnak megfelelően felülírja az értékét.
            if (meglevo != null)
            {
                meglevo.tart = ertek;
            }
            else
            {
                // Új kulcs-érték pár (SzotarElem<K, T> objektum) dinamikus létrehozása.
                SzotarElem<K, T> ujElem = new SzotarElem<K, T>(kulcs, ertek);
                // Ha a H(kulcs) által kijelölt tömbpozíció üres (ø / null), közvetlenül oda helyezi.
                if (E[H(kulcs)] == null)
                {
                    E[H(kulcs)] = ujElem;
                }
                else
                {
                    // Ha a hely már foglalt (kulcsütközés), a LáncoltLista.Hozzáfűz művelettel
                    // az U láncolt lista végére fűzi fel az új elemet.
                    U.Hozzafuz(ujElem);
                }
            }
        }

        // A Szótár interfész Kiolvas(kulcs: K): T művelete: visszaadja a kulcs által azonosított
        // elemet; ha nincs ilyen kulcsú elem, "Hibás kulcs" hibát jelez.
        public T Kiolvas(K kulcs)
        {
            // Megkeresi a kulcshoz tartozó elemet a tömbben vagy az U láncolt listában.
            SzotarElem<K, T> meglevo = KulcsKeres(kulcs);

            // Ha a kulcs megtalálható (meglevo != ø), visszaadja a hozzá rendelt T típusú tartalmat.
            if (meglevo != null)
            {
                return meglevo.tart;
            }
            else
            {
                // Nem létező kulcs esetén "Hibás kulcs" hibát jelez kivétel eldobásával.
                throw new HibasKulcsKivetel();

            }

        }

        // A Szótár interfész Töröl(kulcs: K) művelete: törli a megadott kulcs által azonosított
        // elemet a szótárból.
        public void Torol(K kulcs)
        {
            // Ha az elem az E tömb H(kulcs) pozícióján található, a referencia ø (null) értékre
            // állításával törli (a memóriát C#-ban az automatikus szemétgyűjtő szabadítja fel).
            if (E[H(kulcs)] != null && object.Equals(E[H(kulcs)].kulcs, kulcs))
            {
                E[H(kulcs)] = null;
            }
            else
            {
                // Ellenkező esetben az U láncolt listában keresi meg a törlendő elemet a Bejár
                // műveletnek átadott névtelen λ-kifejezéssel.
                SzotarElem<K, T>? e = null;

                U.Bejar(x => {
                    if (object.Equals(x.kulcs, kulcs))
                    {
                        e = x;

                    }

                });

                // Ha megtalálta az elemet az U listában, a LáncoltLista.Töröl művelettel kiláncolja onnan.
                if (e != null)
                {
                    U.Torol(e);
                }
                else
                {
                    // Ha sem a tömbben, sem a láncolt listában nem szerepelt a kulcs, hibát jelez kivétellel.
                    throw new HibasKulcsKivetel();
                }


            }

        }
    }

}