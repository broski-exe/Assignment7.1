using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Drawing;
using System.Text;

namespace Assignment7._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //. You are a student who has recently taken an exam with your classmates.
            //However, the professor has not yet provided the students with a sorted list of exam scores.
            //To make things easier, you write a program to sort exam scores in ascending order using the selection sort algorithm.
            //This way, you can obtain the sorted list of scores and see how you performed compared to your classmates.
            //Also, you choose selection sort since that is an easy way of implementation.

            //Solution 1 
            Console.WriteLine("How many scores to sort?");

            int size = int.Parse(Console.ReadLine());
            float[] arr = new float[size];

            Console.WriteLine("Provide scores for each student: ");
            for (int i = 0; arr.Length > i; i++)
            {
                Console.WriteLine($"Student {i + 1}");
                float score = float.Parse(Console.ReadLine());
                arr[i] = score;
            }




            SelectionSort(arr);

            SelectionSort(arr);
            foreach (float i in arr)
            {
                Console.Write(i + " ");
            }


            //Solution 2

            string word1 = "abc";
            string word2 = "pqr";
            Console.WriteLine($"\n" + ReturnMerged(word1, word2));

        }
        static void SelectionSort(float[] arr)
        {
            int minposition;
            float temp = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                minposition = i;// minposition tracks the index of the
                                // smallest element found in the unsorted position of the array
                                // assume the first element of the unsorted positin is the smallest


                for (int j = i + 1; arr.Length > j; j++)
                {
                    if (arr[j] < arr[minposition]) // find the smallest element
                    {
                        minposition = j;// update minposition if a smaller element is found
                    }

                }

                if (minposition != i)//avoid swapping
                {
                    temp = arr[i];
                    arr[i] = arr[minposition];
                    arr[minposition] = temp;
                }


            }
        }

        static string ReturnMerged(string word1, string word2)
        {
            
            var merged = new StringBuilder(word1.Length + word2.Length);

            int leftstring = 0, rightstring = 0;

            while (leftstring < word1.Length || rightstring < word2.Length)
            {
                if (leftstring < word1.Length)
                {
                    merged.Append(word1[leftstring]);
                    leftstring++;
                }
                if (rightstring < word2.Length)
                {
                    merged.Append(word2[rightstring]);
                    rightstring++;
                }
            }

            return merged.ToString();
        }
    }
}






