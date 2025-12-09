using System;

namespace Uppgift_5._11_array
{
    class Program
{
    static void Main()
    {
        int[] tal = { 12345, 45561, 15451, 64132423, 4524 };

        for (int i = 0; i < tal.Length; i++)
        {
            int mindre = 0;
            int större = 0;

            for (int j = 0; j < tal.Length; j++)
            {
                if (tal[i] > tal[j])
                    mindre++;
                else if (tal[i] < tal[j])
                    större++;
            }

            if (mindre < tal.Length / 2.0 && större < tal.Length / 2.0)
            {
                Console.WriteLine($"Medianen är {tal[i]}");
                break;
            }
        }
    }
}
}
