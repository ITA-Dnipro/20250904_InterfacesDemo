namespace _20250904_InterfacesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                IContainer<int> emptyRef = null;

                Print(emptyRef);

                IntContainer c1 = new IntContainer(12, -8, 123, -321);

                Console.WriteLine("c1:");
                Print(c1);

                int[] source = new int[] { 3, 1, 35, 45 };

                IntContainer c2 = new IntContainer(source);
                Console.WriteLine("c2:");
                Print(c2);

                source[1] = 2;

                Console.WriteLine("c2:");
                Print(c2);

                DoubleContainer c3 = new DoubleContainer();

                Console.WriteLine("c3:");
                Print(c3);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            {
                IContainer<int> emptyRef = null;

                Print(emptyRef);

                Container<int> c1 = new Container<int>(12, -8, 123, -321);

                Console.WriteLine("c1:");
                Print(c1);

                int[] source = new int[] { 3, 1, 35, 45 };

                Container<int> c2 = new Container<int>(source);
                Console.WriteLine("c2:");
                Print(c2);

                source[1] = 2;

                Console.WriteLine("c2:");
                Print(c2);

                Container<double> c3 = new Container<double>(12.12, -3.1, 9.34);

                Console.WriteLine("c3:");
                Print(c3);
            }

            C1.MyClass obj = new C1.MyClass();

            I1.MyClass obj2 = new I1.MyClass();
        }

        // interface using
        // c - параметр (змінна), тип якої визначає інтерфейс
        //     ІНТЕРФЕЙСНЕ ПОСИЛАННЯ 
        public static void Print<T>(IContainer<T> c)
        {
            // validation
            if (c == null)
            {
                Console.WriteLine("<Empty>");
                return;
            }

            for (int i = 0; i < c.Size; i++)
            {
                Console.Write($"{c[i]} ");
            }
            Console.WriteLine();
        }
    }
}
