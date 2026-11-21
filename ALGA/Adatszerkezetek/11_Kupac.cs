using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace OE.ALGA.Adatszerkezetek
{
   public class Kupac<T>
    {
        protected T[] E;
        protected int n;
        protected Func<T, T, bool> nagyobb;

        public Kupac(T[]e, int n, Func<T, T, bool> nagyobb)
        {
            E = e;
            this.n = n;
            this.nagyobb = nagyobb;
            KupacotEpit();
            
        }

        public static int Bal(int i) { return i*2; }
        public static int Jobb(int i) { return i*2+1; }
        public static int Szulo(int i) { return i/2; }

        public void Kupacol(int i)
        {
            int b= Bal(i);
            int j= Jobb(i);
            int max = -1;

            if (b <= n && nagyobb(E[b], E[i]))
            {
                max = b;
            }
            else max = i;
            if (j <= n && nagyobb(E[j], E[i]))
            {
                max = j;
            }
            if (max != i)
            {
                T temp=E[i];
                E[i]=E[max];
                E[max]=temp;
                Kupacol(max);
            }
        }
        public void KupacotEpit()
        {
            for (int i = n/2; i > 0; i--)
            {
                Kupacol(i);
            }
        }
    }


    public class KupacRendezes<T> : Kupac<T> where T : IComparable<T>
    {
        public KupacRendezes(T[] e) : base(e, e.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        public void Rendezes()
        {
            for(int i = n; i >1; i--)
            {
                T temp = E[0];
                E[0]=E[i];
                E[i]=temp;
                n--;
                Kupacol(1);
            }
        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public KupacPrioritasosSor( int n, Func<T, T, bool> nagyobb) : base(new T[n], n, nagyobb)
        {
            T[] e=new T[0];
        }

        public bool Ures { get { return n == 0; } }


        private void KulcsotFelvisz(int i)
        {
            int sz = Szulo(i);
            if(sz>=0 && nagyobb(E[sz], E[i]))
            {
                T temp = E[sz];
                E[sz]=E[i];
                E[i]=temp;
                KulcsotFelvisz(i);
            }
        }

        public T Elso()
        {
            if (!Ures)
            {
                return E[0];
            }
            else throw new NincsElemKivetel();
        }

        public void Frissit(T elem)
        {
            int i = 0;
            while (E[i].Equals(elem))i++;

            if(i < E.Length) throw new NincsElemKivetel();
            else
            {
                KulcsotFelvisz(i);
                Kupacol(i);
            }

        }

        public void Sorba(T ertek)
        {
            if (n < E.Length)
            {
                n++;
                E[n] = ertek;
                KulcsotFelvisz(n);
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            if(!Ures)
            {
                T max =E[0];
                E[0] = E[n];
                n--;
                Kupacol(0);
                return max;
            }
            else throw new NincsElemKivetel();
        }


    }
}