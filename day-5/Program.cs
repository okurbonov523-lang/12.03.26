// Task-1

// int FindMid(int a, int b, int c)
// {

//     if(a>b && a<c || a<b && a > c)
//     {
//         return a;
//     }
//     else if(b>a && b<c || b<a && b > c)
//     {
//         return b;
//     }
//     else
//     {
//         return c;
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(FindMid(a,b,c));

// Task-2

// string Found(int a, int b)
// {
//     if(a>0 && b > 0 || a<0 && b<0)
//     {
//         return "True";
//     }
//     else
//     {
//         return "False";
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Found(a,b));

// Task-3

// int FindMin(int a)
// {
//     int count=0;
//     for(int i=a; i>0; i /= 10)
//     {
//     count++;
//     }

//     int mid=count/2;

//     for(int i=0; i<=mid; i++)
//     {
//         a/=10;
//     }
//     return a%10+1;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(FindMin(a));

// Task-4

// using System.Runtime.CompilerServices;

// bool IsPalindrom(string str, int start, int end)
// {
//     if (start >= end)
//     {
//         return true;
//     }
//     else if(str[start] != str[end])
//     {
//         return false;
//     }
//     return IsPalindrom(str, start+1, end-1);
// }

// string text = Console.ReadLine();
// bool result = IsPalindrom(text, 0, text.Length-1);

// if (result)
// {
//     System.Console.WriteLine("Palindrom");
// }
// else
// {
//     System.Console.WriteLine("Nor palindrom");
// }

// Task-5
// int Sum(int a)
// {
//     if (a < 10)
//     {
//         return a;
//     }

//     else
//     {
//         return a%10+Sum(a/10);
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Sum(a));

// Task-6
//6
// void Return(string a,int oxir)
// {
//     if(oxir == -1)return;
//     Console.Write(a[oxir]);
//     Return(a,oxir-1);
// }
// string text = "Hello";
// Return(text,text.Length - 1);

// Task-7
// int Daraja(int a, int b)
// {
//     if (b == 0)
//     {
//         return 1;
//     }
//     if (b < 0)
//     {
//         return 1;
//     }
// return a*Daraja(a,b-1);
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Daraja(a,b));

// HomeTask

// Task-1
// int EvenCount(int n)
// {
//     int count=0;
//     for(int i=n; i>0; i/=10)
//     {
//         int b = i%10;
//         if (b % 2 == 0)
//         {
//             count++;
//         }
//     }
//     return count;
// }

// int OddCount(int n)
// {
//     int count=0;
//     for(int i=n; i>0; i/=10)
//     {
//         int b = i%10;
//         if (b % 2 != 0)
//         {
//             count++;
//         }
//     }
//     return count;
// }

// int ZeroCount(int n)
// {
//     int count= 0;
//     for(int i=n; i>0; i/=10)
//     {
//         int b=i%10;
//         if (b == 0)
//         {
//             count++;
//         }
//     }
//     return count;
// }
// int DigitCount(int n)
// {
//     int count = 0;
//     for(int i=n; i>0; i/=10)
//     {
//         count++;
//     }
//     return count;
// }

// int MinDigit(int n)
// {
//     int min=9;
//     for(int i=n; i>0; i /= 10)
//     {
//         int b= i%10;
//         if(b<min) min=b;
//     }
//     return min;
// }

// int MaxDigit(int n)
// {
//     int max=0;
//     for(int i=n; i>0; i /= 10)
//     {
//         int b= i%10;
//         if(b>max) max=b;
//     }
//     return max;
// }
// int SumDigit(int n)
// {
//     int sum=0;
//     for(int i=n; i>0; i/=10)
//     {
//         sum+=i%10;
//     }
//     return sum;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine($"Even: {EvenCount(a)}");
// System.Console.WriteLine($"Odd: {OddCount(a)}");
// System.Console.WriteLine($"Zeros: {ZeroCount(a)}");
// System.Console.WriteLine($"Digits: {DigitCount(a)}");
// System.Console.WriteLine($"Min: {MinDigit(a)}");

// System.Console.WriteLine($"Max: {MaxDigit(a)}");

