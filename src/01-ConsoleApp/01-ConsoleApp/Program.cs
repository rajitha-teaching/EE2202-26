Console.WriteLine("Hello, World!");

int a  = 20;
int b = 10;

Console.WriteLine($"{a} + {b} = {a+b}");

double d = 23.4555;
double e = 34.56677;
double prod = d * e;
Console.WriteLine($"{d,-10:F2} x {e,-10:F2} = {prod,10:F3}");

string str = Console.ReadLine();
Console.WriteLine(str);

Console.WriteLine("Enter an Integer Number: ");
string int_str = Console.ReadLine();
int num1 = int.Parse(int_str);

Console.WriteLine("Enter an Integer Number: ");
int num2 = int.Parse(Console.ReadLine());

Console.WriteLine($"{num1} + {num2} = {num1 + num2}");


