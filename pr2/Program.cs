using System;

class Rectangle
{
    private double width;
    private double height;

    public Rectangle()
    {
        width = 2.0;
        height = 2.0;
    }

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public Rectangle(Rectangle re)
    {
        width = re.width;
        height = re.height;

    }


    public double GetArea()
    {
        return width * height;
    }


    public void Display()
    {
        Console.WriteLine($"Ширина прямоугольника = {width}, высота прямоугольника = {height}, площадь прямоугольника = {GetArea()}");
    }


    ~Rectangle()
    {
        Console.WriteLine("Очистка");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Конструктор по умолчанию");
        Rectangle r1 = new Rectangle();
        r1.Display();

        Console.WriteLine("\nКонструктор с параметрами");
        Rectangle r2 = new Rectangle(5, 10);
        r2.Display();

        Console.WriteLine("\nКонструктор копирования");
        Rectangle r3 = new Rectangle(r2);
        r3.Display();

        Console.WriteLine("\nКонец");
    }
}