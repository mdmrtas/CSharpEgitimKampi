using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0_ForeachLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region   Foreach  Döngü 

            //Foreach( 1;2;3;4)

            //1: Değişken Türü
            //2: Değişken Adı
            //3: In
            //4: Liste, Koleksiyon ,Dizi

            //string[] cities = { "Ankara", "Milano", "Varşova", "Budapeşte", "İstanbul", "Bursa", "Trabzon" };

            //foreach (string x in cities)
            //{
            //    Console.WriteLine(x);
            //}


            //Bunu Aritmetik ifadeler için kullanılabilir.
            //Revers methodu ile tersten de yazdırabiliriz.

            //int[] numbers= { 1, 2, 88, 44, 65, 987, 225, 55516, 125478 };
            //Array.Reverse(numbers);
            //foreach (int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}

            //Verilen Dizideki Sadece Çift Sayıları listelemek istersek 

            //int[] numbers = { 2, 1, 22, 55, 10, 25, 85, 84, 93, 96 };
            //Console.WriteLine("Çift Sayılar");
            //foreach (int number in numbers)
            //{
            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}

            //Foreach Döngüsü içerisinde toplama işlemleri de yer alabilir.

            //int[] numbers = { 10, 20, 30, 40, 50, 60 };
            //Console.WriteLine("Dİzideki Sayıların Toplamı:");
            //int total = 0;
            //foreach (int number in numbers)
            //{
            //    total += number;
            //}
            //Console.WriteLine(total);



            //Listeler de de Foreach  döngüsünü de kullanabiliriz. 
            //Listelerde bir koleksiyon üyesidir.

            //List<int> numbers = new List<int>()
            //{
            //    1,2, 3, 4, 5, 6, 7,9
            //};

            //foreach (int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}


            // Bir kelimeyi harflerine  ayıran foreach döngüsü

            //string words = "Merhaba Dünya";

            //foreach (char word in words)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion

            #region Genel Tekrar Örnek Sınav Sistemi Uygulaması 

            // Kılavyeden öğrencinin isimlerini alalım 
            // Öğrencinin sınav notlarını alalım 
            // Ve öğrencinin ortalamasını hesaplayalım. 
            // Döngü Dizi ve Karar yapılarını kullanacaksın 

            Console.WriteLine("****** C# Eğitim Kampı Sınav Uygulaması *****");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();


            //Sınıftaki öğrenci sayısını kullanıcıdan alma
            Console.WriteLine("----------------------------");
            Console.Write("Sınıfınızda Kaç Öğrenci Bulunmakta: ");
            int studentCount=int.Parse(Console.ReadLine());
            Console.WriteLine("----------------------------");

            //Öğrenci isimlerini ve not ortalamalarını saklayacak diziler.
            string[] studentNames =new string[studentCount];
            double[] studentExamAvg= new double[studentCount];

            for (int i = 0; i < studentCount; i++)
            {
                Console.Write($"{i + 1}. Öğrencinin  İsmini Giriniz: ");
                studentNames[i] = Console.ReadLine();

                double totalExamResult = 0;

                //Her öğrenci için 3 sınav notu gireceksin.

                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"{studentNames[i]}. İsimli Öğrencinin {j+1}. Sınav Notunu Giriniz: ");
                    double value =double.Parse(Console.ReadLine());
                    totalExamResult+= value; //Notları topluyoruz 
                }
                Console.WriteLine();
                studentExamAvg[i]= totalExamResult/3;

            }


            //Sınav Ortalaması 
            for (int i = 0; i < studentCount; i++)
            {
                Console.WriteLine("-------------------------------");
                Console.WriteLine($"{studentNames[i]} adlı öğrencinin ortalaması: {studentExamAvg[i]}");
                Console.WriteLine();

                //Öğrencilerin ortalamalarının geçip kalma durumu 
                if (studentExamAvg[i] <= 55)
                {
                    Console.WriteLine($"{studentNames[i]}. Adlı Öğrenci Bu Dersten kaldınız. ");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"{studentNames[i]}. Adlı Öğrenci Bu Dersten Geçtiniz.");
                }
                Console.WriteLine("-------------------------------");
            }








            #endregion
            Console.Read();
        }
    }
}
