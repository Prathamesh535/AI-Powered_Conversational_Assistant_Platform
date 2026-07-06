using System;

namespace COE.AI.Patcher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var isExit = false;
            while (!isExit)
            {
                Console.WriteLine("Enter the name of the patch. Type 'exit' to exit.");
                var input = Console.ReadLine();

                if (input.ToLowerInvariant() == "exit")
                {
                    isExit = true;
                }
                else
                {
                    new Patcher().Execute(input);
                }
            }

            Console.WriteLine("Press [ENTER] to continue.");
            Console.ReadLine();
        }
    }
}
