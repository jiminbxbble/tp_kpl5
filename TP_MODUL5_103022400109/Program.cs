using System;

namespace TP_MODUL5_103022400109
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T X)
        {
            Console.WriteLine($"Halo user {X}");
        }
    }
    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser<string>("Fiqah");

            DataGeneric<string> dataNIM = new DataGeneric<string>("103022400109");
            dataNIM.PrintData();
        }
    }
}