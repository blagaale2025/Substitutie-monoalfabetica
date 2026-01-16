using System;

namespace Substitutie_Monoalfabetica
{
    internal class Program
    {
        class SubstitutieMono
        {
            static Random rnd = new Random();
            static string Alfabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            public static string GenereazaCheie()
            {
                char[] litere = Alfabet.ToCharArray();

                for (int i = litere.Length - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);

                    char aux = litere[i];
                    litere[i] = litere[j];
                    litere[j] = aux;
                }

                return new string(litere);
            }

            // Criptare monoalfabetica
            public static string Criptare(string text, string cheie)
            {
                string rezultat = "";

                foreach (char c in text)
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        int poz = c - 'A';
                        rezultat += cheie[poz];
                    }
                    else if (c >= 'a' && c <= 'z')
                    {
                        int poz = c - 'a';
                        char litera = cheie[poz];
                        rezultat += Char.ToLower(litera);
                    }
                    else
                    {
                        rezultat += c;  
                    }
                }

                return rezultat;
            }


            public static string Decriptare(string textCifrat, string cheie)
            {
                string rezultat = "";

                foreach (char c in textCifrat)
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        int poz = cheie.IndexOf(c);
                        if (poz >= 0)
                        {
                            char litera = (char)('A' + poz);
                            rezultat += litera;
                        }
                        else
                        {
                            rezultat += c;
                        }
                    }
                    else if (c >= 'a' && c <= 'z')
                    {
                        char upper = Char.ToUpper(c);
                        int poz = cheie.IndexOf(upper);
                        if (poz >= 0)
                        {
                            char litera = (char)('a' + poz);
                            rezultat += litera;
                        }
                        else
                        {
                            rezultat += c;
                        }
                    }
                    else
                    {
                        rezultat += c;
                    }
                }

                return rezultat;
            }

            public static void Criptanaliza(string textCifrat)
            {

                string frecventa = "ETAOINSHRDLUCMFYWGPBVKXQJZ";

                int[] aparitii = new int[26];
                char[] litere = new char[26];


                for (int i = 0; i < 26; i++)
                    litere[i] = (char)('A' + i);


                foreach (char c in textCifrat.ToUpper())
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        aparitii[c - 'A']++;
                    }
                }

 
                for (int i = 0; i < 26; i++)
                {
                    for (int j = i + 1; j < 26; j++)
                    {
                        if (aparitii[j] > aparitii[i])
                        {
                            int aux = aparitii[i];
                            aparitii[i] = aparitii[j];
                            aparitii[j] = aux;

                            char auxc = litere[i];
                            litere[i] = litere[j];
                            litere[j] = auxc;
                        }
                    }
                }

                char[] mapare = new char[26];

                for (int i = 0; i < 26; i++)
                {
                    char litCif = litere[i];        
                    char litClar = frecventa[i];    
                    mapare[litCif - 'A'] = litClar;
                }

             
                string aproximare = "";

                foreach (char c in textCifrat)
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        aproximare += mapare[c - 'A'];
                    }
                    else if (c >= 'a' && c <= 'z')
                    {
                        char upper = Char.ToUpper(c);
                        char lit = mapare[upper - 'A'];
                        aproximare += Char.ToLower(lit);
                    }
                    else
                    {
                        aproximare += c;
                    }
                }

                Console.WriteLine("Rezultat criptanaliza (aproximativ):");
                Console.WriteLine(aproximare);
            }
        }

        static void Main()
        {
            Console.Write("Text clar: ");
            string text = Console.ReadLine();

            Console.WriteLine();


            string cheie = SubstitutieMono.GenereazaCheie();
            Console.WriteLine("Alfabet : ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            Console.WriteLine("Cheie   : " + cheie);

            Console.WriteLine();


            string textCifrat = SubstitutieMono.Criptare(text, cheie);
            Console.WriteLine("Text criptat:");
            Console.WriteLine(textCifrat);

            Console.WriteLine();


            string textDecriptat = SubstitutieMono.Decriptare(textCifrat, cheie);
            Console.WriteLine("Text decriptat (cu cheia reala):");
            Console.WriteLine(textDecriptat);

            Console.WriteLine();


            Console.WriteLine("Criptanaliza pe baza frecventei literelor:");
            SubstitutieMono.Criptanaliza(textCifrat);
        }
    }
}
