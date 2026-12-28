using System.Globalization;
using System.Text;

// Task 01 - Reference
string reference = "";
bool referenceValid = false;
while (!referenceValid)
{
    Console.Write("Enter shipment reference (SH-XXXX): ");
    reference = (Console.ReadLine() ?? "").Trim().ToUpper();
    referenceValid = reference.Length == 7 && reference.StartsWith("SH-");
    if (referenceValid)
    {
        for (int i = 3; i < 7; i++)
        {
            if (!char.IsDigit(reference[i]))
            {
                referenceValid = false;
            }
        }
    }
    if (!referenceValid)
    {
        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
    }
}

// Task 02 - Customer name
string customerName = "";
bool nameValid = false;
while (!nameValid)
{
    Console.Write("Enter customer name: ");
    string rawName = (Console.ReadLine() ?? "").Trim();
    nameValid = rawName.Length > 0;
    if (nameValid)
    {
        for (int i = 0; i < rawName.Length; i++)
        {
            if (!char.IsLetter(rawName[i]) && rawName[i] != ' ')
            {
                nameValid = false;
            }
        }
    }
    if (nameValid)
    {
        StringBuilder nameBuilder = new StringBuilder();
        bool newWord = true;
        for (int i = 0; i < rawName.Length; i++)
        {
            if (rawName[i] == ' ')
            {
                if (nameBuilder.Length > 0 && nameBuilder[nameBuilder.Length - 1] != ' ')
                {
                    nameBuilder.Append(' ');
                }
                newWord = true;
            }
            else if (newWord)
            {
                nameBuilder.Append(char.ToUpper(rawName[i]));
                newWord = false;
            }
            else
            {
                nameBuilder.Append(char.ToLower(rawName[i]));
            }
        }
        customerName = nameBuilder.ToString().Trim();
        if (customerName.Length == 0)
        {
            nameValid = false;
        }
    }
    if (!nameValid)
    {
        Console.WriteLine("Invalid name. Use letters and spaces only.");
    }
}

// Task 03 - Route and category
string origin = "";
bool originValid = false;
while (!originValid)
{
    Console.Write("Enter origin (Berlin, Cairo, Dubai): ");
    string originInput = (Console.ReadLine() ?? "").Trim().ToLower();
    if (originInput == "berlin")
    {
        origin = "Berlin";
        originValid = true;
    }
    else if (originInput == "cairo")
    {
        origin = "Cairo";
        originValid = true;
    }
    else if (originInput == "dubai")
    {
        origin = "Dubai";
        originValid = true;
    }
    else
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
    }
}

string destination = "";
bool destinationValid = false;
while (!destinationValid)
{
    Console.Write("Enter destination (Berlin, Cairo, Dubai): ");
    string destinationInput = (Console.ReadLine() ?? "").Trim().ToLower();
    if (destinationInput == "berlin")
    {
        destination = "Berlin";
    }
    else if (destinationInput == "cairo")
    {
        destination = "Cairo";
    }
    else if (destinationInput == "dubai")
    {
        destination = "Dubai";
    }
    else
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        continue;
    }
    if (destination == origin)
    {
        Console.WriteLine("Destination must be different from origin.");
    }
    else
    {
        destinationValid = true;
    }
}

string category = "";
bool categoryValid = false;
while (!categoryValid)
{
    Console.Write("Enter category (Express, Standard, Heavy Cargo): ");
    string categoryInput = (Console.ReadLine() ?? "").Trim().ToLower();
    if (categoryInput == "express")
    {
        category = "Express";
        categoryValid = true;
    }
    else if (categoryInput == "standard")
    {
        category = "Standard";
        categoryValid = true;
    }
    else if (categoryInput == "heavy cargo")
    {
        category = "Heavy Cargo";
        categoryValid = true;
    }
    else
    {
        Console.WriteLine("Unknown category.");
    }
}

// Task 04 - Registration date and time
string originTimeZoneId = "";
if (origin == "Berlin")
{
    originTimeZoneId = "Europe/Berlin";
}
else if (origin == "Cairo")
{
    originTimeZoneId = "Africa/Cairo";
}
else
{
    originTimeZoneId = "Asia/Dubai";
}
TimeZoneInfo originZone = TimeZoneInfo.FindSystemTimeZoneById(originTimeZoneId);

DateTime registeredLocal = DateTime.MinValue;
bool registeredValid = false;
while (!registeredValid)
{
    Console.Write("Enter registration date (yyyy-MM-dd): ");
    string dateInput = (Console.ReadLine() ?? "").Trim();
    Console.Write("Enter registration time (HH:mm): ");
    string timeInput = (Console.ReadLine() ?? "").Trim();
    if (!DateTime.TryParseExact(dateInput + " " + timeInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out registeredLocal))
    {
        Console.WriteLine("Invalid date or time.");
    }
    else if (originZone.IsInvalidTime(registeredLocal))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
    }
    else if (originZone.IsAmbiguousTime(registeredLocal))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
    }
    else
    {
        registeredValid = true;
    }
}

// Temporary check - print what was entered (will be replaced by the report in task 08)
Console.WriteLine();
Console.WriteLine("Reference: " + reference);
Console.WriteLine("Customer: " + customerName);
Console.WriteLine("Route: " + origin + " to " + destination);
Console.WriteLine("Category: " + category);
Console.WriteLine("Registered: " + registeredLocal.ToString("yyyy-MM-dd HH:mm") + " (" + origin + ")");