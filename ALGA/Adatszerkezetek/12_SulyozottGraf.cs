using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 12. heti labor feladat - Tesztek: 12_SulyozottGrafTesztek.cs

    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public float Suly { get; }

        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            this.Suly = suly;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        int n;
        float[,] M;

        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            this.M = new float[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;
                }
            }
        }

        public int CsucsokSzama => n;

        public int ElekSzama
        {
            get
            {
                int ertekek = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            ertekek++;
                        }
                    }
                }
                return ertekek;
            }
        }

        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> faHalmaz = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    faHalmaz.Beszur(i);
                }
                return faHalmaz;
            }
        }

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<SulyozottEgeszGrafEl> fahalmaz = new FaHalmaz<SulyozottEgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            SulyozottEgeszGrafEl el = new SulyozottEgeszGrafEl(i, j, M[i, j]);
                            fahalmaz.Beszur(el);
                        }
                    }
                }
                return fahalmaz;
            }
        }

        public float Suly(int honnan, int hova)
        {
            if (!float.IsNaN(M[honnan, hova]))
                return M[honnan, hova];
            else
                throw new NincsElKivetel();
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> fahalmaz = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (!float.IsNaN(M[csucs, i]))
                {
                    fahalmaz.Beszur(i);
                }
            }
            return fahalmaz;
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }
    }

    public class Utkereses
    {
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            KupacPrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (ez, ennel) => L.Kiolvas(ez) < L.Kiolvas(ennel));

            g.Csucsok.Bejar(x =>
            {
                L.Beir(x, float.PositiveInfinity);
                S.Sorba(x);
            });

            L.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();
                g.Szomszedai(u).Bejar(x =>
                {
                    float ujTavolsag = L.Kiolvas(u) + g.Suly(u, x);
                    if (ujTavolsag < L.Kiolvas(x))
                    {
                        L.Beir(x, ujTavolsag);
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });
            }

            return L;
        }
    }

    public class FeszitofaKereses
    {
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable<V>
        {
            Halmaz<V> W = new FaHalmaz<V>();
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            KupacPrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (ez, ennel) => K.Kiolvas(ez) < K.Kiolvas(ennel));

            g.Csucsok.Bejar(x =>
            {
                K.Beir(x, float.PositiveInfinity);
                P.Beir(x, default(V));
                S.Sorba(x);
                W.Beszur(x);
            });

            K.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();
                W.Torol(u);

                g.Szomszedai(u).Bejar(x =>
                {
                    if (W.Eleme(x) && g.Suly(u, x) < K.Kiolvas(x))
                    {
                        K.Beir(x, g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });
            }

            return P;
        }

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g) where E : SulyozottGrafEl<V>, IComparable<E>
        {
            Halmaz<E> A = new FaHalmaz<E>();
            Szotar<V, int> vhalmaz = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);
            int i = 0;
            g.Csucsok.Bejar(x => { vhalmaz.Beir(x, i++); });

            int[] parent = new int[g.CsucsokSzama];
            int[] rank = new int[g.CsucsokSzama];

            for (int j = 0; j < g.CsucsokSzama; j++)
            {
                parent[j] = j;
                rank[j] = 0;
            }

            int Find(int x)
            {
                if (parent[x] != x) parent[x] = Find(parent[x]);
                return parent[x];
            }

            void Union(int a, int b)
            {
                a = Find(a);
                b = Find(b);
                if (a == b) return;
                if (rank[a] < rank[b]) parent[a] = b;
                else if (rank[a] > rank[b]) parent[b] = a;
                else { parent[b] = a; rank[a]++; }
            }

            var S = new KupacPrioritasosSor<E>(
                g.ElekSzama,
                (el1, el2) => el1.Suly < el2.Suly
            );

            g.Elek.Bejar(el => S.Sorba(el));

            while (!S.Ures)
            {
                E el = S.Sorbol();
                int fu = Find(vhalmaz.Kiolvas(el.Honnan));
                int fv = Find(vhalmaz.Kiolvas(el.Hova));

                if (fu != fv)
                {
                    A.Beszur(el);
                    Union(fu, fv);
                }
            }

            return A;
        }
    }
}