using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double
            //Ondalıklı değişkenler için kullanılır

            //double number;
            //number = 4.57;
            //Console.WriteLine(number);


            //Örneklendirme:

            //Console.WriteLine("***** Fiyat Listesi******");
            //Console.WriteLine();

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;


            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice=45;
            //potatoPrice = 9.87;
            //tomatoPrice = 5.75;

            //Console.WriteLine("----- Elmanın Birim Fiyatı-----"+applePrice+" TL");
            //Console.WriteLine("----- Portakalın Birim Fiyatı-----"+orangePrice+" TL");
            //Console.WriteLine("----- Çileğin Birim Fiyatı-----"+strawberryPrice+" TL");
            //Console.WriteLine("----- Patatesin Birim Fiyatı-----"+potatoPrice+" TL");
            //Console.WriteLine("----- Domatesin Birim Fiyatı-----"+tomatoPrice+" TL");

            //Console.WriteLine();
            //Console.WriteLine();

            //double appleGram, orangeGram, strawGram, potatoGram, tomatoGram;

            //appleGram = 3.855;
            //orangeGram = 2.197;
            //strawGram = 3.657;
            //potatoGram = 1.000;
            //tomatoGram = 2.000;

            //double appleTotalPrice = appleGram * applePrice;
            //double orangeToatalPrice=orangeGram * applePrice;
            //double strawTotalPrice = strawGram * strawberryPrice;
            //double potatoTotalPrice = potatoGram * potatoPrice;
            //double tomatoTotalPrice = tomatoGram * tomatoPrice;


            //Console.WriteLine("Alınan Ürün:Elma - "+"Birim Fiyatı: "+applePrice+"Gramaj: "+appleGram+"-Toplam Tutar:" + appleTotalPrice + " Tl dir");
            //Console.WriteLine("Alınan Ürün:Portakal - "+"Birim Fiyatı: "+orangePrice+"Gramaj: "+orangeGram+"-Toplam Tutar:" + orangeToatalPrice+ " Tl dir");
            //Console.WriteLine("Alınan Ürün:Çilek - "+"Birim Fiyatı: "+strawberryPrice+"Gramaj: "+strawGram+"-Toplam Tutar:" + strawTotalPrice+ " Tl dir");
            //Console.WriteLine("Alınan Ürün:Patates - "+"Birim Fiyatı: "+potatoPrice+"Gramaj: "+potatoGram+"-Toplam Tutar:" + potatoTotalPrice+ " Tl dir");
            //Console.WriteLine("Alınan Ürün:Domates - "+"Birim Fiyatı: "+tomatoPrice+"Gramaj: "+tomatoGram+"-Toplam Tutar:" + tomatoTotalPrice+ " Tl dir");

            //double shoppingTotalPrice= appleTotalPrice+orangeToatalPrice+strawTotalPrice+potatoTotalPrice+tomatoTotalPrice;

            //Console.WriteLine();
            //Console.WriteLine();

            //Console.WriteLine("Alışverişin Toplam Tutarı: " + shoppingTotalPrice + "Tl dir");
            //Console.WriteLine("Keyifli Alışverişler Yine Bekleriz.");

            #endregion

            #region Char Değişkenler

            //Her karaktere tek tek erişmek için kullanılır 
            // tek tırnak içerisinde kullanılır  ''. 

            //char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);
            #endregion

            #region Klawyeden Veri Girişleri String Değişkenler
            ////C# Hava Yolları Yolcu Bilgisi Uygulaması 

            //Console.WriteLine("***** C# Hava Yolları Yolcu Bilgileri *****");
            //Console.WriteLine();

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;

            //Console.Write("Yolcu Adı: ");
            //passengerName= Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname= Console.ReadLine();

            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict= Console.ReadLine();

            //Console.Write("Şehir Bilgisi: ");
            //passengerCity= Console.ReadLine();

            //Console.Write("Yaş Bilgisi: ");
            //passengerAge= Console.ReadLine();


            //Console.Write("Tc Kimlik Bilgisi: ");
            //passengerIdentityNumber= Console.ReadLine();


            //Console.WriteLine();

            //Console.WriteLine("------------------------------");
            //Console.WriteLine("Yolcu: " + passengerName +" " + passengerSurname);
            //Console.WriteLine("Nereye: " + passengerDistrict +" " +passengerCity);
            //Console.WriteLine("Yaş: " + passengerAge);
            //Console.WriteLine("Tc Kimlik No: " +passengerIdentityNumber);
            //Console.WriteLine("------------------------------");
            #endregion

            #region Klawyeden Tam Sayı Girişleri ve Dönüşümleri

            //int shoesPrice, computerPrice, tvPrice,chairPrice;
            //shoesPrice = 1000;
            //computerPrice = 1500; 
            //tvPrice = 5500;
            //chairPrice = 1550;

            //int shoesCount, computerCount, tvCount, chairCount;

            //Console.WriteLine("Lütfen Aldığınız Ayakkabı Sayısını Giriniz");
            //shoesCount=int.Parse(Console.ReadLine()); //Parse Dönüşüm İşlemlerinde Kullanılan Bir method dur 16 / 32 /64 gibi dönüşümler sağlar

            //Console.WriteLine("Lütfen Aldığınız Bilgisayar Sayısını Giriniz");
            //computerCount=int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen Aldığınız Televizyon Sayısını Giriniz");
            //tvCount=int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen Aldığınız Sandalye Sayısını Giriniz");
            //chairCount=int.Parse(Console.ReadLine());


            //int totalPrice=shoesCount*shoesPrice+computerCount*computerPrice+tvPrice*tvCount+chairPrice*chairCount;

            //Console.WriteLine("Toplam Ödenecek Tutar: " + totalPrice + " TL dir");
            #endregion
             
            #region Klavyeden Ondalıklı sayı işlemleri

            //double exam1, exam2,exam3,result;

            //Console.WriteLine("1.Sınav Notunu Giriniz: " );
            //exam1=double.Parse(Console.ReadLine());

            //Console.WriteLine("2.Sınav Notunu Giriniz:");
            //exam2=double.Parse(Console.ReadLine());


            //Console.WriteLine("3.Sınav Notunu Giriniz: ");
            //exam3=double.Parse(Console.ReadLine());


            //result = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalamanız: " + result);
            #endregion

            #region Klavyeden Karakter Girişleri

            //char gender;
            //Console.WriteLine("Lütfen Cinsiyetinizi Seçiniz:");
            //gender=char.Parse(Console.ReadLine());

            //Console.WriteLine("Seçtiğiniz Cinsiyet: " + gender); 

            #endregion




        }

    }
}
