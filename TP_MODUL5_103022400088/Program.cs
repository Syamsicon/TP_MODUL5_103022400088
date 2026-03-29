// See https://aka.ms/new-console-template for more information
using TP_MODUL5_103022400088;

class main 
{
    public static void Main(string[] args) 
    {
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser("Syamsi Ali M.");

        DataGeneric<string> t = new DataGeneric<string>("103022400088");
        t.printData();
    }
}
