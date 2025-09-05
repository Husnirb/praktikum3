//Kendaraan.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikumm3.Class
{
    internal class Kendaraan
    {
        public string nama;
        public string merk;
        public int tahun_buat;
        public int jumlah_pintu;

        public Kendaraan(string nama, string merk, int tahun_buat, int jumlah_pintu)
        {
            this.nama = nama;
            this.merk = merk;
            this.tahun_buat = tahun_buat;
            this.jumlah_pintu = jumlah_pintu;
        }

        public void info()
        {
            Console.WriteLine($"Nama kendaraan: {this.nama}");
            Console.WriteLine($"Merk kendaraan: {this.nama}");
            Console.WriteLine($"Tahun Pembuatan: {this.tahun_buat}");
            Console.WriteLine($"Jumlah pintu: {jumlah_pintu}");
        }
        public void nyalakan_mesin()
        {
            Console.WriteLine($"{this.nama} sedang menyalakan mesin");
        }
    }
}