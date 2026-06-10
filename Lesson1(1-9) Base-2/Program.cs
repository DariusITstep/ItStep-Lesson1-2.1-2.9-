namespace Lesson1_1_9__Base_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TASK 1
            Console.WriteLine("TASK 1");

            while(true)
            {
                Console.Write("Enter number(1-100): ");
                if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > 100)
                {
                    Console.WriteLine("Wrong input, try again...");
                    continue;
                }

                if (num % 3 == 0 && num % 5 == 0)
                {
                    Console.WriteLine("Fizz, Buzz");
                }
                else if (num % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (num % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else Console.WriteLine(num);
                break;
            }

            // TASK 2
            Console.WriteLine("\nTASK 2");

            while(true)
            {
                Console.Write("Enter number: ");
                if (!int.TryParse(Console.ReadLine(), out int num))
                {
                    Console.WriteLine("Wrong input, try again...");
                    continue;
                }

                Console.Write("Enter interes: ");
                if (!double.TryParse(Console.ReadLine(), out double inter))
                {
                    Console.WriteLine("Wrong input, try again...");
                    continue;
                }

                Console.WriteLine($"Result: {inter} of {num} = {(double)num * (inter / 100)}");
                break;
            }

            // TASK 3
            Console.WriteLine("\nTASK 3");

            while(true)
            {
                string resNum = "";
                for (int i = 0; i < 4; ++i)
                {
                    Console.Write($"Enter {i + 1}-th number: ");
                    char digit = Console.ReadKey().KeyChar;
                    Console.WriteLine();

                    if (digit == '\r') break;

                    if (char.IsDigit(digit)) resNum += digit;
                    else break;
                }
                if (resNum.Length == 4)
                {
                    Console.WriteLine($"Result: {resNum}");
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong input number, try again...");
                    continue;
                }
            }

            // TASK 4
            Console.WriteLine("\nTASK 4");

            while(true)
            {
                Console.Write("Enter 6-th number: ");
                if (!int.TryParse(Console.ReadLine(), out int tempNum) || tempNum.ToString().Length != 6)
                {
                    Console.WriteLine("Wrong input number, must be 6-th digits!");
                    continue;
                }

                Console.Write("Enter first dec for swap: ");
                if (!int.TryParse(Console.ReadLine(), out int tempF) || tempF < 1 || tempF > 6)
                {
                    Console.WriteLine("Wrong input first dec, must be 1-6!");
                    continue;
                }

                Console.Write("Enter second dec for swap: ");
                if (!int.TryParse(Console.ReadLine(), out int tempS) || tempS < 1 || tempS > 6)
                {
                    Console.WriteLine("Wrong input second dec, must be 1-6!");
                    continue;
                }

                string tempStr = tempNum.ToString();
                char[] arr = tempStr.ToCharArray();

                int f = tempF - 1;
                int s = tempS - 1;

                (arr[f], arr[s]) = (arr[s], arr[f]);

                string res = new string(arr);
                Console.WriteLine($"Result after swap {arr[s]} and {arr[f]}: {res}");
                break;
            }

            // TASK 5
            Console.WriteLine("\nTASK 5");

            while (true)
            {
                Console.Write("Emter date, format(dd.mm.yyyy): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime dt))
                {
                    Console.WriteLine("Wrong input date, try again...");
                    continue;
                }

                string season;
                int month = dt.Month;

                if (month == 1 || month == 2 || month == 12) season = "Winter";
                else if (month == 3 || month == 4 || month == 5) season = "Spring";
                else if (month == 6 || month == 7 || month == 8) season = "Summer";
                else if (month == 9 || month == 10 || month == 11) season = "Autumn";
                else season = "Unknown";

                Console.WriteLine($"Result: Season: {season} Day: {dt.DayOfWeek} Full date: {dt.Date}");
                break;
            }

            // TASK 6
            Console.WriteLine("\nTASK 6");

            while (true)
            {
                Console.Write("Select type:\n" +
                    "1. Celsiy\n" +
                    "2. Farengeyt\n");
                Console.Write("Choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Wrong choice, try again...");
                    continue;
                }

                string mod = (choice == 1 ? "Celsiy" : "Farengeyt");
                Console.Write($"Enter {mod} value: ");
                if (!int.TryParse(Console.ReadLine(), out int val))
                {
                    Console.WriteLine("Wrong value, need integer, try again...");
                    continue;
                }

                double res;
                if (choice == 1)
                {
                    res = ((double)val * 1.8f) + 32f;
                }
                else res = ((double)val - 32f) / 1.8f;

                Console.WriteLine($"Result convert: {val} {mod} = {res} {(choice == 1 ? "Farengeyt" : "Celsiy")}");
                break;
            }

            // TASK 7
            Console.WriteLine("\nTASK 7");

            while (true)
            {
                Console.Write("Emter start range: ");
                if (!int.TryParse(Console.ReadLine(), out int start))
                {
                    Console.WriteLine("Wrong input start");
                    continue;
                }
                Console.Write("Emter end range: ");
                if (!int.TryParse(Console.ReadLine(), out int end))
                {
                    Console.WriteLine("Wrong input end");
                    continue;
                }

                string strRes = "";
                if (start == end)
                {
                    if (start % 2 == 0) strRes += end;
                    else strRes = "Not value...";
                }
                else
                {
                    if (start > end)
                    {
                        (start, end) = (end, start);
                    }
                    for (int i = start; i <= end; ++i)
                    {
                        if (i % 2 == 0) strRes += i + " ";
                    }
                }
                Console.WriteLine($"Result: {strRes}");
                break;
            }

            // TASK 8
            Console.WriteLine("\nTASK 8");

            while (true)
            {
                Console.Write("Enter number: ");           

                if (!int.TryParse(Console.ReadLine(), out int baseNum))
                {
                    Console.WriteLine("Wrong input, need integer");
                    continue;
                }

                int tempNum = baseNum;
                int resSum = 0;

                while (tempNum > 0)
                {
                    int digit = tempNum % 10;
                    resSum += (digit * digit * digit);
                    tempNum = tempNum / 10;
                }

                Console.WriteLine($"Result: {baseNum} is {(resSum == baseNum ? "Armstrong" : "not Armstrong")}");
                break;
            }

            // TASK 9
            Console.WriteLine("\nTASK 9");

            while (true)
            {
                Console.Write("Enter number: ");
                if (!int.TryParse(Console.ReadLine(), out int baseNum))
                {
                    Console.WriteLine("Wrong input, only integer...");
                    continue;
                }

                int res = 0;
                for (int i = 1; i < baseNum / 2; ++i)
                {
                    if (baseNum % i == 0) res += i; 
                }

                Console.WriteLine($"Result: number {baseNum} is {(baseNum == res ? "Ideal" : "not Ideal")}");
                break;
            }
        }                        
    }
}




