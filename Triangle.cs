namespace Labb3_Polymorfism
{
    internal class Triangle : Geometry
    {
        double SideA { get; set; }
        double SideB { get; set; }
        double SideC { get; set; }

        // Constructor with specified sides
        public Triangle(double sideA, double sideB, double sideC)
        {
            if (sideA > 0 && sideB > 0 && sideC > 0)
            {
                SideA = sideA;
                SideB = sideB;
                SideC = sideC;
            }
            else
            {
                SideA = 1.0;
                SideB = 1.0;
                SideC = 1.0;
            }
        }

        // Basic constructor with default sides
        public Triangle()
        {
            SideA = 1.0;
            SideB = 1.0;
            SideC = 1.0;
        }

        // Override method to calculate the area of the triangle
        public override double Area()
        {
            double semi = (SideA + SideB + SideC) / 2;
            double area = Math.Sqrt(semi * (semi - SideA) * (semi - SideB) * (semi - SideC));
            area = Math.Round(area, 2);
            Console.WriteLine($"Area of Triangle: {area}");
            return area;
        }

        // Override method to calculate the circumference of the triangle
        public override double Circumference()
        {
            double circumference = Math.Round(SideA + SideB + SideC, 2);
            Console.WriteLine($"Circumference of Triangle: {circumference}");
            return circumference;
        }
    }
}
