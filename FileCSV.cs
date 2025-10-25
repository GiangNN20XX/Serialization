using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serialization
{
    class Country
    {
        public string? StartIP { get; set; }
        public string? EndIP { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }

        public override string ToString() => $"{Name} ({Code}): {StartIP} - {EndIP}";
    }

    internal class FileCSV
    {
        public static void Test()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "countries.csv");
            if (!File.Exists(path))
            {
                Console.WriteLine("Khong tim thay file CSV!");
                return;
            }

            List<Country> list = new List<Country>();
            foreach (string line in File.ReadAllLines(path))
            {
                string[] p = line.Split(',');
                list.Add(new Country
                {
                    StartIP = p[0].Trim('"'),
                    EndIP = p[1].Trim('"'),
                    Code = p[4].Trim('"'),
                    Name = p[5].Trim('"')
                });
            }

            Console.WriteLine("Danh sách quoc gia:");
            list.ForEach(c => Console.WriteLine(c));
        }
    }
}
