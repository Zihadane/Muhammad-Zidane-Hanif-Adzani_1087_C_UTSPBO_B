using System;
using System.Collections.Generic;

namespace KuisPBO;

abstract class PesananKopi
{

    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;


    public PesananKopi(string namaPelanggan, string nomorAntrian, string menuKopi)
    {
        this.namaPelanggan = namaPelanggan;
        this.nomorAntrian = nomorAntrian;
        this.menuKopi = menuKopi;
    }

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }

    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }

    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {namaPelanggan} | No: {nomorAntrian} | Menu: {menuKopi}");
    }
    public abstract double HitungTotalBayar();
}

class Program
{
    static void Main(string[] args)
    {

    }
}