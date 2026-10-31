using System.Net.Mail;

namespace SkillHub.Domain.Models;

public class Employee(string firstName, string lastName, int departmentId, string? email)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FirstName { get; private set; } = Normalize(firstName);
    public string LastName { get; private set; } = Normalize(lastName);
    public int DepartmentId { get; private set; } = departmentId;
    public string? Email { get; private set; } = NormalizeEmail(email);

    private static string Normalize(string input)
    {
        if(string.IsNullOrWhiteSpace(input))
            throw new ArgumentNullException("There must be something in this field.");

        return input.Trim();
    }
    private static string? NormalizeEmail(string? input) 
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        input = input.Trim();

        if (!MailAddress.TryCreate(input, out var address) || address.Address != input)
        {
            throw new ArgumentException("The emailadress that you've entered is not valid!");
        }
        return input;
    }
    public void UpdateEmployeeDetails(string firstName, string lastName, int departmentId, string? email)
    {
        firstName = Normalize(firstName);
        lastName = Normalize(lastName);
        email = NormalizeEmail(email);

        FirstName = firstName;
        LastName = lastName;
        DepartmentId = departmentId;
        Email = email;
    }
}
