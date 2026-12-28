using System.Globalization;
using System.Text;

// Current time is always 2026-12-24 15:00 UTC
DateTime currentTimeUtc = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

// Task 09 - End of day list
StringBuilder dayList = new StringBuilder();
int shipmentCount = 0;
int scheduledCount = 0;
int inTransitCount = 0;
int overdueCount = 0;
int onTimeCount = 0;
int lateCount = 0;
long totalTripMinutes = 0;
int deliveredCount = 0;

bool processMore = true;
while (processMore)
{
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
    int categoryDays = 0;
    bool categoryValid = false;
    while (!categoryValid)
    {
        Console.Write("Enter category (Express, Standard, Heavy Cargo): ");
        string categoryInput = (Console.ReadLine() ?? "").Trim().ToLower();
        if (categoryInput == "express")
        {
            category = "Express";
            categoryDays = 1;
            categoryValid = true;
        }
        else if (categoryInput == "standard")
        {
            category = "Standard";
            categoryDays = 3;
            categoryValid = true;
        }
        else if (categoryInput == "heavy cargo")
        {
            category = "Heavy Cargo";
            categoryDays = 5;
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

    string destinationTimeZoneId = "";
    if (destination == "Berlin")
    {
        destinationTimeZoneId = "Europe/Berlin";
    }
    else if (destination == "Cairo")
    {
        destinationTimeZoneId = "Africa/Cairo";
    }
    else
    {
        destinationTimeZoneId = "Asia/Dubai";
    }
    TimeZoneInfo destinationZone = TimeZoneInfo.FindSystemTimeZoneById(destinationTimeZoneId);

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

    // Task 05 - Dispatch
    TimeSpan originOpening;
    TimeSpan originCutoff;
    if (origin == "Berlin")
    {
        originOpening = new TimeSpan(8, 0, 0);
        originCutoff = new TimeSpan(15, 0, 0);
    }
    else if (origin == "Cairo")
    {
        originOpening = new TimeSpan(9, 0, 0);
        originCutoff = new TimeSpan(14, 0, 0);
    }
    else
    {
        originOpening = new TimeSpan(8, 0, 0);
        originCutoff = new TimeSpan(16, 0, 0);
    }

    bool registeredIsWorkingDay = false;
    if (origin == "Berlin")
    {
        registeredIsWorkingDay = registeredLocal.DayOfWeek != DayOfWeek.Saturday && registeredLocal.DayOfWeek != DayOfWeek.Sunday;
    }
    else if (origin == "Cairo")
    {
        registeredIsWorkingDay = registeredLocal.DayOfWeek != DayOfWeek.Friday && registeredLocal.DayOfWeek != DayOfWeek.Saturday;
    }
    else
    {
        registeredIsWorkingDay = registeredLocal.DayOfWeek != DayOfWeek.Sunday;
    }

    DateTime dispatchLocal;
    if (registeredIsWorkingDay && registeredLocal.TimeOfDay < originOpening)
    {
        dispatchLocal = registeredLocal.Date + originOpening;
    }
    else if (registeredIsWorkingDay && registeredLocal.TimeOfDay <= originCutoff)
    {
        dispatchLocal = registeredLocal;
    }
    else
    {
        DateTime nextDay = registeredLocal.Date.AddDays(1);
        bool nextIsWorkingDay = false;
        while (!nextIsWorkingDay)
        {
            if (origin == "Berlin")
            {
                nextIsWorkingDay = nextDay.DayOfWeek != DayOfWeek.Saturday && nextDay.DayOfWeek != DayOfWeek.Sunday;
            }
            else if (origin == "Cairo")
            {
                nextIsWorkingDay = nextDay.DayOfWeek != DayOfWeek.Friday && nextDay.DayOfWeek != DayOfWeek.Saturday;
            }
            else
            {
                nextIsWorkingDay = nextDay.DayOfWeek != DayOfWeek.Sunday;
            }
            if (!nextIsWorkingDay)
            {
                nextDay = nextDay.AddDays(1);
            }
        }
        dispatchLocal = nextDay + originOpening;
    }

    DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(dispatchLocal, originZone);
    DateTime dispatchDestinationLocal = TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destinationZone);

    // Task 06 - Deadline
    TimeSpan destinationClosing;
    if (destination == "Berlin")
    {
        destinationClosing = new TimeSpan(17, 0, 0);
    }
    else if (destination == "Cairo")
    {
        destinationClosing = new TimeSpan(16, 0, 0);
    }
    else
    {
        destinationClosing = new TimeSpan(18, 0, 0);
    }

    DateTime deadlineDay = dispatchDestinationLocal.Date;
    int countedDays = 0;
    while (countedDays < categoryDays)
    {
        deadlineDay = deadlineDay.AddDays(1);
        bool deadlineIsWorkingDay = false;
        if (destination == "Berlin")
        {
            deadlineIsWorkingDay = deadlineDay.DayOfWeek != DayOfWeek.Saturday && deadlineDay.DayOfWeek != DayOfWeek.Sunday;
        }
        else if (destination == "Cairo")
        {
            deadlineIsWorkingDay = deadlineDay.DayOfWeek != DayOfWeek.Friday && deadlineDay.DayOfWeek != DayOfWeek.Saturday;
        }
        else
        {
            deadlineIsWorkingDay = deadlineDay.DayOfWeek != DayOfWeek.Sunday;
        }
        if (deadlineIsWorkingDay)
        {
            countedDays++;
        }
    }
    DateTime deadlineLocal = deadlineDay + destinationClosing;
    DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(deadlineLocal, destinationZone);

    // Task 07 - Status and trip time
    Console.Write("Delivered? (Y/N): ");
    string deliveredInput = (Console.ReadLine() ?? "").Trim().ToUpper();
    bool isDelivered = deliveredInput == "Y";
    DateTime deliveryLocal = DateTime.MinValue;
    DateTime deliveryUtc = DateTime.MinValue;
    TimeSpan tripTime = TimeSpan.Zero;
    if (isDelivered)
    {
        bool deliveryValid = false;
        while (!deliveryValid)
        {
            Console.Write("Enter actual delivery time (yyyy-MM-dd HH:mm): ");
            string deliveryInput = (Console.ReadLine() ?? "").Trim();
            if (!DateTime.TryParseExact(deliveryInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out deliveryLocal))
            {
                Console.WriteLine("Invalid date or time.");
            }
            else if (destinationZone.IsInvalidTime(deliveryLocal))
            {
                Console.WriteLine("Invalid date or time.");
            }
            else
            {
                deliveryUtc = TimeZoneInfo.ConvertTimeToUtc(deliveryLocal, destinationZone);
                if (deliveryUtc < dispatchUtc || deliveryUtc > currentTimeUtc)
                {
                    Console.WriteLine("Delivery time is not possible.");
                }
                else
                {
                    deliveryValid = true;
                }
            }
        }
        tripTime = deliveryUtc - dispatchUtc;
    }

    string status = "";
    if (isDelivered)
    {
        if (deliveryUtc <= deadlineUtc)
        {
            status = "Delivered on Time";
        }
        else
        {
            status = "Delivered Late";
        }
    }
    else if (dispatchUtc > currentTimeUtc)
    {
        status = "Scheduled";
    }
    else if (currentTimeUtc > deadlineUtc)
    {
        status = "Overdue";
    }
    else
    {
        status = "In Transit";
    }

    // Task 08 - Shipment report
    StringBuilder report = new StringBuilder();
    report.AppendLine("========================================");
    report.AppendLine("SHIPMENT REPORT");
    report.AppendLine("========================================");
    report.AppendLine("Reference".PadRight(16) + " : " + reference);
    report.AppendLine("Customer".PadRight(16) + " : " + customerName);
    report.AppendLine("Route".PadRight(16) + " : " + origin + " to " + destination);
    report.AppendLine("Category".PadRight(16) + " : " + category);
    report.AppendLine("Registered".PadRight(16) + " : " + registeredLocal.ToString("yyyy-MM-dd HH:mm") + " (" + origin + ")");
    report.AppendLine("Dispatch".PadRight(16) + " : " + dispatchLocal.ToString("yyyy-MM-dd HH:mm") + " (" + origin + ")");
    report.AppendLine("Dispatch UTC".PadRight(16) + " : " + dispatchUtc.ToString("yyyy-MM-dd HH:mm") + " UTC");
    report.AppendLine("Destination Time".PadRight(16) + " : " + dispatchDestinationLocal.ToString("yyyy-MM-dd HH:mm") + " (" + destination + ")");
    report.AppendLine("Deadline".PadRight(16) + " : " + deadlineLocal.ToString("yyyy-MM-dd HH:mm") + " (" + destination + ")");
    if (isDelivered)
    {
        report.AppendLine("Delivered".PadRight(16) + " : " + deliveryLocal.ToString("yyyy-MM-dd HH:mm") + " (" + destination + ")");
        int tripDays = tripTime.Days;
        int tripHours = tripTime.Hours;
        int tripMinutes = tripTime.Minutes;
        string dayWord = tripDays == 1 ? "day" : "days";
        string hourWord = tripHours == 1 ? "hour" : "hours";
        string minuteWord = tripMinutes == 1 ? "minute" : "minutes";
        report.AppendLine("Trip Time".PadRight(16) + " : " + tripDays + " " + dayWord + ", " + tripHours + " " + hourWord + ", " + tripMinutes + " " + minuteWord);
    }
    else
    {
        report.AppendLine("Delivered".PadRight(16) + " : not delivered yet");
    }
    report.AppendLine("Status".PadRight(16) + " : " + status);
    report.AppendLine("========================================");
    Console.Write(report.ToString());

    // Task 09 - Add one line to the end of day list
    shipmentCount++;
    dayList.AppendLine(shipmentCount + ". " + reference + " | " + customerName + " | " + origin + " to " + destination + " | " + status);
    if (status == "Scheduled")
    {
        scheduledCount++;
    }
    else if (status == "In Transit")
    {
        inTransitCount++;
    }
    else if (status == "Overdue")
    {
        overdueCount++;
    }
    else if (status == "Delivered on Time")
    {
        onTimeCount++;
    }
    else if (status == "Delivered Late")
    {
        lateCount++;
    }
    if (isDelivered)
    {
        deliveredCount++;
        totalTripMinutes += (long)tripTime.TotalMinutes;
    }

    Console.Write("Process another shipment? (Y/N): ");
    string anotherInput = (Console.ReadLine() ?? "").Trim().ToUpper();
    processMore = anotherInput == "Y";
}

dayList.Insert(0, "SHIPMENTS TODAY: " + shipmentCount + Environment.NewLine);
Console.WriteLine();
Console.Write(dayList.ToString());
Console.WriteLine("Scheduled".PadRight(17) + " : " + scheduledCount);
Console.WriteLine("In Transit".PadRight(17) + " : " + inTransitCount);
Console.WriteLine("Overdue".PadRight(17) + " : " + overdueCount);
Console.WriteLine("Delivered on Time".PadRight(17) + " : " + onTimeCount);
Console.WriteLine("Delivered Late".PadRight(17) + " : " + lateCount);
if (deliveredCount > 0)
{
    long averageMinutes = totalTripMinutes / deliveredCount;
    long averageDays = averageMinutes / 1440;
    long averageHours = (averageMinutes % 1440) / 60;
    long averageMins = averageMinutes % 60;
    string dayWord = averageDays == 1 ? "day" : "days";
    string hourWord = averageHours == 1 ? "hour" : "hours";
    string minuteWord = averageMins == 1 ? "minute" : "minutes";
    Console.WriteLine("Average trip time".PadRight(17) + " : " + averageDays + " " + dayWord + ", " + averageHours + " " + hourWord + ", " + averageMins + " " + minuteWord);
}
else
{
    Console.WriteLine("Average trip time".PadRight(17) + " : N/A");
}