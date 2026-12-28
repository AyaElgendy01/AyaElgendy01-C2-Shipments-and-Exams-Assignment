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

// Task 18 - End of day list
StringBuilder candidateList = new StringBuilder();
int candidateCount = 0;
int acceptedCount = 0;
int rejectedCount = 0;
int passedCount = 0;
int failedCount = 0;
int invalidSubmissionCount = 0;
int certificateCounter = 0;
decimal totalScore = 0m;
decimal highestScore = 0m;
int scoredCount = 0;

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

    candidateCount++;
    string listStatus = "";
    if (!loginAccepted)
    {
        rejectedCount++;
        listStatus = loginResult;
    }
    else
    {
        acceptedCount++;
        DateTime submissionUtc = DateTime.MinValue;
        DateTime candidateStartUtc = loginUtc < examStartUtc ? examStartUtc : loginUtc;

        // Task 14 - Submission
        bool submissionRejected = false;
        bool submissionValid = false;
        while (!submissionValid && !submissionRejected)
        {
            Console.Write("Enter local submission time (yyyy-MM-dd HH:mm): ");
            string submissionInput = (Console.ReadLine() ?? "").Trim();
            DateTime submissionLocal = DateTime.MinValue;
            if (!DateTime.TryParseExact(submissionInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out submissionLocal))
            {
                Console.WriteLine("Invalid date or time.");
            }
            else if (candidateZone.IsInvalidTime(submissionLocal))
            {
                Console.WriteLine("Invalid date or time.");
            }
            else
            {
                submissionUtc = TimeZoneInfo.ConvertTimeToUtc(submissionLocal, candidateZone);
                if (submissionUtc < candidateStartUtc || submissionUtc > examEndUtc)
                {
                    Console.WriteLine("Submission rejected: outside the allowed time.");
                    submissionRejected = true;
                }
                else
                {
                    submissionValid = true;
                }
            }
        }

        if (submissionRejected)
        {
            invalidSubmissionCount++;
            listStatus = "Invalid submission";
        }
        else
        {
            string candidateAnswers = "";
            bool answersValid = false;
            while (!answersValid)
            {
                Console.Write("Enter your answers: ");
                string answersInput = (Console.ReadLine() ?? "").Trim().ToUpper();
                StringBuilder answersBuilder = new StringBuilder();
                answersValid = true;
                for (int i = 0; i < answersInput.Length; i++)
                {
                    if (answersInput[i] == ' ')
                    {
                        continue;
                    }
                    if (answersInput[i] == 'A' || answersInput[i] == 'B' || answersInput[i] == 'C' || answersInput[i] == 'D' || answersInput[i] == '-')
                    {
                        answersBuilder.Append(answersInput[i]);
                    }
                    else
                    {
                        answersValid = false;
                    }
                }
                if (answersBuilder.Length != questionCount)
                {
                    answersValid = false;
                }
                if (answersValid)
                {
                    candidateAnswers = answersBuilder.ToString();
                }
                else
                {
                    Console.WriteLine("Invalid answers. Use A to D, or - for a blank.");
                }
            }

            // Task 15 - Marking
            StringBuilder markingBuilder = new StringBuilder();
            int correctCount = 0;
            for (int i = 0; i < questionCount; i++)
            {
                if (candidateAnswers[i] == '-')
                {
                    markingBuilder.Append('-');
                }
                else if (candidateAnswers[i] == answerKey[i])
                {
                    markingBuilder.Append('+');
                    correctCount++;
                }
                else
                {
                    markingBuilder.Append('x');
                }
            }
            string marking = markingBuilder.ToString();
            decimal score = (decimal)correctCount * 100m / questionCount;
            string grade = "";
            if (score >= 90m)
            {
                grade = "Excellent";
            }
            else if (score >= 80m)
            {
                grade = "Very Good";
            }
            else if (score >= 70m)
            {
                grade = "Good";
            }
            else if (score >= 60m)
            {
                grade = "Pass";
            }
            else
            {
                grade = "Fail";
            }

            // Task 16 - Exam result
            int usedMinutes = (int)(submissionUtc - candidateStartUtc).TotalMinutes;
            StringBuilder result = new StringBuilder();
            result.AppendLine("========================================");
            result.AppendLine("EXAM RESULT");
            result.AppendLine("========================================");
            result.AppendLine("Candidate".PadRight(12) + " : " + candidateName);
            result.AppendLine("Exam".PadRight(12) + " : " + examTitle);
            result.AppendLine("Location".PadRight(12) + " : " + locationName);
            result.AppendLine("Used time".PadRight(12) + " : " + usedMinutes + " minutes");
            result.AppendLine("Answer key".PadRight(12) + " : " + answerKey);
            result.AppendLine("Your answers".PadRight(12) + " : " + candidateAnswers);
            result.AppendLine("Marking".PadRight(12) + " : " + marking);
            result.AppendLine("Correct".PadRight(12) + " : " + correctCount + " of " + questionCount);
            result.AppendLine("Score".PadRight(12) + " : " + score.ToString("F2") + "%");
            result.AppendLine("Grade".PadRight(12) + " : " + grade);
            result.AppendLine("========================================");
            Console.Write(result.ToString());

            // Task 17 - Certificate
            if (grade != "Fail")
            {
                certificateCounter++;
                DateTime submissionGermany = TimeZoneInfo.ConvertTimeFromUtc(submissionUtc, germanyZone);
                string certificateDate = submissionGermany.ToString("yyyy-MM-dd");
                string expiryDate = submissionGermany.AddYears(2).ToString("yyyy-MM-dd");
                string firstInitial = candidateName.Substring(0, 1);
                int lastSpace = candidateName.LastIndexOf(' ');
                string lastInitial = candidateName.Substring(lastSpace + 1, 1);
                string certificateNumber = "CERT-" + submissionGermany.ToString("yyyyMMdd") + "-" + firstInitial + lastInitial + "-" + certificateCounter.ToString("0000");
                StringBuilder certificate = new StringBuilder("Certificate {NUMBER} — This certifies that {NAME} passed {EXAM} with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");
                certificate.Replace("{NUMBER}", certificateNumber);
                certificate.Replace("{NAME}", candidateName);
                certificate.Replace("{EXAM}", examTitle);
                certificate.Replace("{GRADE}", grade);
                certificate.Replace("{DATE}", certificateDate);
                certificate.Replace("{EXPIRY}", expiryDate);
                Console.WriteLine(certificate.ToString());
            }

            scoredCount++;
            totalScore += score;
            if (score > highestScore)
            {
                highestScore = score;
            }
            if (grade == "Fail")
            {
                failedCount++;
            }
            else
            {
                passedCount++;
            }
            listStatus = grade + " " + score.ToString("F2") + "%";
        }
    }
    candidateList.AppendLine(candidateCount + ". " + candidateName + " | " + locationName + " | " + listStatus);

    Console.Write("Process another candidate? (Y/N): ");
    string anotherInput = (Console.ReadLine() ?? "").Trim().ToUpper();
    processMore = anotherInput == "Y";
}

candidateList.Insert(0, "CANDIDATES TODAY: " + candidateCount + Environment.NewLine);
Console.WriteLine();
Console.Write(candidateList.ToString());
Console.WriteLine("Accepted: " + acceptedCount);
Console.WriteLine("Rejected: " + rejectedCount);
Console.WriteLine("Passed: " + passedCount);
Console.WriteLine("Failed: " + failedCount);
Console.WriteLine("Invalid submission: " + invalidSubmissionCount);
if (scoredCount > 0)
{
    decimal averageScore = totalScore / scoredCount;
    Console.WriteLine("Average score: " + averageScore.ToString("F2") + "%");
    Console.WriteLine("Highest score: " + highestScore.ToString("F2") + "%");
}
else
{
    Console.WriteLine("Average score: N/A");
    Console.WriteLine("Highest score: N/A");
}