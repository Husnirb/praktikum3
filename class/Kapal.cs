//Kapal.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikumm3.Class
{
    internal class Kapal : Kendaraan
    {
        public int KapasitasPenumpang;
        public Kapal(string Nama, string Merk, int Tahun, int Jumlahpintu, int kapasitas) : base(Nama, Merk, Tahun, Jumlahpintu)
        {
            this.KapasitasPenumpang = kapasitas;
        }
        public void infokapal()
        {
            Console.WriteLine($"Nama kapal: {this.nama}");
            Console.WriteLine($"Merk kapal: {this.merk}");
            Console.WriteLine($"Tahun Pembuatan: {this.tahun_buat}");
            Console.WriteLine($"Kapasitas: {this.KapasitasPenumpang}");
        }
    }
}