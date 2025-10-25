using System;
using System.Collections.Generic;
using System.IO;

namespace Serialization
{
    class SanPham
    {
        public string? MaSP { get; set; }
        public string? TenSP { get; set; }
        public string? HangSX { get; set; }
        public double? Gia { get; set; }
        public string? MoTa { get; set; }

        public override string ToString()
        {
            return $"{MaSP} | {TenSP} | {HangSX} | {Gia} | {MoTa}";
        }
    }

    internal class XuLyFile
    {
        static string filePath = "sanpham.txt";

        public static void Test()
        {
            List<SanPham> ds = new List<SanPham>();
            int chon;

            do
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1. Them san pham");
                Console.WriteLine("2. Ghi vao file");
                Console.WriteLine("3. Doc tu file");
                Console.WriteLine("4. Tim kiem theo ma");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon: ");

                if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

                switch (chon)
                {
                    case 1:
                        ds.Add(NhapSanPham());
                        break;
                    case 2:
                        GhiFile(ds);
                        break;
                    case 3:
                        ds = DocFile();
                        HienThi(ds);
                        break;
                    case 4:
                        Console.Write("Nhap ma can tim: ");
                        string? ma = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(ma))
                            TimKiem(ds, ma);
                        else
                            Console.WriteLine("Ban chua nhap ma.");
                        break;
                    case 0:
                        Console.WriteLine("Thoat chuong trinh...");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            } while (chon != 0);
        }

        static SanPham NhapSanPham()
        {
            SanPham sp = new SanPham();
            Console.Write("Ma san pham: "); sp.MaSP = Console.ReadLine();
            Console.Write("Ten san pham: "); sp.TenSP = Console.ReadLine();
            Console.Write("Hang san xuat: "); sp.HangSX = Console.ReadLine();

            Console.Write("Gia: ");
            string? inputGia = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputGia) && double.TryParse(inputGia, out double gia))
                sp.Gia = gia;
            else
                sp.Gia = 0;

            Console.Write("Mo ta: "); sp.MoTa = Console.ReadLine();
            return sp;
        }

        static void GhiFile(List<SanPham> ds)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    foreach (var sp in ds)
                        sw.WriteLine($"{sp.MaSP}|{sp.TenSP}|{sp.HangSX}|{sp.Gia}|{sp.MoTa}");
                }
                Console.WriteLine("Da ghi vao file!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi khi ghi file: " + ex.Message);
            }
        }

        static List<SanPham> DocFile()
        {
            List<SanPham> ds = new List<SanPham>();
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File không ton tai!");
                return ds;
            }

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        // file uses '|' as separator
                        string[] parts = line.Split('|');
                        if (parts.Length >= 5)
                        {
                            double gia = 0;
                            string partGia = parts[3].Trim();
                            if (!string.IsNullOrWhiteSpace(partGia))
                                double.TryParse(partGia, out gia);

                            ds.Add(new SanPham
                            {
                                MaSP = parts[0].Trim(),
                                TenSP = parts[1].Trim(),
                                HangSX = parts[2].Trim(),
                                Gia = gia,
                                MoTa = parts[4].Trim()
                            });
                        }
                        else
                        {
                            // bỏ qua dòng không hợp lệ hoặc log nếu cần
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi khi doc file: " + ex.Message);
            }

            return ds;
        }

        static void HienThi(List<SanPham> ds)
        {
            Console.WriteLine("\n--- DANH SÁCH SAN PHAM ---");
            if (ds.Count == 0)
            {
                Console.WriteLine("(Trong)");
                return;
            }

            foreach (var sp in ds)
                Console.WriteLine(sp);
        }

        static void TimKiem(List<SanPham> ds, string ma)
        {
            if (string.IsNullOrWhiteSpace(ma))
            {
                Console.WriteLine("Ma rong, khong the tim.");
                return;
            }

            var sp = ds.Find(x => string.Equals(x.MaSP?.Trim(), ma.Trim(), StringComparison.OrdinalIgnoreCase));
            if (sp != null)
                Console.WriteLine("Tim thay: " + sp);
            else
                Console.WriteLine("Khong tim thay san pham co ma nay!");
        }
    }
}