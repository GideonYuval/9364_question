using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9364_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- Test Data Setup ---
            Queue<int> q1 = Arr2Q(new int[] { 6, 2, 8, 9 });
            Queue<int> q2 = Arr2Q(new int[] { 6, 2, 8, 9 }); // Identical to q1
            Queue<int> q3 = Arr2Q(new int[] { 6, 2, 7, 9 }); // Different value
            Queue<int> q4 = Arr2Q(new int[] { 6, 2, 8, 9, 1 }); // Different length

            Queue<int> q1Rotated = Arr2Q(new int[] { 8, 9, 6, 2 }); // Similar (Shifted)
            Queue<int> q1NotSimilar = Arr2Q(new int[] { 8, 9, 2, 6 }); // Different order

            // --- Testing Section A: IsIdentical ---
            Console.WriteLine("--- Section A: Testing IsIdentical ---");

            RunTest("q1 vs q2 (Same)", IsIdentical(q1, q2), true);
            RunTest("q1 vs q3 (Different value)", IsIdentical(q1, q3), false);
            RunTest("q1 vs q4 (Different length)", IsIdentical(q1, q4), false);

            // Verify q1 wasn't destroyed
            Console.WriteLine($"Integrity Check - q1 after tests: {QueueToString(q1)}");
            Console.WriteLine();

            // --- Testing Section B: IsSimilar ---
            Console.WriteLine("--- Section B: Testing IsSimilar ---");

            RunTest("q1 vs q1Rotated (Shifted)", IsSimilar(q1, q1Rotated), true);
            RunTest("q1 vs q1NotSimilar (Mixed order)", IsSimilar(q1, q1NotSimilar), false);

            Console.WriteLine("--- End of Tests ---");
            Console.ReadLine();
        }

        // Helper function to make test output readable
        static void RunTest(string testName, bool actual, bool expected)
        {
            string status = (actual == expected) ? "✅ PASS" : "❌ FAIL";
            Console.WriteLine($"{status} | {testName}");
            Console.WriteLine($"   Expected: {expected}, Actual: {actual}");
        }

        // Helper to visualize the queue in the console
        static string QueueToString(Queue<int> q)
        {
            if (q.IsEmpty()) return "[]";

            string str = "[";
            Queue<int> tmp = new Queue<int>();
            while (!q.IsEmpty())
            {
                int val = q.Remove();
                str += val + (q.IsEmpty() ? "" : ", ");
                tmp.Insert(val);
            }
            while (!tmp.IsEmpty()) q.Insert(tmp.Remove());
            return str + "]";
        }


        static bool IsIdentical(Queue<int> q1, Queue<int> q2) //סעיף א
        {
            return false;
        }


        static bool IsSimilar(Queue<int> q1, Queue<int> q2) //סעיף ב
        {
            return false;
        }


        static Queue<int> Arr2Q(int[] arr)
        {
            Queue<int> q = new Queue<int>();
            for (int i = 0; i < arr.Length; i++)
                q.Insert(arr[i]);
            return q;
        }

        static int Size(Queue<int> q)
        {
            Queue<int> tmp = new Queue<int>();
            int count = 0;

            while (!q.IsEmpty())
            {
                tmp.Insert(q.Remove());
                count++;
            }

            while (!tmp.IsEmpty())
                q.Insert(tmp.Remove());

            return count;
        }

    }
}
