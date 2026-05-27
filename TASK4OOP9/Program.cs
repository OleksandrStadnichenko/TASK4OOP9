using System;
using System.Collections.Generic;

class Task4
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Введіть речення:");
        string sentence = Console.ReadLine();

        string[] words = sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        List<string> oddWords = new List<string>();
        List<string> evenWords = new List<string>();

        for (int i = 0; i < words.Length; i++)
        {
            if ((i + 1) % 2 != 0)
            {
                oddWords.Add(words[i]);
            }
            else
            {
                evenWords.Add(words[i]);
            }
        }

        string oddSentence = string.Join(" ", oddWords);
        string evenSentence = string.Join(" ", evenWords);

        Console.WriteLine($"\nПерше речення (непарні слова): {oddSentence}");
        Console.WriteLine($"Друге речення (парні слова): {evenSentence}");
        Console.ReadKey();
    }
}
