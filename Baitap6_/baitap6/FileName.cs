using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
namespace Baitap6_.baitap6
{
    internal class FileName
    {
        static void Main(string[] args)
        
        {
            
            //Part 1
            //Create a random integer values array, then create functions that:
            Random rand = new Random();
            int[] arr = new int[10];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(1, 99);
            }
            Console.WriteLine("Mảng ban đầu là " + string.Join(",", arr));
            //1.to calculate the average value of array elements.
            double tong = 0;
            foreach (int so in arr)
            {
                tong += so;
            }
            double tbinh = tong / arr.Length;
            Console.WriteLine($" Trung binh các phan tu trong mang là :{tbinh}");
            //2.to test if an array contains a specific value.
            int socheck = int.Parse(Console.ReadLine());
            Console.WriteLine($"So {socheck} co o trong mang nay khong?");
            bool timthay = false;
            foreach (int so in arr)
                if (socheck == so)
                { timthay = true; }
            if (timthay == true)
            {
                Console.WriteLine("So nay co trong mang");
            }
            else Console.WriteLine("So nay khong co trong mang ");
            //3.to find the index of an array element
            Console.WriteLine($"So {socheck} nam o vi tri so may trong mang ?");
            int index = Array.FindIndex(arr, x => x == socheck);
            if (index >= 0)
            {
                Console.WriteLine($" So {socheck} nam o vi tri so {index + 1}");
            }
            else { Console.WriteLine($"So {socheck} khong nam trong mang"); }
            //4.to remove a specific element from an array.
            List<int> newArr = new List<int>();
            foreach (int so in arr)
            {
                if (so != socheck)
                {
                    newArr.Add(so);
                }
            }
            Console.WriteLine("Mang sau khi xoa phan tu là " + string.Join(",", newArr));
            //5.to find the maximum and minimum value of an array.
            int max = arr[0];
            int min = arr[0];
            foreach (int so in newArr)
            {
                if (so > max) max = so;
                if (so < min) min = so;
            }
            Console.WriteLine($"'Gia tri lon nhat cua mang la :{max}, gia tri nho nhat cua mang la :{min}");
            //6.to reverse an array of integer values.
            int[] reverseArr = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                reverseArr[i] = arr[arr.Length - 1 - i];
            }
            Console.WriteLine("Mang sau khi dao nguoc la :" + string.Join(",", reverseArr));
            //7.to find duplicate values in an array of values.
            List<int> trunglap = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j] && !trunglap.Contains(arr[i]))
                    {
                        trunglap.Add(arr[i]);
                    }
                }
            }
            if (trunglap.Count > 0)
            {
                Console.WriteLine("Cac gia tri trung lap trong mang la :" + string.Join(",", trunglap));
            }
            else { Console.WriteLine("Mang khong co so trung nhau"); }
            //8.to remove duplicate elements from an array.
            List<int> duynhat = new List<int>();
            foreach (int so in arr)
            {
                if (!duynhat.Contains(so))
                { duynhat.Add(so); }
            }
            Console.WriteLine("Mang sau khi xoa cac phan tu trung lap la:" + string.Join(",", duynhat));
            //Part 2
            //Create a C# program that
            //Requests 10 integers from the user and orders them by implementing the bubble sort algorithm.
            int[] numbers = new int[10];
            Console.WriteLine("Nhap vao 10 so nguyen:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"So thu {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = 0; j < numbers.Length - 1 - i; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Sorted numbers: " + string.Join(", ", numbers));
            //Request a sentence from the user, then ask to enter a word.Search if the word appears in the phrase using the linear search algorithm.
            Console.WriteLine("\nNhap vao 1 cau:");
            string cau = Console.ReadLine();
            Console.Write("Nhap tu can tim: ");
            string tu = Console.ReadLine();
            int position = -1;
            for (int i = 0; i <= cau.Length - tu.Length; i++)
            {
                int j;
                for (j = 0; j < tu.Length; j++)
                {
                    if (cau[i + j] != tu[j])
                    {
                        break;
                    }
                }
                if (j == tu.Length)
                {
                    position = i;
                    break;
                }
            }
            if (position != -1)
                Console.WriteLine(position != -1
                  ? $"Tu '{tu}' khong tim thay tai vi tri {position} trong cau."
                  : $"Tu '{tu}' khong duoc tim thay trong cau.");
            bool found = LinearSearch(cau, tu);
            Console.WriteLine(found
                ? $"Tu \"{tu}\" co xuat hien trong cau."
                : $"Tu \"{tu}\" khong xuat hien trong cau.");
            static bool LinearSearch(string sentence, string word)
            {
                string[] words = sentence.Split(' ');
                foreach (string w in words)
                {
                    if (w.Equals(word, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                return false;
            }
        }
    }


    }
