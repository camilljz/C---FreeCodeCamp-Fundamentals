
string[] array = { "B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179" };

foreach (string element in array) {
    if (element.StartsWith("B"))
    {
        Console.WriteLine($"The {element} name starts with B!");
    }
}