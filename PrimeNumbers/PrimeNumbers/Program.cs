using static System.Console; 

namespace PrimeNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int count = 0;
            int kth;
            int num = 2;
            int kthPrime = 0;

            Write("Enter the value of K: ");
            kth = Convert.ToInt32(ReadLine());

            while (count < kth)
            {
                int dividersCount = 0;
                for (int divisor = 1; divisor <= num; divisor++)
                {
                    if (num % divisor == 0)
                    {
                        dividersCount++;
                    }
                }

                if (dividersCount == 2)
                {
                    count++;
                    kthPrime = num; 
                }

                num++; 
            }

            WriteLine("The {0}th prime number is {1}", kth, kthPrime);
        }
                

    }
}
