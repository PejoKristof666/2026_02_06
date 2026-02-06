namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 11, 30, 19, 2, 7, 21 };
            int value = array.Length;

            Console.WriteLine("Eredeti tomb: ");
            foreach(int i in array)
            {
                Console.Write(i + " ");
               
            }
            Console.WriteLine("");

            for (int i = 0; i < value - 1; i++)
            {
                int index = i;

                for (int j = i + 1; j < value; j++)
                {
                    if (array[j] < array[index]) index = j;
                }

                int temp = array[i];
                array[i] = array[index];
                array[index] = temp;


            }
            foreach(int i in array)
            {
                Console.Write(i + " ");
            }

            Console.ReadKey();
        }
    }
}
