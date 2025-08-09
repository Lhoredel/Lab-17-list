using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_17_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> sentences = new List<string>();
            List<string> uniqueWords = new List<string>();

            Console.WriteLine("Enter 5 sentences:");
            for (int i = 0; i < 5; i++)
                sentences.Add(Console.ReadLine());

            foreach (string sentence in sentences)
            {
                string[] words = sentence.Split(' ', ',', '.', '?', '!');
                foreach (string word in words)
                {
                    string cleanWord = word.ToLower();
                    if (!string.IsNullOrWhiteSpace(cleanWord) && !uniqueWords.Contains(cleanWord))
                    {
                        uniqueWords.Add(cleanWord);
                    }
                }
            }

            uniqueWords.Sort();
            Console.WriteLine($"\nTotal unique words: {uniqueWords.Count}");
            Console.WriteLine("Words:");
            foreach (var word in uniqueWords) Console.WriteLine(word);
        }
    }
}

