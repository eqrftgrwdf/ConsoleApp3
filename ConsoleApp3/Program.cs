namespace ConsoleApp3
{
    internal class Program
    {
        static void printSquare(int size, char symbol)
        {
            Console.WriteLine();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write($"{symbol}");
                }
                Console.WriteLine();
            }
        }
        static void Task1()
        {
            char symbol;
            int size;
            Console.WriteLine("\nTask 1\n");
            while (true)
            {
                try
                {
                    Console.Write("Enter symbol: ");
                    symbol = Convert.ToChar(Console.ReadLine()!);
                    Console.Write("Enter size: ");
                    size = Convert.ToInt32(Console.ReadLine());
                }
                catch (System.FormatException)
                {
                    Console.Clear();
                    Console.WriteLine("\nTask 1\n");
                    continue;
                }
                break;
            }

            printSquare(size, symbol);
            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        static void Task2()
        {
            string temp;
            bool palindrome = true;
            while (true)
            {
                Console.WriteLine("\nTask 2\n");
                Console.Write("Enter num: ");
                temp = Console.ReadLine()!;
                int num;
                if (int.TryParse(temp, out num)) break;
                else
                {
                    Console.Clear();
                    continue;
                }

            }
            Console.WriteLine();
            for (int i = 0; i < temp.Length / 2; i++)
            {
                if (temp[i] != temp[temp.Length - i - 1])
                {
                    palindrome = false;
                    break;
                }
            }

            if (palindrome) Console.WriteLine("Palindrome num");
            else Console.WriteLine("Not palindrome num");

            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        static void Task3()
        {
            Console.WriteLine("\nTask 3\n");
            int[] arr = { 1, 2, 6, -1, 88, 7, 6 };
            int[] arrToFilter = {6, 88, 7};
            int arrResultSize = 0;
            int arrResultCounter = 0;
            bool check = false;
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arrToFilter.Length; j++)
                {
                    if (arr[i] != arrToFilter[j]) check = true;
                    if (arr[i] == arrToFilter[j])
                    {
                        check = false;
                        break;
                    }
                }
                if (check) arrResultSize++;
            }

            int[] arrResult = new int[arrResultSize];

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arrToFilter.Length; j++)
                {
                    if (arr[i] != arrToFilter[j]) check = true;
                    if (arr[i] == arrToFilter[j])
                    {
                        check = false;
                        break;
                    }
                }
                if (check) arrResult[arrResultCounter++] = arr[i];
            }
            foreach(int num in arrResult)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        static void Task4()
        {
            int result = 1;
            Console.WriteLine("\nTask 4\n");
            while (true)
            {
                try
                {
                    Console.Write("Enter math example such as(3*2*1*4): ");
                    string mathExample = Console.ReadLine()!;
                    string[] nums = mathExample.Split('*');
                    foreach (var num in nums)
                    {
                        result *= Convert.ToInt32(num);
                    }
                }
                catch (System.FormatException)
                {
                    Console.Clear();
                    Console.WriteLine("\nTask 4\n");
                    continue;
                }
                break;
            }
            Console.WriteLine($"\nResult = {result}");

            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        static void Task5()
        {
            Console.WriteLine("\nTask 5\n");
            while (true)
            {
                try
                {
                    Console.Write("Enter num: ");
                    string stringNum = Console.ReadLine()!;
                    int num = Convert.ToInt32(stringNum);
                    Console.WriteLine("\nYour entered string was successfully converted to a number");
                }
                catch (System.FormatException)
                {
                    Console.Clear();
                    Console.WriteLine("\nTask 5\n");
                    continue;
                }
                catch (System.OverflowException)
                {
                    Console.Clear();
                    Console.WriteLine("\nTask 5\n");
                    continue;
                }
                break;
            }


            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
        }
    }
}