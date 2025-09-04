using ConsoleApp1.Data;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (ItiDbContext context = new ItiDbContext()) ;   
        }

       
    }
}
