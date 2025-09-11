namespace BasisProgrammeringConsoleBasics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //chaning background colur
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Whoa Such darkgreen");
            //resetting console background color
            Console.ResetColor();
            //Setting font color to yellow
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Yellow text! Yei");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("press any key to hear an error sound");
            Console.ReadKey();
            Console.Beep();

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.Write("one color, ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.Write("two color , ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Write("ha ha ha\n");
            Console.ResetColor();
            Console.ReadKey();

        }
    }
}
