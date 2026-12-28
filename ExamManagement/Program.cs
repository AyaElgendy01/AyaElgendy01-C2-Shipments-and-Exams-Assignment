using System.Globalization;
using System.Text;

// Task 10 - Exam times (UTC)
TimeZoneInfo germanyZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

string examTitle = "";
bool titleValid = false;
while (!titleValid)
{
    Console.Write("Enter exam title: ");
    examTitle = (Console.ReadLine() ?? "").Trim();
    if (examTitle.Length == 0)
    {
        Console.WriteLine("Title cannot be empty.");
    }
    else
    {
        titleValid = true;
    }
}

DateTime examStartLocal = DateTime.MinValue;
bool examTimeValid = false;
while (!examTimeValid)
{
    Console.Write("Enter exam date in Germany (yyyy-MM-dd): ");
    string examDateInput = (Console.ReadLine() ?? "").Trim();
    Console.Write("Enter exam time in Germany (HH:mm): ");
    string examTimeInput = (Console.ReadLine() ?? "").Trim();
    if (!DateTime.TryParseExact(examDateInput + " " + examTimeInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out examStartLocal))
    {
        Console.WriteLine("Invalid date or time.");
    }
    else if (germanyZone.IsInvalidTime(examStartLocal))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
    }
    else if (germanyZone.IsAmbiguousTime(examStartLocal))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
    }
    else
    {
        examTimeValid = true;
    }
}

int durationMinutes = 0;
bool durationValid = false;
while (!durationValid)
{
    Console.Write("Enter duration in minutes (1-480): ");
    string durationInput = (Console.ReadLine() ?? "").Trim();
    if (!int.TryParse(durationInput, out durationMinutes) || durationMinutes < 1 || durationMinutes > 480)
    {
        Console.WriteLine("Invalid duration.");
    }
    else
    {
        durationValid = true;
    }
}

DateTime examStartUtc = TimeZoneInfo.ConvertTimeToUtc(examStartLocal, germanyZone);
DateTime examEndUtc = examStartUtc.AddMinutes(durationMinutes);
DateTime examEndLocal = TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyZone);
DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

Console.WriteLine("Exam: " + examTitle);
Console.WriteLine("Germany: " + examStartLocal.ToString("yyyy-MM-dd HH:mm") + " to " + examEndLocal.ToString("yyyy-MM-dd HH:mm"));
Console.WriteLine("UTC: " + examStartUtc.ToString("yyyy-MM-dd HH:mm") + " to " + examEndUtc.ToString("yyyy-MM-dd HH:mm"));
Console.WriteLine("Login opens: " + loginOpensUtc.ToString("yyyy-MM-dd HH:mm") + " UTC");
Console.WriteLine("Login closes: " + loginClosesUtc.ToString("yyyy-MM-dd HH:mm") + " UTC");

// Task 11 - Answer key
string answerKey = "";
bool keyValid = false;
while (!keyValid)
{
    Console.Write("Enter answer key: ");
    string keyInput = (Console.ReadLine() ?? "").Trim().ToUpper();
    StringBuilder keyBuilder = new StringBuilder();
    keyValid = true;
    for (int i = 0; i < keyInput.Length; i++)
    {
        if (keyInput[i] == ' ')
        {
            continue;
        }
        if (keyInput[i] == 'A' || keyInput[i] == 'B' || keyInput[i] == 'C' || keyInput[i] == 'D')
        {
            keyBuilder.Append(keyInput[i]);
        }
        else
        {
            keyValid = false;
        }
    }
    if (keyBuilder.Length == 0)
    {
        keyValid = false;
    }
    if (keyValid)
    {
        answerKey = keyBuilder.ToString();
    }
    else
    {
        Console.WriteLine("Invalid answer key. Use the letters A to D only.");
    }
}
int questionCount = answerKey.Length;

