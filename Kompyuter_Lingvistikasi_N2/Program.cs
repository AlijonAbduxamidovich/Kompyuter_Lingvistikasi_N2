using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
namespace Kompyuter_Lingvistikasi_N2
{

    public struct Touple
    {
        public string word1 { get; set; }
        public string word2;
     

        public Touple(string word1, string word2)
        {
            this.word1 = word1;
            this.word2 = word2;
        }
    }

    public class Matrix
    {
        public static List<List<string>> T1 = new List<List<string>>();
        public static List<List<string>> T2 = new List<List<string>>();
        public static List<string> wordList = new List<string>();
        public static List<double> R1 = new List<double>();
        public static List<double> R2 = new List<double>();


        public static int count(Touple touple,List<List<string>> T)
        {
            int Result = 0;
            foreach (var sentance in T)
            {
                for (var i = 0; i < sentance.Count - 1; i++)
                {
                    if (sentance[i] == touple.word1 && sentance[i+1]==touple.word2)
                    {
                        Result += 1;
                        break;
                    }  
                }
            }
            return Result;
        }
        
       
    }
    internal class Program:Matrix
    {
        static void Main(string[] args)
        {
            List<Touple> D = new List<Touple>();
            D.Add(new Touple("kechqurun", "ijtimoiy"));
            D.Add(new Touple("ham", "ko‘rib"));
            D.Add(new Touple("haam", "ko‘riab"));
            
            string text1 = File.ReadAllText("C:\\Users\\user\\Desktop\\test_data.txt");
            string text2 = File.ReadAllText("C:\\Users\\user\\Desktop\\test_data2.txt");

            foreach (var sentence in text1.Trim().Split('.', '!', '?').Where(x => x != ""))
            {
                T1.Add(sentence.Trim().Split(',', ':', ';', '-', '(', ')', ' ').Where(x => x != "").ToList());
            }

            foreach (var sentence in text2.Trim().Split('.', '!', '?').Where(x => x != ""))
            {
                T2.Add(sentence.Trim().Split(',', ':', ';', '-', '(', ')', ' ').Where(x => x != "").ToList());
            }

            for (int i = 0; i < D.Count; i++)
            {
                R1.Add(count(D[i],T1));
                R2.Add(count(D[i],T2));
            }

            for(int i =0;i< R1.Count; i++)
            {
                Console.WriteLine("R1 = " + R1[i]);
                Console.WriteLine("R2 = " + R2[i]);
            }

            int m1 = T1.Count();
            int m2 = T2.Count();
            Console.WriteLine(m1+"  _____  "+m2);
            double ZET = 0;
            int CountZ = 0;
            for (int i = 0; i < R1.Count; i++) 
            { 
                if (R1[i] + R2[i] > 0) 
                { 
                    ZET +=1 - Math.Abs(R1[i] / m1 - R2[i] / m2) / Math.Abs(R1[i] / m1 + R2[i] / m2);
                    CountZ++;
                } 
            }
            ZET = ZET / CountZ;

            Console.WriteLine(ZET);

        }
    }
}
