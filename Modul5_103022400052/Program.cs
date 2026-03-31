using System;

namespace Jurnal_Modul5_103022400052 {

    public class PemrosesData {

        public T getmaxnilai<T>(T n1,T n2,T n3) {
            
            dynamic nilai1 = (dynamic)n1;
            dynamic nilai2 = (dynamic)n2;
            dynamic nilai3 = (dynamic)n3;
            dynamic largest = (dynamic)n1;
            if (n2 > largest) { 
                largest = n2;
            } if (n3 > largest)
            {
                largest = n3;
            } 
            return largest;
            
        }
    }

    internal class Program {
        static void Main(string[] args) { 
        
            PemrosesData data = new PemrosesData();
            float terbesar = data.getmaxnilai(12, 34, 56);
            Console.WriteLine($"Nilai terbesar: {terbesar}");
        }
    }
}