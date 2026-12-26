using System;

namespace Program
{
    
    class Program
    {
        static void Main(String[] args)
        {
            
            for (int i = 1; i <= 20; i++)
            {
                for (int j = 1; j <= 20; j++)
                {   
                    if (i * j > 99)
                    {
                        Console.Write(" {0}", j * i);
                    } else if (i * j > 9)
                    {
                        Console.Write("  {0}", i * j);
                    } else
                    {
                        Console.Write("   {0}", i * j);
                    }
                }
                Console.WriteLine();
            }

        }
    }
}