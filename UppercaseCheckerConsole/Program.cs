using UppercaseCheckerLib;

Console.WriteLine("Enter a string:");
string? input = Console.ReadLine();

bool result = input.StartsWithUpperCase();

if (result)
{
    Console.WriteLine("The string starts with an uppercase letter.");
}
else
{
    Console.WriteLine("The string does not start with an uppercase letter.");
}