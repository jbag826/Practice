namespace Day1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num, inp;
            string sinp;

            Random rnd = new Random();
            num = rnd.Next(1, 100);

            while (true)
            {
                Console.Write("숫자를 입력하세요: ");
                sinp = Console.ReadLine();
                if (!int.TryParse(sinp, out inp))
                {
                    Console.WriteLine("정수가 아니잖아");
                    continue;
                } 
                else if (inp < 1 || inp > 100)
                {
                    Console.WriteLine("1~100만 입력해");
                    continue;
                }

                if (inp < num)
                {
                    Console.WriteLine("Up");
                }
                else if (inp > num)
                {
                    Console.WriteLine("Down");
                }
                else
                {
                    Console.WriteLine("맟춤");
                    break;
                }
            }
        }
    }
}
