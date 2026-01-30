using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadachi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Wywedi broq na chislata - ");
            int n=int.Parse(Console.ReadLine());
            int[] nums = new int[n];
            double sum = 0;
            
            for(int i = 0; i < n; i++)
            {
                Console.Write($"chislo{i+1} = ");
                nums[i] = int.Parse(Console.ReadLine());
                sum += nums[i];
            }
            double avg=sum/n;
            Console.WriteLine($"sumata na chislata e = {sum}, a sredno aretmitichno e {avg:F2}");
        }
    }
}