bool processMore = true;
while (processMore)
{
    // Task 12 - Candidate registration
    string candidateName = "";
    bool candidateNameValid = false;
    while (!candidateNameValid)
    {
        Console.Write("Enter candidate full name: ");
        string rawName = (Console.ReadLine() ?? "").Trim();
        bool nameLettersOnly = rawName.Length > 0;
        if (nameLettersOnly)
        {
            for (int i = 0; i < rawName.Length; i++)
            {
                if (!char.IsLetter(rawName[i]) && rawName[i] != ' ')
                {
                    nameLettersOnly = false;
                }
            }
        }
        if (nameLettersOnly)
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
            candidateName = nameBuilder.ToString().Trim();
            if (candidateName.Length > 0 && candidateName.Contains(" "))
            {
                candidateNameValid = true;
            }
        }
        if (!candidateNameValid)
        {
            Console.WriteLine("Invalid name. Enter first and last name, letters only.");
        }
    }

    string locationName = "";
    string locationTimeZoneId = "";
    bool locationValid = false;
    while (!locationValid)
    {
        Console.Write("Enter location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");
        string locationInput = (Console.ReadLine() ?? "").Trim();
        if (locationInput == "1")
        {
            locationName = "Germany";
            locationTimeZoneId = "Europe/Berlin";
            locationValid = true;
        }
        else if (locationInput == "2")
        {
            locationName = "Egypt";
            locationTimeZoneId = "Africa/Cairo";
            locationValid = true;
        }
        else if (locationInput == "3")
        {
            locationName = "UAE";
            locationTimeZoneId = "Asia/Dubai";
            locationValid = true;
        }
        else if (locationInput == "4")
        {
            locationName = "New York";
            locationTimeZoneId = "America/New_York";
            locationValid = true;
        }
        else
        {
            Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
        }
    }
    TimeZoneInfo candidateZone = TimeZoneInfo.FindSystemTimeZoneById(locationTimeZoneId);
    DateTime localStart = TimeZoneInfo.ConvertTimeFromUtc(examStartUtc, candidateZone);
    DateTime localEnd = TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, candidateZone);
    TimeSpan startOffset = candidateZone.GetUtcOffset(localStart);
    TimeSpan endOffset = candidateZone.GetUtcOffset(localEnd);
    string startOffsetText = (startOffset < TimeSpan.Zero ? "-" : "+") + Math.Abs(startOffset.Hours).ToString("00") + ":" + Math.Abs(startOffset.Minutes).ToString("00");
    string endOffsetText = (endOffset < TimeSpan.Zero ? "-" : "+") + Math.Abs(endOffset.Hours).ToString("00") + ":" + Math.Abs(endOffset.Minutes).ToString("00");
    Console.WriteLine("Local exam start: " + localStart.ToString("yyyy-MM-dd HH:mm") + " " + startOffsetText);
    Console.WriteLine("Local exam end : " + localEnd.ToString("yyyy-MM-dd HH:mm") + " " + endOffsetText);

    // Task 13 - Login decision
    DateTime loginLocal = DateTime.MinValue;
    bool loginTimeValid = false;
    while (!loginTimeValid)
    {
        Console.Write("Enter local login time (yyyy-MM-dd HH:mm): ");
        string loginInput = (Console.ReadLine() ?? "").Trim();
        if (!DateTime.TryParseExact(loginInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out loginLocal))
        {
            Console.WriteLine("Invalid date or time.");
        }
        else if (candidateZone.IsInvalidTime(loginLocal))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
        }
        else if (candidateZone.IsAmbiguousTime(loginLocal))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
        }
        else
        {
            loginTimeValid = true;
        }
    }
    DateTime loginUtc = TimeZoneInfo.ConvertTimeToUtc(loginLocal, candidateZone);

    string loginResult = "";
    bool loginAccepted = false;
    if (loginUtc < loginOpensUtc)
    {
        loginResult = "Rejected: too early";
    }
    else if (loginUtc > loginClosesUtc || loginUtc > examEndUtc)
    {
        loginResult = "Rejected: too late";
    }
    else if (loginUtc < examStartUtc)
    {
        int waitMinutes = (int)(examStartUtc - loginUtc).TotalMinutes;
        loginResult = "Accepted, wait " + waitMinutes + " minutes";
        loginAccepted = true;
    }
    else if (loginUtc == examStartUtc)
    {
        loginResult = "Accepted on time";
        loginAccepted = true;
    }
    else
    {
        int lateMinutes = (int)(loginUtc - examStartUtc).TotalMinutes;
        loginResult = "Accepted late by " + lateMinutes + " minutes";
        loginAccepted = true;
    }
    Console.WriteLine(loginResult);
    if (loginAccepted)
    {
        DateTime candidateStartUtc = loginUtc < examStartUtc ? examStartUtc : loginUtc;
        int availableMinutes = (int)(examEndUtc - candidateStartUtc).TotalMinutes;
        Console.WriteLine("Available exam time: " + availableMinutes + " minutes");
    }

    Console.Write("Process another candidate? (Y/N): ");
    string anotherInput = (Console.ReadLine() ?? "").Trim().ToUpper();
    processMore = anotherInput == "Y";
}