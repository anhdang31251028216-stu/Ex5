using System;
using System.Linq;

namespace CSharpFunctionsExercisesComplete
{
    class Program
    {
        static void Main(string[] args)
        {
            // Cấu hình hiển thị tiếng Việt có dấu trên Console
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("========== TỔNG HỢP 20 BÀI TẬP C# ==========\n");

            // --- BÀI 1 ĐẾN 5 ---
            Console.WriteLine("Bài 1 - Tổng (15 + 25): " + TinhTong(15, 25));
            Console.WriteLine("Bài 2 - Số 7 có phải số chẵn? " + KiemTraChan(7));
            Console.WriteLine("Bài 3 - Max(12, 45, 28): " + TimMax(12, 45, 28));
            Console.WriteLine("Bài 4 - 5!: " + TinhGiaiThua(5));
            Console.WriteLine("Bài 5 - Số 17 là số nguyên tố? " + KiemTraNguyenTo(17));

            Console.WriteLine("\n--------------------------------------------\n");

            // --- BÀI 6 ĐẾN 10 ---
            Console.WriteLine("Bài 6 - Fibonacci thứ 7: " + Fibonacci(7));
            Console.WriteLine("Bài 7 - Đảo chuỗi 'CSharp': " + DaoNguocChuoi("CSharp"));
            Console.WriteLine("Bài 8 - Chuỗi 'madam' đối xứng? " + KiemTraDoiXung("madam"));

            int[] mangTest = { 4, 2, 8, 1, 5 };
            Console.WriteLine("Bài 9 - Tổng mảng [4, 2, 8, 1, 5]: " + TongMang(mangTest));

            TimMinMax(mangTest, out int min, out int max);
            Console.WriteLine($"Bài 10 - Mảng trên có Min = {min}, Max = {max}");

            Console.WriteLine("\n--------------------------------------------\n");

            // --- BÀI 11 ĐẾN 15 ---
            Console.WriteLine("Bài 11 - Số nguyên âm trong 'Hello World': " + DemNguyenAm("Hello World"));
            Console.WriteLine("Bài 12 - 2^3: " + TinhLuyThua(2, 3));
            Console.WriteLine("Bài 13 - UCLN(24, 36): " + UCLN(24, 36));
            Console.WriteLine("Bài 14 - BCNN(24, 36): " + BCNN(24, 36));
            Console.WriteLine("Bài 15 - Năm 2024 là năm nhuận? " + KiemTraNamNhuan(2024));

            Console.WriteLine("\n--------------------------------------------\n");

            // --- BÀI 16 ĐẾN 20 ---
            Console.WriteLine("Bài 16 - Hệ nhị phân của số 10: " + ThapPhanSangNhiPhan(10));
            Console.WriteLine("Bài 17 - Số từ trong 'Hoc  lap  trinh  C#': " + DemSoTu("Hoc  lap  trinh  C#"));

            int[] mangXep = { 9, 3, 7, 1 };
            SapXepMangTangDan(mangXep);
            Console.WriteLine("Bài 18 - Mảng sau khi sắp xếp: " + string.Join(", ", mangXep));

            Console.WriteLine("Bài 19 - Trung bình cộng mảng [4, 2, 8, 1, 5]: " + TinhTrungBinh(mangTest));
            Console.WriteLine("Bài 20 - 'listen' và 'silent' là Anagram? " + KiemTraAnagram("listen", "silent"));

            Console.WriteLine("\n============================================");
            Console.ReadLine();
        }

        // =======================================================
        // PHẦN 1: CÁC BÀI TỪ 1 ĐẾN 5
        // =======================================================

        static int TinhTong(int a, int b) => a + b;

        static bool KiemTraChan(int n) => n % 2 == 0;

        static int TimMax(int a, int b, int c) => Math.Max(Math.Max(a, b), c);

        static long TinhGiaiThua(int n)
        {
            if (n < 0) return 0;
            long ketQua = 1;
            for (int i = 1; i <= n; i++) ketQua *= i;
            return ketQua;
        }

        static bool KiemTraNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        // =======================================================
        // PHẦN 2: CÁC BÀI TỪ 6 ĐẾN 20
        // =======================================================

        // Bài 6
        static int Fibonacci(int n)
        {
            if (n <= 1) return n;
            int a = 0, b = 1, c = 0;
            for (int i = 2; i <= n; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }
            return c;
        }

        // Bài 7
        static string DaoNguocChuoi(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        // Bài 8
        static bool KiemTraDoiXung(string s)
        {
            string reversed = DaoNguocChuoi(s);
            return s.Equals(reversed, StringComparison.OrdinalIgnoreCase);
        }

        // Bài 9
        static int TongMang(int[] arr)
        {
            int sum = 0;
            foreach (int num in arr) sum += num;
            return sum;
        }

        // Bài 10
        static void TimMinMax(int[] arr, out int min, out int max)
        {
            min = arr[0];
            max = arr[0];
            foreach (int num in arr)
            {
                if (num < min) min = num;
                if (num > max) max = num;
            }
        }

        // Bài 11
        static int DemNguyenAm(string s)
        {
            char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
            return s.Count(c => vowels.Contains(c));
        }

        // Bài 12
        static double TinhLuyThua(double x, int y) => Math.Pow(x, y);

        // Bài 13
        static int UCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (a != 0 && b != 0)
            {
                if (a > b) a %= b;
                else b %= a;
            }
            return a | b;
        }

        // Bài 14
        static int BCNN(int a, int b)
        {
            if (a == 0 || b == 0) return 0;
            return (Math.Abs(a * b)) / UCLN(a, b);
        }

        // Bài 15
        static bool KiemTraNamNhuan(int nam)
        {
            return (nam % 4 == 0 && nam % 100 != 0) || (nam % 400 == 0);
        }

        // Bài 16
        static string ThapPhanSangNhiPhan(int n)
        {
            return Convert.ToString(n, 2);
        }

        // Bài 17
        static int DemSoTu(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            return s.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        // Bài 18
        static void SapXepMangTangDan(int[] arr)
        {
            Array.Sort(arr);
        }

        // Bài 19
        static double TinhTrungBinh(int[] arr)
        {
            if (arr.Length == 0) return 0;
            return (double)TongMang(arr) / arr.Length;
        }

        // Bài 20
        static bool KiemTraAnagram(string s1, string s2)
        {
            if (s1.Length != s2.Length) return false;
            char[] a1 = s1.ToLower().ToCharArray();
            char[] a2 = s2.ToLower().ToCharArray();
            Array.Sort(a1);
            Array.Sort(a2);
            return new string(a1) == new string(a2);
        }
    }
}