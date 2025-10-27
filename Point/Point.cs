using System;

namespace Point
{
	public class Point
	{
		//double x;
		//double y;

		//public double X
		//{
		//	get
		//	{
		//		return x;
		//	}
		//	set
		//	{
		//		if (value>100) value = 100;
		//		x = value;
		//	}
		//}
		//public double Y
		//{
		//	get
		//	{
		//		return y;
		//	}
		//	set
		//	{
		//		if(value>100) value = 100;
		//		y = value;
		//	}
		//}

		public double X { get; set; }

		public double Y { get; set; }


		//public double GetX()
		//{
		//	return x;
		//}
		//public double GetY()
		//{
		//	return y;
		//}
		//public void SetX(double x)
		//{
		//	this.x = x;
		//}
		//public void SetY(double y)
		//{
		//	this.y = y;
		//}

	     public Point(double x=0, double y = 0)
		{
			X = x; Y = y;
			Console.WriteLine($"Constructor:\t{this.GetHashCode()}");
		}
		public Point(Point other)
		{
			X = other.X;
			Y = other.Y;
			Console.WriteLine($"CopyConstructor:{this.GetHashCode()}");
		}
		~Point() 
		{
			Console.WriteLine($"Destructor:\t{this.GetHashCode()}");
		}
		//Operators
		public static operator+(Point left, Point right )
		{
			return new Point
			{
				left.X + right.X,


		    }
		public void Info()
		{
			Console.WriteLine($"X = {X}, Y = {Y}");
		}
	}
}
