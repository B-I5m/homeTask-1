using System.Globalization;

List<double> numbers = new List<double> { 3.5, 2.7, 6.9, 1.2 };
double sum = 0;
foreach (double Num in numbers)
{
    sum += Num;
}
double cnt=numbers.Count();
Console.WriteLine("The average value of all the elements in the list is: " + sum/cnt);