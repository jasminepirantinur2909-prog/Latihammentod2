
int jumlahitem;

decimal hargaitem, diskon, totalBayar;

static decimal hitungdiskon(int jml_item)
{
    if (jml_item == 5) return 5000m;
    else if (jml_item == 10) return 75000m;
    else return 0;
}

static decimal hitungtotal(int jml_item, decimal hrg_item, decimal diskon_item)
{
    return jml_item * hrg_item - diskon_item;
}

Console.WriteLine("Masukan Jumlah Item: ");
jumlahitem = int.Parse(Console.ReadLine());

Console.Write("masukan harga bayar per item: Rp ");
hargaitem = decimal.Parse(Console.ReadLine());

diskon = hitungdiskon(jumlahitem);

totalBayar = hitungtotal(jumlahitem, hargaitem, diskon);

Console.WriteLine($"total yang harus dibayar adalah Rp {totalBayar}");

