namespace ClassLibrary1;

public closed class Person
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}

public class Employee : Person
{
    public bool IsManager { get; set; } = false;
}

public class Manager : Person
{
    public bool IsManager { get; set; } = true;
}

