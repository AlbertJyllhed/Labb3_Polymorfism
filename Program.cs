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
            Console.WriteLine("Choose a shape to create:");
            Console.WriteLine("1. Circle");
            Console.WriteLine("2. Rectangle");
            Console.WriteLine("3. Square");
            Console.WriteLine("4. Triangle");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
        }

        // Method to choose menu option
        public static int MenuChoice()
        {
            int choice = GetChoice();

            switch (choice)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                    CreateShape(choice);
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

        // Method to create shape based on user choice
        public static void CreateShape(int type)
        {
            // Each shape can be created as a Geometry type because it is the base class
            Geometry shape;

            if (type == 1)
            {
                Console.Write("Please write a radius for your circle: ");
                double radius = GetDouble();
                shape = new Circle(radius);
            }
            else if (type == 2)
            {
                Console.Write("Please write the length of your rectangle: ");
                double length = GetDouble();
                Console.Write("Please write the width of your rectangle: ");
                double width = GetDouble();
                shape = new Rectangle(length, width);
            }
            else if (type == 3)
            {
                Console.Write("Please write the side length of your square: ");
                double sideLength = GetDouble();
                shape = new Square(sideLength);
            }
            else
            {
                Console.Write("Please write the length of side A of your triangle: ");
                double sideA = GetDouble();
                Console.Write("Please write the length of side B of your triangle: ");
                double sideB = GetDouble();
                Console.Write("Please write the length of side C of your triangle: ");
                double sideC = GetDouble();
                shape = new Triangle(sideA, sideB, sideC);
            }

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
