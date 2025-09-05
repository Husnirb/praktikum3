//Program.cs

// See https://aka.ms/new-console-template for more information
using praktikumm3.Class;

Kendaraan kendaraan = new Kendaraan("Kendaraan", "Suzuki", 2004, 0);
Kapal kapal = new Kapal("Kapal", "Titanic", 1800, 0, 100);
Mobil mobil = new Mobil("Mobil", "Ferrari", 2004, "P1010A");
Motor motor = new Motor("Motor", "Yamaha", 2020, "Sport");

Console.WriteLine("Info Kendaraan");
kendaraan.info();
Console.WriteLine();
Console.WriteLine("Info Kapal");
kapal.infokapal();
kapal.nyalakan_mesin();
Console.WriteLine();
Console.WriteLine("Info Mobil");
mobil.infomobil();
mobil.nyalakan_mesin();
Console.WriteLine();
Console.WriteLine("Info Motor");
motor.infomotor();
motor.nyalakan_mesin();