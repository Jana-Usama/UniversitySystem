using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace UniSystem
{
    internal class CSVReader
    {
        public static List<Students> LoadStudents(string path)
        {
            List<Students> list = new List<Students>();
            if (!File.Exists(path)) return list;
            string[] lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] d = lines[i].Split(',');
                if (d.Length < 8) continue;
                int.TryParse(d[0], out int id);
                double.TryParse(d[5], NumberStyles.Any, CultureInfo.InvariantCulture, out double gpa);
                list.Add(new Students(d[3], id, d[6], d[7], gpa, d[4]));
            }
            return list;
        }

        public static List<Professor> LoadProfessors(string path)
        {
            List<Professor> list = new List<Professor>();
            if (!File.Exists(path)) return list;
            string[] lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] d = lines[i].Split(',');
                if (d.Length < 4) continue;
                int.TryParse(d[0], out int id);
                List<string> subs = new List<string>();
                for (int j = 4; j < d.Length; j++)
                    if (!string.IsNullOrWhiteSpace(d[j])) subs.Add(d[j].Trim());
                list.Add(new Professor(d[1], id, d[2], d[3], subs));
            }
            return list;
        }
    }
}