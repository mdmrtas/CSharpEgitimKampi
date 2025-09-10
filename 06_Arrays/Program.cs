using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _06_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Temel Dizi Örnekleri
            //Aynı veri tipindeki cok sayıdaki verileri bir arada tutmak için kullanılan verilerdir.
            //2.4.6.8.9
            // bursa,izmir,malatya,istanbul

            //DeğişkenTürü [] DiziAdı = new Değişkentürü[ELEMAN SAYISI] ŞEKLİNDE GÖSTERİMİ VARDIR

            //string[] colors = new string[4];
            //colors[0] = "Kırmızı";
            //colors[1] = "Beyaz";
            //colors[2] = "Mavi";
            //colors[3] = "Turuncu";

            //Console.WriteLine(colors[3]);



            //string[] cities = new string[5];
            //cities[0] = "Türkiye";
            //cities[1] = "Bulgaristan";
            //cities[2] = "Azerbaycan";
            //cities[3] = "Roma";
            //cities[4] = "İtalya";

            //Console.WriteLine(cities[0]);


            //Bir dizi içerisinde TUTULAN DİZİ DEĞERİ YAZILMAZSA ÖRNEK 8 YAZILMADI CIKTI OLARAK 0 VERİR 
            //int[] numbers = new int[10];
            //numbers[0] = 70;
            //numbers[1] = 72;
            //numbers[2] = 98;
            //numbers[3] = 986;
            //numbers[9] = 254;

            //Console.WriteLine(numbers[8]);

            //Dizilerin farklı gösterimi de bulunmakta kaç değer olacağını belirtmemize gerek yok.

            //string[] cities = { "ANKARA", "BERLİN", "ROMA", "ATİNA" };
            //Console.WriteLine(cities[0]);

            #endregion

            #region Dizideki Tüm Elemanları Listeleme

            //string[] colors = { "SiYAH", "BEYAZ", "KIRMIZI", "YEŞİL", "MOR", "MAVİ", "EFLATUN" };

            //for (int i = 0; i < colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}


            //int[] numbers = { 78, 75, 96, 236, 557, 79, 55, 4228, 698, 23, 125, 664 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            //Char[] sembols = { 'a', 'x', '/', '*', '-' };

            //for (int i = 0; i < sembols.Length; i++)
            //{
            //    Console.WriteLine(sembols[i]);
            //}


            //Dizideki en büyük eleamanı bulan dizi sorusu 

            //int[] myArray = { 25, 88, 98, 68, 99, 158, 321 };

            //int maxNumber = myArray[0];

            //for (int i = 0; i < myArray.Length; i++)
            //{
            //    if (myArray[i] > maxNumber)
            //    {
            //        maxNumber = myArray[i];
            //    }
            //}
            //Console.WriteLine(maxNumber);

            #endregion

            #region Dizi Methodları
            //Length değeri dizi uzunluğu yani

            //string[] persons = { "Muhammed", "Abdullah", "Enes", "ibrahim", "Abdulkadir" };
            //Console.WriteLine(persons.Length);



            //Bu metot, bir diziyi veya listeyi küçükten büyüğe (artan) doğru sıralar.
            //Örneğin, [3, 1, 4, 2] şeklindeki bir diziyi [1, 2, 3, 4] şeklinde sıralamak için kullanılır.  
            //int[] numbers = { 2, 1, 9, 5, 88, 41, 55, 99, 102 };
            //Array.Sort(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}

            //Bu metot, bir dizinin veya listenin elemanlarının sırasını tersine çevirir.
            //Örneğin, [1, 2, 3, 4] şeklindeki bir diziyi [4, 3, 2, 1] haline getirmek için kullanılır.
            //int[] numbers = { 22, 55, 99, 45, 36, 85, 0, 102, 222, 876 };
            //Array.Reverse(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}


            //İndexOf Methodu  bir dizede (string) belirli bir karakterin veya alt dizenin (substring) ilk geçtiği yerin indeks numarasını bulmak için kullanılır

            //string[] customer = { "ALİ", "BARAN", "MEHMET", "SEFA", "Gamze"};
            //int index = Array.IndexOf(customer, "Gamze");
            //Console.WriteLine(index);


            //Max ve Min Methodları. Bir dizideki maksimum değeri ve minumum değeri bulmamıza olanak sağlar.

            //int[] numbers = { 2, 88, 54, 66, 78, 987, 123, 21, 0 };
            //Console.WriteLine("Dizinin Maksimum değeri:"+numbers.Max());
            //Console.WriteLine("Dizinin Minumum Değeri: "+numbers.Min());



            #endregion

            #region Kullanıcıdan değer alma 

            //string[] cities = new string[5];
            //for (int i = 0; i < cities.Length; i++)
            //{
            //    Console.Write($"Lütfen {i+ 1}. Şehiri Giriniz:");
            //    cities[i] = Console.ReadLine();
            //}

            //Console.WriteLine();
            //Console.WriteLine("-----------------------");

            //for (int i = 0; i < cities.Length; i++)
            //{
            //    Console.WriteLine(cities[i]);
            //}

            // Bir tam sayı dizisi oluşturup dizideki tüm elemanların toplamı 

            //int[] number = { 2, 55, 42, 65, 78, 12, 25, 11 };
            //int numberToplam = 0;

            //for (int i = 0; i < number.Length; i++)
            //{
            //    numberToplam += number[i];
            //}
            //Console.WriteLine(numberToplam);

            //Bir dizi oluşturalım oluşturduğumuz dizideki sayıları tev-k ve çift olarak ayrı ayrı listeleme

            //int[] numbers = { 22, 11, 55, 78, 96, 65, 62, 20, 13, 16 };

            //Console.WriteLine("Çift Sayılar: ");
            //Console.WriteLine();
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine( numbers[i]);
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine("--------------");
            //Console.WriteLine("Tek Sayılar");
            //Console.WriteLine();

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 1)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            #endregion
            //Console.Read();
        }
    }
}
