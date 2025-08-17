using System;

#region Q1 Define an interface named IShape with a property Area and a method DisplayShapeInfo
public interface IShape
{
    double Area { get; }
    void DisplayShapeInfo();
}

public interface ICircle : IShape { }
public interface IRectangle : IShape { }

public class Circle : ICircle
{
    public double Radius { get; set; }
    public double Area => Math.PI * Radius * Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Circle: Radius = {Radius}, Area = {Area:F2}");
    }
}

public class Rectangle : IRectangle
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double Area => Width * Height;

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Rectangle: Width = {Width}, Height = {Height}, Area = {Area}");
    }
}

#endregion

#region Q2 
public interface IAuthenticationService
{
    bool AuthenticateUser(string username, string password);
    bool AuthorizeUser(string username, string role);
}

public class BasicAuthenticationService : IAuthenticationService
{
    private string storedUsername = "admin";
    private string storedPassword = "1234";
    private string storedRole = "Admin";

    public bool AuthenticateUser(string username, string password)
    {
        return username == storedUsername && password == storedPassword;
    }

    public bool AuthorizeUser(string username, string role)
    {
        return username == storedUsername && role == storedRole;
    }
}

#endregion

