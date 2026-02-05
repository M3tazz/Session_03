using System.Numerics;
using System.Text;

namespace Session_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Console.WriteLine("Enter ur number: ");
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine((x % 3 == 0 && x % 4 == 0) ? "Yes" : "No");
            #endregion

            #region Question 2
            //Console.WriteLine("Enter ur number: ");
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine((x < 0) ? "negative" : "positive");
            #endregion

            #region Question 3
            //Console.WriteLine("Enter ur numbers: ");
            //StringBuilder sb = new StringBuilder();
            //sb.AppendLine(Console.ReadLine());
            //int[] numbers = Array.ConvertAll(sb.ToString().Split(' '), int.Parse);
            //Console.WriteLine($"Max Element: {numbers.Max()} \nMin Element: {numbers.Min()}");
            #endregion

            #region Question 4
            //Console.WriteLine("Enter ur number: ");
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine(x % 2 ==0 ? "Even" : "Odd");
            #endregion

            #region Question 5
            //Console.WriteLine("Enter ur Char: ");
            //char x = char.Parse(Console.ReadLine());
            //Console.WriteLine("aieou".Contains(x) ? "Vowel" : "Consonant");
            #endregion

            #region Question 6
            //Console.WriteLine("Enter ur number: ");
            //int x = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= x; i++)
            //    Console.Write(i+" ");
            #endregion

            #region Question 7
            //Console.WriteLine("Enter ur number: ");
            //int x = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 12; i++)
            //    Console.Write(i*x + " ");

            #endregion

            #region Question 8
            //Console.WriteLine("Enter ur number: ");
            //int x = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= x; i+=2)
            //    Console.Write(i + " ");
            #endregion

            #region Question 9
            //Console.WriteLine("Enter ur numbers: ");
            //int x = int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //int z=1;
            //for (; y != 0; y--)z *= x;
            //Console.WriteLine(z);
            //Console.WriteLine(Math.Pow(x,y)); solution with built in function
            #endregion

            #region Question 10
            //Console.Write("Enter ur grades: ");
            //StringBuilder sb = new StringBuilder();
            //sb.Append(Console.ReadLine());
            //int[] grades = Array.ConvertAll(sb.ToString().Split(' '), int.Parse);
            //int total = 0 , average , percentage;
            //foreach (int i in grades)
            //    total += i;
            //average = total / grades.Length;
            //percentage = (total * 100) / (grades.Length * 100);
            //Console.WriteLine($"Total = {total}\nAverage = {average}\nPercentage = {percentage}");
            #endregion

            #region Question 11
            //Console.Write("Enter month number: ");
            //int month = int.Parse(Console.ReadLine());

            //int days;

            //switch (month)
            //{
            //    case 1:  // january
            //    case 3:  // march
            //    case 5:  // may
            //    case 7:  // july
            //    case 8:  // august
            //    case 10: // october
            //    case 12: // december
            //        days = 31;
            //        break;

            //    case 4:  // april
            //    case 6:  // june
            //    case 9:  // september
            //    case 11: // november
            //        days = 30;
            //        break;

            //    case 2:  // february
            //        days = 28;
            //        break;

            //    default:
            //        Console.WriteLine("Invalid month number");
            //        return;
            //}
            //Console.WriteLine($"Days in Month: {days}");
            #endregion

            #region Question 12
            //Console.Write("Enter first number: ");
            //double num1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter operator: ");
            //char op = char.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //double num2 = double.Parse(Console.ReadLine());

            //double result;

            //switch (op)
            //{
            //    case '+':
            //        result = num1 + num2;
            //        break;

            //    case '-':
            //        result = num1 - num2;
            //        break;

            //    case '*':
            //        result = num1 * num2;
            //        break;

            //    case '/':
            //        if (num2 != 0)
            //            result = num1 / num2;
            //        else
            //        {
            //            Console.WriteLine("Cannot divide by zero");
            //            return;
            //        }
            //        break;

            //    default:
            //        Console.WriteLine("Invalid operator");
            //        return;
            //}

            //Console.WriteLine($"Result = {result}");
            #endregion

            #region Question 13 
            //Console.Write("Enter ur string: ");
            //string x = Console.ReadLine();

            //StringBuilder sb = new StringBuilder();

            //for (int i = x.Length - 1; i >= 0; i--)
            //    sb.Append(x[i]);
            //Console.WriteLine($"Reversed string: {sb}");
            #endregion

            #region Question 14
            //Console.WriteLine("Enter ur number: ");
            //int num = int.Parse(Console.ReadLine());
            //string reversed = new string(num.ToString().Reverse().ToArray());
            //Console.WriteLine($"Reversed number: {reversed}");
            #endregion

            #region Question 15
            //Console.Write("Input starting number of range: ");
            //int start = int.Parse(Console.ReadLine());

            //Console.Write("Input ending number of range: ");
            //int end = int.Parse(Console.ReadLine());

            //Console.WriteLine($"The prime numbers between {start} and {end} are:");

            //for (int num = start; num <= end; num++){
            //    if (IsPrime(num))
            //        Console.Write(num + " ");
            //}
            //static bool IsPrime(int n)
            //{
            //    if (n < 2)
            //        return false;
            //    for (int i = 2; i * i <= n; i++){
            //        if (n % i == 0)
            //            return false;
            //    }
            //    return true;
            //}
            #endregion

            #region Question 16
            //Console.Write("Enter a number to convert: ");
            //int num = int.Parse(Console.ReadLine());

            //int n = num;
            //int binary = 0;
            //int place = 1;

            //while (num > 0){
            //    int remainder = num % 2;
            //    binary += remainder * place;
            //    num /= 2;
            //    place *= 10;
            //}

            //Console.WriteLine($"The Binary of {n} is {binary}");
            #endregion

            #region Question 17
            //Console.Write("Enter x1: ");
            //double x1 = double.Parse(Console.ReadLine());
            //Console.Write("Enter y1: ");
            //double y1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter x2: ");
            //double x2 = double.Parse(Console.ReadLine());
            //Console.Write("Enter y2: ");
            //double y2 = double.Parse(Console.ReadLine());

            //Console.Write("Enter x3: ");
            //double x3 = double.Parse(Console.ReadLine());
            //Console.Write("Enter y3: ");
            //double y3 = double.Parse(Console.ReadLine());

            //if ((x2 - x1) * (y3 - y1) == (y2 - y1) * (x3 - x1))
            //    Console.WriteLine("The points lie on a straight line.");
            //else
            //    Console.WriteLine("The points do NOT lie on a straight line.");
            #endregion

            #region Question 18
            //Console.Write("Enter time taken by the worker (in hours): ");
            //double time = double.Parse(Console.ReadLine());

            //if (time >= 2 && time <= 3)
            //    Console.WriteLine("Worker is highly efficient.");
            //else if (time > 3 && time <= 4)
            //    Console.WriteLine("Worker should increase speed.");
            //else if (time > 4 && time <= 5)
            //    Console.WriteLine("Worker will be provided with training to enhance speed.");
            //else if (time > 5)
            //    Console.WriteLine("Worker is required to leave the company.");
            //else
            //    Console.WriteLine("Invalid time entered.");
            #endregion

            #region Question 19
            //Console.Write("Enter the size matrix: ");
            //int n = int.Parse(Console.ReadLine());

            //for (int i = 0; i < n; i++){
            //    for (int j = 0; j < n; j++){
            //        if (i == j)
            //            Console.Write("1 ");
            //        else
            //            Console.Write("0 ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Question 20
            //Console.WriteLine("Enter ur numbers: ");
            //StringBuilder sb = new StringBuilder();
            //sb.Append(Console.ReadLine());
            //int[] numbers = Array.ConvertAll(sb.ToString().Split(' '), int.Parse);
            //int sum = 0;

            //for (int i = 0; i < numbers.Length; i++)
            //    sum += numbers[i];

            //Console.WriteLine($"The sum of all elements in the array is: {sum}");
            #endregion

            #region Question 21
            //Console.WriteLine("Enter elements of the first array:");
            //int[] arr1 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //Console.WriteLine("Enter elements of the second array:");
            //int[] arr2 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //int[] merged = new int[arr1.Length + arr2.Length];
            //for (int i = 0; i < arr1.Length; i++)
            //    merged[i] = arr1[i];
            //for (int i = 0; i < arr2.Length; i++)
            //    merged[i + arr1.Length] = arr2[i];

            //Array.Sort(merged);

            //Console.WriteLine("Merged and sorted array:");
            //foreach (int num in merged)
            //    Console.Write(num + " ");
            #endregion

            #region Question 22
            //Console.WriteLine("Enter elements of the array:");
            //int[] numbers = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //Dictionary<int, int> freq = new Dictionary<int, int>();

            //foreach (int num in numbers){
            //    if (freq.ContainsKey(num))
            //        freq[num]++;
            //    else
            //        freq[num] = 1;
            //}

            //Console.WriteLine("Frequency of each element:");
            //foreach (var pair in freq)
            //    Console.WriteLine($"{pair.Key} appears {pair.Value} times");
            #endregion

            #region Question 23
            //Console.WriteLine("Enter elements of the array:");
            //int[] numbers = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //if (numbers.Length == 0){
            //    Console.WriteLine("Array is empty.");
            //    return;
            //}

            //int max = numbers[0];
            //int min = numbers[0];

            //for (int i = 1; i < numbers.Length; i++){
            //    if (numbers[i] > max)
            //        max = numbers[i];
            //    if (numbers[i] < min)
            //        min = numbers[i];
            //}

            //Console.WriteLine($"Maximum element: {max}");
            //Console.WriteLine($"Minimum element: {min}");
            #endregion

            #region Question 24
            //Console.WriteLine("Enter elements of the array:");
            //int[] numbers = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //if (numbers.Length < 2)
            //{
            //    Console.WriteLine("Array must have at least 2 elements.");
            //    return;
            //}

            //int largest = int.MinValue;
            //int secondLargest = int.MinValue;

            //foreach (int num in numbers){
            //    if (num > largest){
            //        secondLargest = largest;
            //        largest = num;
            //    }
            //    else if (num > secondLargest && num != largest){
            //        secondLargest = num;
            //    }
            //}

            //if (secondLargest == int.MinValue)
            //    Console.WriteLine("No second largest element found (all elements might be equal).");
            //else
            //    Console.WriteLine($"The second largest element is: {secondLargest}");
            #endregion

            #region Question 25
            //Console.WriteLine("Enter elements of the array:");
            //int[] numbers = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //int n = numbers.Length;
            //int maxDistance = 0;

            //Dictionary<int, int> firstIndex = new Dictionary<int, int>();

            //for (int i = 0; i < n; i++){
            //    int num = numbers[i];
            //    if (!firstIndex.ContainsKey(num))
            //        firstIndex[num] = i;
            //    else{
            //        int distance = i - firstIndex[num] - 1;
            //        if (distance > maxDistance)
            //            maxDistance = distance;
            //    }
            //}

            //Console.WriteLine($"The longest distance between two equal elements is: {maxDistance}");
            #endregion

            #region Question 26
            //Console.WriteLine("Enter a sentence:");
            //string input = Console.ReadLine();

            //string reversed = string.Join(" ", input.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            //string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //Array.Reverse(words);
            //reversed = string.Join(" ", words);

            //Console.WriteLine(reversed);
            #endregion

            #region Question 27
            //Console.Write("Enter number of rows: ");
            //int rows = int.Parse(Console.ReadLine());

            //Console.Write("Enter number of columns: ");
            //int cols = int.Parse(Console.ReadLine());

            //int[,] arr1 = new int[rows, cols];
            //int[,] arr2 = new int[rows, cols];

            //Console.WriteLine("Enter elements of the first array:");
            //for (int i = 0; i < rows; i++)
            //{
            //    string[] inputs = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //    for (int j = 0; j < cols; j++)
            //    {
            //        arr1[i, j] = int.Parse(inputs[j]);
            //    }
            //}

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        arr2[i, j] = arr1[i, j];
            //    }
            //}

            //Console.WriteLine("Second array (copied from first array):");
            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        Console.Write(arr2[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Question 28
            //Console.WriteLine("Enter elements of the array:");
            //int[] numbers = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //Console.WriteLine("Array in reverse order:");
            //for (int i = numbers.Length - 1; i >= 0; i--)
            //    Console.Write(numbers[i] + " ");
            #endregion
        }
    }
}