// System.Console.WriteLine($"Sum of Digits: {SumDigit(a)}");



// Task-2

// char CheckGrade(int grade)
// {
//     if(grade>=90 || grade >= 100)
//     {
//         return 'A';
//     }
//     else if(grade>=80 || grade >= 89)
//     {
//         return 'B';
//     }
//     else if(grade>=70 || grade >= 79)
//     {
//         return 'C';
//     }
//     else if(grade>=60 || grade >= 69)
//     {
//         return 'D';
//     }
//     else
//     {
//         return 'F';
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(CheckGrade(a));

// Task-3

//   int n = Convert.ToInt32(Console.ReadLine());
//         string[] parts = Console.ReadLine().Split();

//         int pos = 0, neg = 0, zero = 0, even = 0, odd = 0;
//         int max = int.MinValue, min = int.MaxValue, sum = 0;

//         for (int i = 0; i < n; i++)
//         {
//             int num = Convert.ToInt32(parts[i]);

//             if (num > 0) pos++;
//             else if (num < 0) neg++;
//             else zero++;

//             if (num % 2 == 0) even++;
//             else odd++;

//             if (num > max) max = num;
//             if (num < min) min = num;

//             sum += num;
//         }

//         Console.WriteLine("Negative = " + neg);
//         Console.WriteLine("Positive = " + pos);
//         Console.WriteLine("Zeros = " + zero);
//         Console.WriteLine("Even = " + even);
//         Console.WriteLine("Odd = " + odd);
//         Console.WriteLine("Max = " + max);
//         Console.WriteLine("Min = " + min);
//         Console.WriteLine("Sum of Digits = " + sum);

// Task-4

//  int n = Convert.ToInt32(Console.ReadLine());
//         string[] parts = Console.ReadLine().Split();

//         for (int i = 0; i < n; i += 2)
//         {
//             Console.Write(parts[i] + " ");
//         }


// Task-5
// int n = Convert.ToInt32(Console.ReadLine());
// string[] parts = Console.ReadLine().Split();
// int[] nums = new int[n];

// for (int i = 0; i < n; i++)
// {
//     nums[i] = Convert.ToInt32(parts[i]);
// }

// int count = 0;
// for (int i = 1; i < n; i++)
// {
//     if (nums[i] > nums[i - 1]) count++;
// }

// Console.WriteLine(count);

// Task-6

// int n = Convert.ToInt32(Console.ReadLine());
// string[] parts = Console.ReadLine().Split();
// int[] nums = new int[n];

// for (int i = 0; i < n; i++)
// {
//     nums[i] = Convert.ToInt32(parts[i]);
// }

// for (int i = 0; i < n; i++)
// {
//     for (int j = i + 1; j < n; j++)
//     {
//         if (nums[i] == nums[j])
//         {
//             Console.Write(nums[i] + " ");
//             break;
//         }
//     }
// }

// Task-7

// System.Console.Write("From = ");
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("To = ");
// int b = Convert.ToInt32(Console.ReadLine());

// for(int i=a; i <= b; i++)
// {
//     System.Console.WriteLine("=============");
//     for(int j=1; j<=10; j++)
//     {
//         System.Console.WriteLine(i+ "x" + j + "=" + (i*j));
//     }
// }
// System.Console.WriteLine("===============");


// Task-9

// Console.Write("Input the base value : ");
// int x = Convert.ToInt32(Console.ReadLine());
// Console.Write("Input the exponent : ");
// int y = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine("The value of " + x + " to the power of " + y + " is : " + Power(x, y));

// int Power(int x, int y)
// {
//     if (y == 0) return 1;
//     return x * Power(x, y - 1);
// }

// Task-10

// int Fibonacci(int n)
// {
//     if (n == 0)
//     {
//         return 0;
//     }
//     if(n==1) return 1;
//     else
//     {
//         return Fibonacci(n-1)+Fibonacci(n-2);
//     }
// }
// System.Console.Write("Input number of terms for the Fibonacci series : ");
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine($"The Fibonacci series of {a} terms is : ");
// for(int i=0; i<a; i++)
// {
//     System.Console.Write(Fibonacci(i)+" ");
// }