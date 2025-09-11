namespace BasisProgrammeringConsoleBasics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //these will be written on seperate lines, as WriteLine adds a linebreak
            Console.WriteLine("Line 1");
            Console.WriteLine("Line 2");
            //these will be written on the same line! (no linebreak using Write)
            Console.Write('a');
            Console.Write("hello");
            //manually adding a linebreak!
            Console.Write("\n");

            //writing a single line using both Write and WriteLine
            Console.WriteLine("combi");
            Console.Write("ned");
            Console.Write(" string using both writeline and write\n");
            Console.ReadKey();
        }
    }
}
