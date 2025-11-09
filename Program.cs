namespace Labb3_Polymorfism
{
    internal class Program
    {
        // The list can hold any shape that inherits from Geometry
        public static List<Geometry> Shapes = [];

        static void Main(string[] args)
        {
            Console.Title = "Geometry Shape Calculator";
            int choice = -1;

            while (choice != 0)
            {
                DisplayMenu();
                choice = MenuChoice();

                if (choice > 0)
                {
                    DisplayShapes();
                    Restart();
                }
            }
        }

        // Method to display menu
        public static void DisplayMenu()
        {
            Console.WriteLine("Choose a shape to create:\n" +
                "1. Circle\n" +
                "2. Rectangle\n" +
                "3. Square\n" +
                "4. Triangle\n" +
                "0. Exit\n");
        }

        // Method to choose menu option
        public static int MenuChoice()
        {
            int choice = GetChoice();

            switch (choice)
            {
                case 1:
                    CreateCircle();
                    break;
                case 2:
                    CreateRectangle();
                    break;
                case 3:
                    CreateSquare();
                    break;
                case 4:
                    CreateTriangle();
                    break;
                case 0:
                    Console.WriteLine("Exiting the program.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            return choice;
        }

        // Method to create a Circle and add to Shapes list
        public static void CreateCircle()
        {
            Console.Write("Please write a radius for your circle: ");
            double radius = GetDouble();

            Geometry shape = new Circle(radius);
            Shapes.Add(shape);
        }

        // Method to create a Rectangle and add to Shapes list
        public static void CreateRectangle()
        {
            Console.Write("Please write the length of your rectangle: ");
            double length = GetDouble();

            Console.Write("Please write the width of your rectangle: ");
            double width = GetDouble();

            Geometry shape = new Rectangle(length, width);
            Shapes.Add(shape);
        }

        // Method to create a Square and add to Shapes list
        public static void CreateSquare()
        {
            Console.Write("Please write the side length of your square: ");
            double sideLength = GetDouble();

            Geometry shape = new Square(sideLength);
            Shapes.Add(shape);
        }

        // Method to create a Triangle and add to Shapes list
        public static void CreateTriangle()
        {
            Console.Write("Please write the length of side A of your triangle: ");
            double sideA = GetDouble();

            Console.Write("Please write the length of side B of your triangle: ");
            double sideB = GetDouble();

            Console.Write("Please write the length of side C of your triangle: ");
            double sideC = GetDouble();

            Geometry shape = new Triangle(sideA, sideB, sideC);
            Shapes.Add(shape);
        }

        // Method to display areas and circumferences of all shapes
        public static void DisplayShapes()
        {
            // Each shape uses its own overridden Area and Circumference methods
            foreach (var shape in Shapes)
            {
                shape.Area();
                shape.Circumference();
                Console.WriteLine();
            }
        }

        // Helper method to restart the console
        public static void Restart()
        {
            Console.Write("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        // Helper method to get user choice
        public static int GetChoice()
        {
            Console.Write("> ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine();
                return choice;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return GetChoice();
            }
        }

        // Helper method to get double input
        public static double GetDouble()
        {
            if (double.TryParse(Console.ReadLine(), out double choice))
            {
                Console.WriteLine();
                return choice;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return GetDouble();
            }
        }
    }
}
