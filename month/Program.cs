using System;
using System.Collections.Generic;

namespace AptekProqrami
{
    class Derman
    {
        public string Ad;
        public double Qiymet;
        public int Say;

        public Derman(string ad, double qiymet, int say)
        {
            Ad = ad;
            Qiymet = qiymet;
            Say = say;
        }
    }

    class Program
    {
        static List<Derman> dermanlar = new List<Derman>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("---- APTEK ----");
                Console.WriteLine("1 - Dermanlara bax");
                Console.WriteLine("2 - Derman elave et");
                Console.WriteLine("3 - Axtaris");
                Console.WriteLine("4 - Satis et");
                Console.WriteLine("0 - Cixis");
                Console.Write("Secim: ");
                string secim = Console.ReadLine();

                if (secim == "0")
                {
                    break;
                }

                switch (secim)
                {
                    case "1":
                        hamisinigoster();
                        break;

                    case "2":
                        dermanelaveet();
                        break;

                    case "3":
                        Console.Write("Axtardiginiz adi yazin: ");
                        string axtaris = Console.ReadLine().ToLower();
                        bool tapildi = false;

                        for (int i = 0; i < dermanlar.Count; i++)
                        {
                            if (dermanlar[i].Ad.ToLower().Contains(axtaris))
                            {
                                Console.WriteLine(dermanlar[i].Ad + " - " + dermanlar[i].Qiymet + " AZN (" + dermanlar[i].Say + " eded)");
                                tapildi = true;
                            }
                        }

                        if (tapildi == false)
                        {
                            Console.WriteLine("Tapilmadi.");
                        }
                        break;

                    case "4":
                        satiset();
                        break;

                    default:
                        Console.WriteLine("Duzgun reqem secin!");
                        break;
                }

                Console.WriteLine("\nDavam etmek ucun bir duymeye basin...");
                Console.ReadKey();
            }
        }

        static void hamisinigoster()
        {
            if (dermanlar.Count == 0)
            {
                Console.WriteLine("Hele derman elave edilmeyib.");
                return;
            }

            for (int i = 0; i < dermanlar.Count; i++)
            {
                Console.WriteLine((i + 1) + ") " + dermanlar[i].Ad + " | " + dermanlar[i].Qiymet + " AZN | Say: " + dermanlar[i].Say);
            }
        }

        static void dermanelaveet()
        {
            Console.Write("Dermanin adi: ");
            string ad = Console.ReadLine();

            if (ad == "")
            {
                Console.WriteLine("Ad bos qala bilmez.");
                return;
            }

            Console.Write("Qiymeti: ");
            double qiymet = Convert.ToDouble(Console.ReadLine());

            Console.Write("Sayi: ");
            int say = Convert.ToInt32(Console.ReadLine());

            bool varidi = false;
            for (int i = 0; i < dermanlar.Count; i++)
            {
                if (dermanlar[i].Ad.ToLower() == ad.ToLower())
                {
                    dermanlar[i].Say = dermanlar[i].Say + say;
                    dermanlar[i].Qiymet = qiymet;
                    Console.WriteLine("Stok yenilendi, hazirda " + dermanlar[i].Say + " eded var.");
                    varidi = true;
                    break;
                }
            }

            if (varidi == false)
            {
                dermanlar.Add(new Derman(ad, qiymet, say));
                Console.WriteLine("Elave olundu.");
            }
        }

        static void satiset()
        {
            if (dermanlar.Count == 0)
            {
                Console.WriteLine("Anbarda derman yoxdur.");
                return;
            }

            Console.Write("Satilacaq dermanin adi: ");
            string ad = Console.ReadLine().ToLower();

            int indeks = -1;
            for (int i = 0; i < dermanlar.Count; i++)
            {
                if (dermanlar[i].Ad.ToLower() == ad)
                {
                    indeks = i;
                    break;
                }
            }

            if (indeks == -1)
            {
                Console.WriteLine("Bele derman yoxdur.");
                return;
            }

            Console.Write("Nece eded satilir? (Stok: " + dermanlar[indeks].Say + "): ");
            int miqdar = Convert.ToInt32(Console.ReadLine());

            if (miqdar <= 0)
            {
                Console.WriteLine("Say 0-dan boyuk olmalidir.");
                return;
            }

            if (miqdar > dermanlar[indeks].Say)
            {
                Console.WriteLine("Bu qeder derman yoxdur.");
                return;
            }

            dermanlar[indeks].Say = dermanlar[indeks].Say - miqdar;
            double cem = miqdar * dermanlar[indeks].Qiymet;
            Console.WriteLine("Satildi. Mebleg: " + cem + " AZN");
        }
    }
}