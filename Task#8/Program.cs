var names = new List<string>{"Ali", "Abubakr", "Yusuf", "Ismoil", "Muhammad", "ttt"};

names.RemoveAt(0);
foreach (var item in names)
{
    Console.WriteLine(item);
}

