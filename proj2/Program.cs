using proj2;
using static proj2.PersonUser;

PersonUser person = new PersonUser
{
    Name = "Ali",
    PhoneNumber = "0791234567",
    Email = "ali@example.com",
    BirthDate = new DateTime(2000, 1, 1),
    Status = Status.Single
};


CompanyUser company = new CompanyUser
{
    Name = "ACME Corp",
    PhoneNumber = "0797654321",
    Email = "info@acme.com",
    UnifiedNumber = "1234567890",
    ExpiryDate = DateTime.Now.AddYears(1),
    IsExpired = false
};


Permission p1 = new Permission("Read");
Permission p2 = new Permission("Write");
Permission p3 = new Permission("test3645");
Permission p4 = new Permission("test23");

person.AddPermissions(new List<Permission> { p1, p2, p3 });


company.AddPermission(new List<Permission> { p4,  });
person.HoldPermission(p1);  
company.HoldPermission(p4); 

List<Permission> firstFourPermissions = new List<Permission> { p1, p2, p3, p4 };


Permission p5 = new Permission("Export");


List<Permission> firstThree = new List<Permission> { p1, p2, p3 };
person.AddPermissions(firstThree);


List<Permission> lastTwo = new List<Permission> { p4, p5 };
company.AddPermission(lastTwo);

Console.WriteLine("After adding permissions:");
Console.WriteLine(person.ShowInfo());
Console.WriteLine(company.ShowInfo());


person.HoldPermission(p1);
company.HoldPermission(p4);



Console.WriteLine("\nHeld permissions for person:");
foreach (var perm in person.Permissions)
{
    if (perm.PermEnum == PermissionEnum.Hold)
        Console.WriteLine(perm);
}

Console.WriteLine("\nHeld permissions for company:");
foreach (var perm in company.Permissions)
{
    if (perm.PermEnum == PermissionEnum.Hold)
        Console.WriteLine(perm);
}