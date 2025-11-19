namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continueLoop = false;

            do
            {
                Console.WriteLine("輸入true繼續迴圈;輸入false斷迴圈");
                continueLoop = Convert.ToBoolean(Console.ReadLine());
            } while (continueLoop);

        }
    }
}
