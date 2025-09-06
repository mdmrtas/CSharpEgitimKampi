using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_MakingDecision
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ıf Else
            //Console.Write("Lütfen Şifreyi giriniz: ");
            //string password;
            //password=Console.ReadLine(); 
            //if (password == "abcd")
            //{
            //    Console.WriteLine("Şifreniz Doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Hatalı Şifre Girdiniz");
            //}



            // Birden fazla  şart da yazılabilir karar yapılarında 
            //Kullanıcıdan bir başkent bir tane de ülke alalım 

            //string capital, country;
            //Console.Write("Başkenti giriniz: ");
            //capital = Console.ReadLine();

            //Console.Write("Ülkeyi Giriniz: ");
            //country = Console.ReadLine();


            //if (capital == "ankara" & country == "Türkiye")
            //{
            //    Console.WriteLine("Bilgiler Eşleşti, Hoşgeldiniz");
            //}
            //else
            //{
            //    Console.WriteLine("Hatalı Eşleşme, Tekrar deneyiniz");
            //}


            // Sayılarda da işlemleri gerçekleştirebiliriz.

            //int number;
            //Console.Write("Sayıyı Giriniz: ");
            //number=int.Parse(Console.ReadLine());
            //if (number == 5)
            //{
            //    Console.WriteLine("Sayı doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Hatalı sayı girişi yapıldı ");
            //}

            //Bir sınav sonucunda öğrencinin not ortalamasını değerlendiren bir uygulama

            //int exam1, exam2, exam3,avarage;
            //string result="";

            //Console.WriteLine("Sınav1: ");
            //exam1=int.Parse(Console.ReadLine());

            //Console.WriteLine("Sınav2: ");
            //exam2=int.Parse(Console.ReadLine());

            //Console.WriteLine("Sınav3: ");
            //exam3 =int.Parse(Console.ReadLine());

            //avarage=(exam1+exam2+exam3)/3;
            //Console.WriteLine("Sınavların Ortalaması:"+avarage);

            //if (avarage > 0 & avarage <= 50)
            //{
            //    result = "Sonuc Vasat";
            //}
            //if (avarage > 50 & avarage <= 75)
            //{
            //    result = "İDARE EDER ";
            //}
            //if (avarage > 75 & avarage <= 100)
            //{
            //    result = "Mükemmel";
            //}

            //Console.WriteLine(result);


            //Şehir ile ilgili birden fazla durumlar "veyalar"

            //string city;
            //Console.WriteLine("Lütfen Şehiri Giriniz: ");
            //city = Console.ReadLine();


            //if (city == "bursa" | city == "trabzon" | city == "istanbul" | city == "muş")
            //{
            //    Console.WriteLine("Şehirler mevcut");
            //}
            //else
            //{
            //    Console.WriteLine("Şehir Bulunamadı");
            //}

            //EŞİT OLMAMA DURUMLARI DA VAR 

            //Console.WriteLine("Lütfen Kullanıcı Adını Giriniz");
            //string username =Console.ReadLine();

            //if (username != "admin")
            //{
            //    Console.WriteLine("Bu kullanıcı adı kabul edilemez ");
            //} 
            //else
            //{
            //    Console.WriteLine("Hoş Geldiniz ");
            //}
            #endregion,


            #region Mod İşlemleri 
            //aritmetik işlemlerde iki sayının birbirine bölümünü ifade eder 

            //int number;
            //number = 26;
            //int result = number % 5;
            //Console.WriteLine(result);

            //Console.WriteLine("Lütfen 1.Sayıyı Giriniz: ");
            //int number1=int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen 2. Sayıyı Giriniz");
            //int number2=int.Parse(Console.ReadLine());

            //int result = number1 % number2;
            //Console.WriteLine("1.Sayının 2.Sayıya bölümündene kalan = "+result); 

            //Sayıyının tek mi çift mi olduğuna bulabiliriz.

            //Console.WriteLine("Lütfen 1.Sayıyı giriniz: ");
            //int number1=int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen 2. sayıyı Giriniz");
            //int number2=int.Parse(Console.ReadLine());
            //int result=number1%number2;
            //Console.WriteLine(result);

            //if (result % 2 == 0)
            //{
            //    Console.WriteLine("Sayı Çift");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı Tektir ");
            //}
            #endregion


            #region Char değişkenler ile karar yapıları
            //Kılavyeden Girilen Harfe göre  takım eşlemeşi yapan uygulama
            //B veya b gelirse beşiktaş F ve f gelirse fenerbahçe vs. 

            //char team;
            //Console.WriteLine("Lütfen Takım sembolünü giriniz");
            //team=char.Parse(Console.ReadLine());//char dönüşüm işlemi yaptık 

            //if (team == 'b' | team == 'B')
            //{
            //    Console.WriteLine("Beşiktaş");
            //}
            //if (team == 'f' | team == 'F')
            //{
            //    Console.WriteLine("Fenerbahçe");
            //}
            //if (team == 'g' | team == 'G')
            //{
            //    Console.WriteLine("Galatasaray");
            //}










            #endregion


            #region Örnek Proje Uygulaması


            //Bir restoran menü uygulaması 


            //Console.WriteLine("***** C# Eğitim Kampı Restoran *****");
            //Console.WriteLine();
            //Console.WriteLine("----------------------------");
            //Console.WriteLine("1-Ana Yemekler");
            //Console.WriteLine("2-Çorbalar");
            //Console.WriteLine("3-Salatalar");
            //Console.WriteLine("4-Tatlılar");
            //Console.WriteLine("5-Pizzalar");
            //Console.WriteLine("----------------------------");
            //Console.WriteLine();


            //string menuItem;

            //Console.WriteLine("Detayını Görmek İstediğiniz Menüyü Seçiniz ");
            //menuItem= Console.ReadLine();   

            //if (menuItem == "1")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("--------------Ana Yemekler--------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Köri Soslu Tavuk");
            //    Console.WriteLine("2-Mangal Tavuk");
            //    Console.WriteLine("3-İçli Köfte");
            //    Console.WriteLine("4-Yaprak Sarma");
            //    Console.WriteLine("5-Adana Kebabı");
            //    Console.WriteLine("--------------Ana Yemekler--------------");
            //    Console.WriteLine();
            //}
            //if (menuItem == "2")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("--------------Çorbalar--------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Mercimek Çorbası");
            //    Console.WriteLine("2-Tavuk Suyu Corbası");
            //    Console.WriteLine("3-Domates Corbası");
            //    Console.WriteLine("4-Kellepaça Corbası");
            //    Console.WriteLine("5-Tarhana Çorbası");
            //    Console.WriteLine("--------------Çorbalar--------------");
            //    Console.WriteLine();
            //}
            //if (menuItem == "3")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("--------------Salatalar--------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Kaşık Salata");
            //    Console.WriteLine("2-Gavurdağı Salatası");
            //    Console.WriteLine("3-Tablacı Salatası");
            //    Console.WriteLine("4-Patlıcan Salatası");
            //    Console.WriteLine("5-Mevsim Salatası ");
            //    Console.WriteLine("--------------Salatalar--------------");
            //    Console.WriteLine();
            //}
            //if (menuItem == "4")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("--------------Tatlılar--------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Antep Baklavası");
            //    Console.WriteLine("2-Diyarbakır Burma Kadayıf");
            //    Console.WriteLine("3-Havuç Dilimi");
            //    Console.WriteLine("4-Fıstıklı Sarma");
            //    Console.WriteLine("5-Tulumba Tatlısı ");//Favorim
            //    Console.WriteLine("--------------Tatlılar--------------");
            //    Console.WriteLine();
            //}
            //if (menuItem == "5")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("--------------Pizzalar--------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Sucuklu Pizza");
            //    Console.WriteLine("2-Karışık Pizza");
            //    Console.WriteLine("3-Sucuk Kaşarlı Pizza");
            //    Console.WriteLine("4-Patlıcanlı Pizza");
            //    Console.WriteLine("5-Menemen Pizza");
            //    Console.WriteLine("--------------Pizzalar--------------");
            //    Console.WriteLine();
            //}


            #endregion

            #region Switch Case 
            //Swich kod bloğunun anahtarı case  ise anahtarın durumları diyebiliriz.

            //Klavyeden Girilen Sayıya göre yılın aylarını veren uygulamayı bulalım

            //Console.WriteLine("Lütfen AY Girişi Yapınız");
            //int montNumber=int.Parse(Console.ReadLine());


            //switch (montNumber) 
            //{
            //    case 1: Console.WriteLine("Ocak"); break;
            //    case 2: Console.WriteLine("Şubat");break;
            //    case 3: Console.WriteLine("Mart");break;
            //    case 4: Console.WriteLine("Nisan");break;
            //    case 5: Console.WriteLine("Mayıs");break;
            //    case 6: Console.WriteLine("Haziran");break;
            //    case 7: Console.WriteLine("Temmuz");break;
            //    case 8: Console.WriteLine("Ağustos");break;
            //    case 9: Console.WriteLine("Eylül"); break;
            //    case 10: Console.WriteLine("Ekim");break;
            //    case 11: Console.WriteLine("Kasım");break;
            //    case 12: Console.WriteLine("Aralık");break;
            //    default: Console.WriteLine("Hatalı veri girişi");break;
            //}




            #endregion

            #region Switch Case Kullanarak Hesap makinası yapalım 

            //int number1, number2, result;
            //char symbol;

            //Console.Write("1.Sayıyı Giriniz:");
            //number1=int.Parse(Console.ReadLine());

            //Console.Write("2.Sayıyı Giriniz:");
            //number2=int.Parse(Console.ReadLine());

            //Console.Write("Yapmak İstediğiniz İşlemi Seçiniz ");
            //symbol=char.Parse(Console.ReadLine());

            //switch(symbol)
            //{
            //    case '+':
            //        result = number1 + number2;
            //        Console.WriteLine("Sonuç Değeriniz: " + result);
            //        break;
            //    case '-':
            //        result = number1 - number2;
            //        Console.WriteLine("Sonuç Değeriniz: "+result);
            //        break;
            //    case '*':
            //        result = number1 * number2;
            //        Console.WriteLine("Sonuç Değeriniz: " + result);
            //        break;
            //    case '/':
            //        result=number1/number2;
            //        Console.WriteLine("Sonuç Değeriniz: " + result);
            //        break;
            //    default:Console.WriteLine("Hatalı Tuşlama Yaptınız ");break;
            //}
            #endregion
            //Console.Read();
        }
    }
}
