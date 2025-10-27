using System;

public class Point
{
	public Point()
	{
		double x;
		double y;

	public double GetX()
	{
		return x();
	}
	public double GetY()
	{
		return y;
	}
	public void SetX(double x)
	{
		this.x = x;
	}
	public void SetY(double y)
	{
		this.y = y;
	}

	public void Info()
	{
		Console.WriteLine($"X = {GetX()}, Y = {GetY()}");
	}
}
}
