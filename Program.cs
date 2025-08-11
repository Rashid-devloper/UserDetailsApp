Console.WriteLine("Enter Your name:");
string name = Console.ReadLine();

Console.WriteLine("Enter Your age:");
int age = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Are you Student (true/false):");
bool isStudent = Convert.ToBoolean(Console.ReadLine());

Console.WriteLine("Enter Your Mobile:");
long mobile = Convert.ToInt64(Console.ReadLine());

Console.WriteLine("Enter Your Salary:");
double salary = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Age: {age}");
Console.WriteLine($"Student: {isStudent}");
Console.WriteLine($"Mobile: {mobile}");
Console.WriteLine($"Salary: {salary}");