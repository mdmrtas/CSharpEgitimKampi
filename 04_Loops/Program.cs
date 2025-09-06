using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Döngüler For Döngüsü
            //For Döngüsü 3 adet paremetresi vardır 
            //For(x;y;z)
            //x:Başlangıç
            //y:bitiş
            //z:artış yada azalış 

            //int i;
            //for (i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine("C# Eğitim Kampı");
            //}

            //1 den 20 kadar olan sayıları yazmak için:

            //for (int i = 1; i <= 11; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //1 ila 50 arasında sayıları bu kez 3 3 artırarak yazdırsın.

            //for (int i = 3; i <= 50; i = i + 3)
            //{
            //    Console.WriteLine(i);
            //}

            // Bitiş değeri kullanıcıdan alınabilir.

            //Console.WriteLine("Lütfen ekrana yazılması istediğiniz adedi giriniz");
            //int finishValue=int.Parse(Console.ReadLine());

            //for (int i = 1; i <= finishValue; i++)
            //{
            //    Console.WriteLine("Yaşasın Cumhuriyer");
            //}

            #endregion

            #region For Döngüsü ile Karar Yapıları 

            //1 ile 100 arasında 5 tam bölünebilen sayıları yazdırsın
            //for (int i = 1; i <= 100; i++)
            //{
            //    if (i % 5 == 0)
            //    {
            //        Console.WriteLine("5'e Tam Bölünene Sayılar:" + i);
            //    }
            //}

            //Ardışık sayıları toplayalım.

            //int totalValue = 0;

            //for (int i = 1; i <= 10;i++ )
            //{
            //    totalValue += i;
            //    Console.WriteLine( totalValue );
            //}

            // 1 ile 20 arasındaki çift sayıların toplamını bulan sayıları yazdıralım.

            //int totalValue = 0;

            //for (int i = 1; i <= 20; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        totalValue += i;
            //        Console.WriteLine(i);
            //    }

            //}
            //Console.WriteLine("--------");
            //Console.WriteLine(totalValue);

            //1 ila 50 arasında 7 ye tam bölünen kaç adet sayı olduğunu bulalım 

            //int count = 0;

            //for (int i = 1; i <= 50; i++)
            //{
            //    if (i % 7 == 0)
            //    {
            //        count++;
            //        Console.WriteLine(i);
            //    }
            //}
            //Console.WriteLine("----------");
            //Console.WriteLine(count);



            #endregion

            #region Bakteri Sorusu Güzel Bir Örnek

            // Bir bakteri türü her saat sonunda kendisini 2 ye bölerek çoğaltıyor 24 saatin sonunda toplamda kaç bakteri olur.

            //int bacterium = 1;
            //for (int i = 1; i <= 24; i++)
            //{

            //    bacterium *= 2;
            //    Console.WriteLine(i +".Saat Sonra "+bacterium);
            //}

            #endregion

            #region While Döngüsü

            //Şart Sağlandığı sürece devam eden bir döngü türüdür.

            //While(Şart)
            //{
            // İşlemler
            // }
            //int i = 1;
            //while (i <= 10)
            //{
            //    Console.WriteLine("Merhaba Dünya ");
            //    i++;
            //}

            //Karar yapılarıyla beraber kullanılabilir. 
            //1 İle 30 arasında 3 tam bölünebilen sayıları yazdıralım

            //int Number = 1;
            //while (Number <= 30)
            //{
            //    if (Number % 3 == 0)
            //    {
            //        Console.WriteLine("3'e Tam bölünene sayılar: "+Number);
            //    }
            //    Number++;
            //}

            //1 ile 10 arasındaki sayıların toplamını yazdıralım 

            //int totalValue = 0;
            //int i=1;
            //while (i <= 10)
            //{
            //    totalValue += i;
            //    i++;
            //}
            //Console.WriteLine(totalValue);
            #endregion

            #region Örnek Sınav sorusu
            // Kılavyeden Girilen 3 basamaklı sayının basamakları toplamını hesaplayan kodu yazınız.

            //456

            //Console.WriteLine("Lütfen üç basamaklı bir sayı giriniz ");
            //int number=int.Parse(Console.ReadLine());
            //int ones, tens, hundreds;
            //int sum;
            //ones = number % 10; //Birler basamağı için
            //tens=(number % 100)/10;//Onlar basamağı için ilk olarak modunu alacağız sonra 10 böleceğiz
            //hundreds = number / 100;
            //Console.WriteLine("Basamak değerlerimiz Yüz Basamağı: " + hundreds + " Onlar Basamağı: " + tens + " Birler basamağı: " + ones);
            //sum = ones + tens + hundreds;
            //Console.WriteLine("Girilen Sayının Basamakları toplamı: " + sum);
            

            #endregion
        }
    }
}
