
//namespace ConsoleApp10
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            GameCharacter character = new GameCharacter();
//            character.ShowInfo();
//        }
//    }
//}


//
//}



//class Program
//{
//    static void Main(string[] args)
//    {
//        GameCharacter hero = new GameCharacter();
//        GameCharacter yozh= new GameCharacter("Йожик", 8);
//        GameCharacter belka = new GameCharacter("Бэлка", 4);
//        hero.ShowInfo();
//        yozh.ShowInfo();
//        belka.ShowInfo();
//    }
//}


namespace ConsoleApp10
{
    class Program
    {
        static void Main(string[] args)
        {
            Point point = new Point(2);
            point.Show();
        }
    }
}
    class Point
        {
            public int X;
            public int Y;

            public void Show()
            {
                Console.WriteLine($"Точка: ({X}, {Y})");
            }
            //метод: вычисление растояния до начала координат
            public double DistanceToOrigin()
            {
                return Math.Sqrt(X * Y + Y * Y);
            }
            ////конструктор по умолчанию (точка в начале)
            //public Point() {
            //    x = 0;
            //    y = 0;
            //}
            public Point(int x)
            {
                X = x;
                Y = 0;
            }
        }