using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_LoopsWithStars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Alt alta 10 tane yıldız yazdırma
            //ALt alta yıldız oluşturma için kullanılır
            //for (int i=1;i<=10; i++)
            //{
            //    Console.WriteLine("*");
            //}
            #endregion

            #region Yan yana 10 tane yıldız yazdırma    
            //for(int i=1;i<=10;i++)
            //{
            //    Console.Write("*");
            //}

            #endregion

            #region Alt alta 10 tane yıldız oluşturma ama her satırda 10 tane yıldız olacak
            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine("**********");
            //}

            #endregion

            #region Dik ücgen yıldız oluşturma

            //for (int i = 1; i <= 10; i++) 
            //{
            //    for (int j = 1; j <= i; j++)// iç içe 2 döngü oluşruruyoruz sebebi ise ikinci döngüde j nin i ye kadar olarak yazdırması 
            //                                //gerekiyor   mesela i 1 ise j 1e kadar j 2 ise j 2 ye kadar j 3 ise j 3 e kadar gibi i kaç olduğunda
            //                                // j de o kadar yıldız yazdıracak
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            //}


            #endregion

            #region Tersten dik 3gen yıldız oluşturma
            //Tersten dik 3gen yıldız oluşturma
            //for (int i = 5;  i >= 1; i--)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            //}
            #endregion

            #region Dik ve ters dik 3gen yıldız oluşturma
            //Düz ve ters 2 dik 3genin birleştirilmiş hali 
            //for (int i = 1; i <= 5; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            //for (int m = 5; m >= 1; m--)
            //{
            //    for (int n = 1; n <= m; n++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Baklava dilimi uygulaması 

            //int n = 5;
            //for (int i = 1; i <= n; i++)
            //{
            //    for (int j = n - 1; j > 0; j--)
            //    {
            //        Console.Write(" ");//soldan 4 karakter boşluk bırakmamıza olanak sağlıyor.
            //    }

            //    for (int k = 1; k <= 2*i-1; k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //for (int i = n - 1; i >= 1; i--)
            //{
            //    for(int j=n-1;j>0;j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            #endregion


            #region Piramit uygulaması
            //int n = 5;
            //for (int i = 1; i <= n; i++)
            //{
            //Boşluklar için 
            //    for (int j = n - i; j > 0; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //Yıldızlar için
            //    for (int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");
            //    } 
            //    Console.WriteLine();
            //}
            #endregion

            #region Ters Piramit
            //int n = 5;
            //for (int i = n; i>=1; i--)
            //{
            //    //boşluklar
            //    for (int j = n - i;j> 0; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    //yıldızlar
            //    for (int k = 1; k <= 2 * i - 1; k++) 
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            #endregion




            Console.Read();
        }
    }
}
