namespace ConsoleApp7
{
    class Array : IMath, ISort
    {
        private int[] _arr;
        public Array(int[] array)
        {
            _arr = array;
        }
        public int Max()
        {
            int max = _arr[0];
            for (int i = 0; i < _arr.Length; i++)
            {
                if (_arr[i] > max) max = _arr[i];
            }
            return max;
        }
        public int Min()
        {
            int min = _arr[0];
            for (int i = 0; i < _arr.Length; i++)
            {
                if (_arr[i] < min) min = _arr[i];
            }
            return min;
        }
        public float Avg()
        {
            int sum = 0;
            for (int i = 0; i < _arr.Length; i++)
            {
                sum += _arr[i];
            }
            float result = sum / _arr.Length;
            return result;
        }
        public bool Search(int value)
        {
            for (int i = 0; i < _arr.Length; i++)
            {
                if (_arr[i] == value) return true;
            }
            return false;
        }
        public void Print()
        {
            foreach (int num in _arr)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
        }
        public void SortAsc()
        {
            System.Array.Sort(_arr);
        }
        public void SortDesc()
        {
            System.Array.Sort(_arr);
            System.Array.Reverse(_arr);
        }
        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc();
            else if (!isAsc) SortDesc();
        }
    }
    public class MenuNext()
    {
        public static void NextClr()
        {
            Console.Write("\n> ");
            Console.ReadKey();
            Console.Clear();
        }
    }
}