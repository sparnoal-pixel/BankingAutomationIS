using System;
using System.Collections.Generic;
using System.IO;

namespace BankingAutomationIS.Utilities
{
    public static class RobustCsvReader
    {
        public static List<Dictionary<string, string>> ReadCsv(string relativePath)
        {
            string[] possiblePaths = new string[2];

            // 1. Output (bin) folder
            string binDir = AppDomain.CurrentDomain.BaseDirectory;
            possiblePaths[0] = Path.Combine(binDir, relativePath);

            // 2. Project folder (go up 3 levels from bin)
            string projectDir = Directory.GetParent(binDir)!.Parent!.Parent!.FullName;
            possiblePaths[1] = Path.Combine(projectDir, relativePath);

            string foundPath = null!;
            foreach (var path in possiblePaths)
            {
                Console.WriteLine("Checking CSV path: " + path);
                if (File.Exists(path))
                {
                    foundPath = path;
                    break;
                }
            }

            if (foundPath == null)
            {
                throw new FileNotFoundException("CSV file not found in either bin or project folder. Checked paths:\n" +
                                                string.Join("\n", possiblePaths));
            }

            var lines = File.ReadAllLines(foundPath);
            if (lines.Length < 2)
            {
                throw new Exception("CSV file must have a header row and at least one data row.");
            }

            var headers = lines[0].Split(',');
            var data = new List<Dictionary<string, string>>();

            for (int i = 1; i < lines.Length; i++)
            {
                var row = lines[i].Split(',');
                if (row.Length != headers.Length)
                {
                    throw new Exception($"CSV row {i} does not match header length.");
                }

                var dict = new Dictionary<string, string>();
                for (int j = 0; j < headers.Length; j++)
                {
                    dict[headers[j].Trim()] = row[j].Trim();
                }
                data.Add(dict);
            }

            Console.WriteLine("CSV successfully read from: " + foundPath);
            return data;
        }
    }
}
