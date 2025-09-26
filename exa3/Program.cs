namespace exa3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            Console.WriteLine("eter number");
            int.TryParse(Console.ReadLine(), out int number);
            if (number % 3 == 0 && number % 4 == 0) 
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");
            }
            #endregion

            #region 2
            Console.WriteLine("Enter an integer");
            int.TryParse(Console.ReadLine(), out int number1);
            if (number1 < 0)
            {
                Console.WriteLine("negative");
            }
            else
            {
                Console.WriteLine("positive");
            }

            #endregion

            #region 3
            int[] number2 = new int[3];
            Console .WriteLine("enter 1 number");
            int.TryParse(Console.ReadLine(), out  number2[0]);
            Console.WriteLine("enter 2 number");
            int.TryParse(Console.ReadLine(), out  number2[1]);
            Console.WriteLine("enter 3 number");
            int.TryParse(Console.ReadLine(), out  number2[2]);
            Array.Sort(number2);
            Console.WriteLine($"min :" + number2[0]);
            Console.WriteLine($"max :" + number2[2]);










            #endregion

            #region 4
            Console.WriteLine("eter number");
            int.TryParse(Console.ReadLine(), out int number4);
            if (number % 2==0)
            {
                Console.WriteLine("even");
            }
            else
            {
                Console.WriteLine("odd");
            }
            #endregion

            #region 5
            Console.WriteLine("eter char");
            char.TryParse(Console.ReadLine().ToLower(), out char ch);
            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            {
                Console.WriteLine("vowel");
            }
            else
            {
                Console.WriteLine("consonant");
            }
            #endregion

            #region 6
            Console.WriteLine("enter number");
            int.TryParse(Console.ReadLine(), out int number6);
            for (int i = 1; i <= number6; i++)
            {
                Console.WriteLine(i);
            }
            #endregion

            #region 7
            Console.WriteLine("enter number7");
            int.TryParse(Console.ReadLine(), out int number7);
            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine(number7*i);
            }
            #endregion

            #region 8
            Console.WriteLine("enter number8");
            int.TryParse(Console.ReadLine(), out int number8);
            for (int i = 2; i <= number8; i+=2)
            {
                Console.WriteLine(i);
            }
            #endregion

            #region 9
            Console.WriteLine("enter nnumber9");
                int.TryParse(Console.ReadLine(),out int number9);
            Console.WriteLine("enter exponent");
            int.TryParse(Console.ReadLine(), out int exponent);
            int p = 1;
            for(int i=1;i<=exponent;i++)
            {
                p *= number9;
            }
            Console.WriteLine($"out:{p}");
            #endregion

            #region 10
            int total = 0;

            Console.Write("Enter mark subject 1: ");
            int.TryParse(Console.ReadLine(), out int mark1);
            total += mark1;

            Console.Write("Enter mark subject 2: ");
            int.TryParse(Console.ReadLine(), out int mark2);
            total += mark2;

            Console.Write("Enter mark subject 3: ");
            int.TryParse(Console.ReadLine(), out int mark3);
            total += mark3;

            Console.Write("Enter mark subject 4: ");
            int.TryParse(Console.ReadLine(), out int mark4);
            total += mark4;

            Console.Write("Enter mark subject 5: ");
            int.TryParse(Console.ReadLine(), out int mark5);
            total += mark5;

            double average = total / 5.0;
            double percentage = (total / 500.0) * 100;

            Console.WriteLine($"Total marks = {total}");
            Console.WriteLine($"Average Marks = {average:F2}");
            Console.WriteLine($"Percentage = {percentage:F2}%");
            #endregion
            #region 11
            Console.Write("Enter month number (1-12): ");
            int.TryParse(Console.ReadLine(), out int month);

            switch (month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    Console.WriteLine("Days in Month: 31");
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    Console.WriteLine("Days in Month: 30");
                    break;
                case 2:
                    Console.WriteLine("Days in Month: 28 or 29 (leap year)");
                    break;
                default:
                    Console.WriteLine("Invalid month number!");
                    break;
            }
            #endregion

            #region 11
            Console.Write("Enter month number (1-12): ");
            int.TryParse(Console.ReadLine(), out int month1);

            if (month == 1 || month == 3 || month == 5 || month == 7 ||
                month == 8 || month == 10 || month == 12)
            {
                Console.WriteLine("Days in Month: 31");
            }
            else if (month == 4 || month == 6 || month == 9 || month == 11)
            {
                Console.WriteLine("Days in Month: 30");
            }
            else if (month == 2)
            {
                Console.WriteLine("Days in Month: 28 or 29 (leap year)");
            }
            else
            {
                Console.WriteLine("Invalid month number!");
            }

            #endregion

            #region 12
            Console.WriteLine("Calculator");
            Console.WriteLine("enter frist number");
            int.TryParse(Console.ReadLine(), out int num1);
            Console.WriteLine("Enter operator");
            char.TryParse(Console.ReadLine(), out char operation);
            Console.WriteLine("enter second number");
            int.TryParse(Console.ReadLine(), out int num2);
            double result = 0;
            if (operation == '+')
            {
                result = num1 + num2;
            }
            else if (operation == '-')
            {
                result = num1 - num2;
            }
            else if (operation == '*')
            {
                result = num1 * num2;
            }
            else if (operation == '/')
            {
                result = num1 / num2;
            }
            else
            {
                Console.WriteLine("Invalid operator");
            }
            Console.WriteLine($"Result: {result}");
            #endregion

            #region 13
            Console.WriteLine("enter strig");
            string text = Console.ReadLine();
            string r = " ";
            for (int i = text.Length - 1; i >= 0; i--)
            {
                r += text[i];
            }
             Console.WriteLine("Reversed string: " + r);
            #endregion

            #region 14
            Console.Write("Enter an integer to reverse: ");
            int.TryParse(Console.ReadLine(), out int num14);

            int reversedNum = 0;

            while (num14 != 0)
            {
                int digit = num14 % 10;
                reversedNum = reversedNum * 10 + digit;
                num14 /= 10;
            }

            Console.WriteLine("Reversed number: " + reversedNum);
            #endregion

            #region 15
            Console.Write("Enter a number to check if it is prime: ");
            int.TryParse(Console.ReadLine(), out int num);

            if (num == 2 || num == 3 || num == 5 || num == 7)
            {
                Console.WriteLine($"{num} is a prime number.");
            }
            else
            {
                Console.WriteLine($"{num} might be a prime number (check manually).");
            }
            #endregion

            #region 18
            Console.Write("Enter the number of hours taken to complete the task: ");
            double.TryParse(Console.ReadLine(), out double hours);

            if (hours >= 2 && hours < 3)
            {
                Console.WriteLine("Highly efficient");
            }
            else if (hours >= 3 && hours < 4)
            {
                Console.WriteLine("You need to improve your speed");
            }
            else if (hours >= 4 && hours <= 5)
            {
                Console.WriteLine("You need training to improve your speed");
            }
            else if (hours > 5)
            {
                Console.WriteLine("You need to leave the company");
            }
            else
            {
                Console.WriteLine("Invalid input or unrealistic time");
            }
            #endregion

            #region 19
            Console.WriteLine("Enter the size of the identity matrix (n): ");
            int.TryParse(Console.ReadLine(), out int n);

            for (int i = 0; i < n; i++) 
            {
                for (int j = 0; j < n; j++) 
                {
                    if (i == j)
                    {
                        Console.WriteLine("1 ");
                    }
                    else
                    {
                        Console.WriteLine("0 ");
                    }
                }
                Console.WriteLine(); 
            }
            #endregion

            #region 20
            Console.WriteLine("Enter the number of elements in the array: ");
            int.TryParse(Console.ReadLine(), out int size);

            int[] numbers = new int[size];
            int sum = 0;

            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Enter element {i + 1}: ");
                int.TryParse(Console.ReadLine(), out numbers[i]);
                sum += numbers[i];
            }

            Console.WriteLine("Sum of all elements = " + sum);
            #endregion

            #region 23
            Console.WriteLine("Enter the size of the array: ");
            int.TryParse(Console.ReadLine(), out int size1);

            int[] arr = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            int max = arr[0];
            int min = arr[0];

            for (int i = 1; i < size; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }
                if (arr[i] < min)
                {
                    min = arr[i];
                }
            }

            Console.WriteLine($"Maximum element = {max}");
            Console.WriteLine($"Minimum element = {min}");
            #endregion

            #region 24
            Console.Write("Enter the size of the array: ");
            int.TryParse(Console.ReadLine(), out int size2);

            int[] arr1 = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            int max1 = int.MinValue;
            int secondMax = int.MinValue;

            for (int i = 0; i < size; i++)
            {
                if (arr[i] > max)
                {
                    secondMax = max;
                    max = arr[i];
                }
                else if (arr[i] > secondMax && arr[i] < max)
                {
                    secondMax = arr[i];
                }
            }

            if (secondMax == int.MinValue)
            {
                Console.WriteLine("There is no second largest element.");
            }
            else
            {
                Console.WriteLine($"Second largest element = {secondMax}");
            }
            #endregion

            #region 26
            Console.WriteLine("Enter a sentence: ");
            string input = Console.ReadLine();

            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Array.Reverse(words);

            string reversedSentence = string.Join(" ", words);

            Console.WriteLine("Reversed: " + reversedSentence);
            #endregion

            #region 27
            Console.WriteLine("Enter the number of elements in the array: ");
            int.TryParse(Console.ReadLine(), out int size3);

            int[] arr3 = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Enter element {i + 1}: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            Console.WriteLine("Array in reverse order:");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            #endregion

        }
    }
}
