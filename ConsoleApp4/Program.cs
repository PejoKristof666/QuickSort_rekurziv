namespace ConsoleApp4
{
    class QuickSort
    {
        public int[] A;

        public QuickSort(int[] tomb)
        {
            this.A = tomb;
        }

        public void Gyorsrendezes(int p, int r)
        {
            if (p < r)   
            {
                int q = Feloszt(p, r);
                Gyorsrendezes(p, q);
                Gyorsrendezes(q + 1, r);
            }
        }

        private int Feloszt(int p, int r)
        {
            int k = A[p];  
            int i = p;
            int j = r;

            while (i < j)
            {
                while (A[j] > k)
                {
                    j--;
                }

                while (i < j && A[i] <= k)
                {
                    i++;
                }

                if (i < j)
                {
                    Csere(i, j);
                }
            }

            Csere(p, j);   
            return j;      
        }

        private void Csere(int i, int j)
        {
            int temp = A[i];
            A[i] = A[j];
            A[j] = temp;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = { 5, 3, 2, 6, 9, 1, 4, 7 };

            QuickSort qs = new QuickSort(tomb);
            qs.Gyorsrendezes(0, tomb.Length - 1);

            Console.WriteLine("Rendezett tömb:");
            foreach (int x in tomb)
            {
                Console.Write(x + " ");
            }

            Console.ReadKey();
        }
    }
}
