using System;
using System.IO;
using System.Text.RegularExpressions;

private static void EditFile(string inputPath, string outputPath)
{
    using (var reader = new StreamReader(inputPath))
    using (var writer = new StreamWriter(outputPath))
    {
        string line;
        int beginBlockCount = 0;

        while ((line = reader.ReadLine()) != null)
        {
            string trimmed = line.Trim();

            int beginMatches = Regex.Matches(trimmed, @"\bbegin\b", RegexOptions.IgnoreCase).Count;
            int endMatches = Regex.Matches(trimmed, @"\bend\b", RegexOptions.IgnoreCase).Count;

            if (beginBlockCount == 0)
            {
                if (trimmed == "/")
                {
                    writer.WriteLine("GO");
                    Console.WriteLine("GO");
                    continue;
                }

                if (trimmed.EndsWith(";"))
                {
                    string withoutSemicolon = line.TrimEnd().TrimEnd(';');

                    writer.WriteLine(withoutSemicolon);
                    Console.WriteLine(withoutSemicolon);

                    writer.WriteLine("GO");
                    Console.WriteLine("GO");

                    continue;
                }
            }

            writer.WriteLine(line);
            Console.WriteLine(line);

            beginBlockCount += beginMatches;
            beginBlockCount -= endMatches;

            if (beginBlockCount < 0)
                beginBlockCount = 0;
        }
    }
}
