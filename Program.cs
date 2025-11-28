namespace Program
{
    class String
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Enter something to reverse it:");
            var input = Console.ReadLine();
            char[] c = input.ToCharArray();
            Array.Reverse(c);
            System.Console.WriteLine(string.Join("", c));
        }

    }
}