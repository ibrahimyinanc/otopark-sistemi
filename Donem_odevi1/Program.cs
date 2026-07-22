public interface IFiyatHesablama
{
    decimal Hesapla(decimal bazfiyat, double saat);
}

public class StandartTarife : IFiyatHesablama
{
    public decimal Hesapla(decimal bazfiyat, double saat)
    {
        return bazfiyat * (decimal)saat;
    }
}
public class HaftaSonuTarife : IFiyatHesablama
{
    public decimal Hesapla(decimal bazfiyat, double saat)
    {
        return (bazfiyat * (decimal)saat) * 1.20m;
    }
}

public interface IOtoparkGorevlisi
{
    void Guncelle(string mesaj);
}
public class Kayıt : IOtoparkGorevlisi
{
    public void Guncelle(string mesaj)
    {
        Console.WriteLine($"PANEL MESAJI : {mesaj}");
    }
}



public abstract class Arac
{
    private string _plaka;
    public string Plaka
    {
        get => _plaka;
        set => _plaka = value.Replace(" ", "").ToUpper();
    }
    public string Tur { get; set; }
    public DateTime GirişSaati { get; set; }
    protected decimal BazFiyat { get; set; }
    public decimal GetBazFiyat() => BazFiyat;
    public Arac(string plaka)
    {
        Plaka = plaka;
        GirişSaati = DateTime.Now;
    }
    public virtual decimal FiyatHesabı(IFiyatHesablama hesaplama)
    {
        double saat = (DateTime.Now - GirişSaati).TotalHours;
        if (saat < 1) saat = 1;// saati bir arttir
        return hesaplama.Hesapla(BazFiyat, saat);
    }
    public abstract int ParkYeriIhtiyacı();
    public string ToSaveString() => $"{Tur}|{Plaka}|{GirişSaati:O}";
}

public class Otomobil : Arac
{
    public Otomobil(string plaka) : base(plaka)
    {
        Tur = "otomobil";
        BazFiyat = 25.0m;
    }
    public override int ParkYeriIhtiyacı() => 2;
}
public class Minibus : Arac
{
    public Minibus(string plaka) : base(plaka)
    {
        Tur = "minibus";
        BazFiyat = 35.0m;
    }
    public override int ParkYeriIhtiyacı() => 3;
}
public class Motor : Arac
{
    public Motor(string plaka) : base(plaka)
    {
        Tur = "motor";
        BazFiyat = 20.0m;
    }
    public override int ParkYeriIhtiyacı() => 1;
}
public class Tır : Arac
{
    public Tır(string plaka) : base(plaka)
    {
        Tur = "tır";
        BazFiyat = 50.0m;
    }
    public override int ParkYeriIhtiyacı() => 4;
}





public class Otopark
{
    private Arac[] _parkyerleri;
    private List<IOtoparkGorevlisi> _gorevliler = new List<IOtoparkGorevlisi>();
    private Dictionary<int, string> _rezervasyonlar;
    private int _kapasite;
    private decimal _toplamgelir = 0;

    private const string RezervasyonDosyaYolu = "Rezervasyonlar.txt";
    private const string AracDosyaYolu = "MevcutAraclar.txt";

    public Otopark(int kapasite)
    {
        _kapasite = kapasite;
        _parkyerleri = new Arac[kapasite];
        _gorevliler = new List<IOtoparkGorevlisi>();
        _rezervasyonlar = new Dictionary<int, string>();

        RezervasyonlarıYukle();
        AraclarıYukle();
    }
    public Arac this[int index]
    {
        get { return _parkyerleri[index]; }
        set { _parkyerleri[index] = value; }
    }

    public void GorevliEkle(IOtoparkGorevlisi gorevli) => _gorevliler.Add(gorevli);
    private void HaberVer(string mesaj)
    {
        foreach (var gorevli in _gorevliler)
            gorevli.Guncelle(mesaj);
    }
    public void RezervasyonlarıGoster()
    {
        Console.WriteLine("Mevcut rezervasyonlar");
        if (_rezervasyonlar.Count == 0)
        {
            Console.WriteLine("Suanda aktıf bir rezervasyon yok.");
            return;
        }
        foreach (var rez in _rezervasyonlar)
        {
            Console.WriteLine($"Park yeri: {rez.Key}  |  araç plakası: {rez.Value}");
        }
    }
    private void RezervasyonlarıKaydet()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(RezervasyonDosyaYolu))
            {
                foreach (var item in _rezervasyonlar)
                {
                    writer.WriteLine($"{item.Key} | {item.Value}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Dosya kaysetme hatası : " + ex.Message);
        }
    }
    private void RezervasyonlarıYukle()
    {
        if (!File.Exists(RezervasyonDosyaYolu)) return;
        try
        {
            string[] satırlar = File.ReadAllLines(RezervasyonDosyaYolu);
            foreach (string satır in satırlar)
            {
                string[] parcalar = satır.Split("|");
                if (parcalar.Length == 2)
                {
                    int index = int.Parse(parcalar[0]);
                    string plaka = parcalar[1];

                    if (!_rezervasyonlar.ContainsKey(index))
                    {
                        _rezervasyonlar.Add(index, plaka);
                    }
                }
            }
            Console.WriteLine($"[SİSTEM]: {satırlar.Length}  adet rezervasyon dosyadan yüklendi.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Dosya okuma hatası: " + ex.Message);
        }
    }
    public void RezervasyonYap(int ParkYeriIndex, string plaka)
    {
        string temizPlaka = plaka.Replace(" ", "").ToUpper();
        foreach (var yer in _parkyerleri)
        {
            if (yer != null && yer.Plaka == temizPlaka)
            {
                Console.WriteLine("Hata: Bu araç zaten içeride, rezervasyon yapılamaz.");
                return;
            }
        }
        if (_rezervasyonlar.ContainsValue(temizPlaka))
        {
            Console.WriteLine("Hata: Bu plaka için zaten aktif bir rezervasyon bulunuyor.");
            return;
        }
        if (ParkYeriIndex < 0 || ParkYeriIndex >= _kapasite)
        {
            Console.WriteLine("Hata: Gecersiz park yeri.");
            return;
        }
        if (_parkyerleri[ParkYeriIndex] != null)
        {
            Console.WriteLine($"Hata:{ParkYeriIndex} numaralı yer dolu , rezervasyon yapılamaz.");
            return;
        }
        if (_rezervasyonlar.ContainsKey(ParkYeriIndex))
        {
            Console.WriteLine($"Hata: {ParkYeriIndex} numaralı yer zaten rezerve edilmis. ");
            return;
        }
        _rezervasyonlar.Add(ParkYeriIndex, plaka);

        RezervasyonlarıKaydet();

        Console.WriteLine($"Başarılı:{ParkYeriIndex} numaralı yer {plaka} plakalı araca rezerve edilmiştir. ");
    }
    public void Rezervasyonİptali(int ParkYeriIndex)
    {
        if (_rezervasyonlar.ContainsKey(ParkYeriIndex))
        {
            string plaka = _rezervasyonlar[ParkYeriIndex];
            _rezervasyonlar.Remove(ParkYeriIndex);
            RezervasyonlarıKaydet();
            Console.WriteLine($"{ParkYeriIndex} numaralı yerdeki {plaka} plakalı aracın rezervasyonu silinmiştir. ");
        }
        else
        {
            Console.WriteLine("Hata: bu park yerinde rezervasyon bulunmamaktadır.");
        }
    }
    public void AracGirisi(Arac arac)
    {

        foreach (var yer in _parkyerleri)
        {
            if (yer != null && yer.Plaka == arac.Plaka)
            {
                Console.WriteLine($"Hata: {arac.Plaka} plakalı araç zaten otoparkta mevcut!");
                return;
            }
        }

        int rezerveIndex = -1;
        foreach (var rezerve in _rezervasyonlar)
        {
            if (rezerve.Value == arac.Plaka)
            {
                rezerveIndex = rezerve.Key;
                break;
            }
        }

        if (rezerveIndex != -1)
        {
            int ihtiyac = arac.ParkYeriIhtiyacı();
            for (int j = rezerveIndex; j < rezerveIndex + ihtiyac && j < _kapasite; j++)
            {
                _parkyerleri[j] = arac;
            }

            _rezervasyonlar.Remove(rezerveIndex);
            TamamlaGiris(arac, rezerveIndex, true);
            return;
        }

        int ihtiyacBoyut = arac.ParkYeriIhtiyacı();
        int bulunanArdısıkYer = 0;
        int baslangıcIndis = -1;

        for (int i = 0; i < _kapasite; i++)
        {
            if (_parkyerleri[i] == null && !_rezervasyonlar.ContainsKey(i))
            {
                if (bulunanArdısıkYer == 0) baslangıcIndis = i;
                bulunanArdısıkYer++;

                if (bulunanArdısıkYer == ihtiyacBoyut)
                {
                    for (int j = baslangıcIndis; j < baslangıcIndis + ihtiyacBoyut; j++)
                    {
                        _parkyerleri[j] = arac;
                    }
                    TamamlaGiris(arac, baslangıcIndis, false);
                    return;
                }
            }
            else
            {
                bulunanArdısıkYer = 0;
            }
        }
        Console.WriteLine("Hata: Uygun boyutta ardışık boş yer bulunamadı veya yerler rezerve edilmiş.");
    }
    private void TamamlaGiris(Arac arac, int indis, bool rezerveMi)
    {
        RezervasyonlarıKaydet();
        AraclarıKaydet();

        string tur = rezerveMi ? "REZERVE" : "NORMAL";
        string mesaj = $"{arac.Plaka} ({arac.Tur}) {tur} olarak {indis} nolu alana giriş yaptı.";

        LogYaz(mesaj);
        HaberVer(mesaj);
    }
    public void AracCıkısı(string plaka, IFiyatHesablama hesablama,double saatisar=0)
    {
        string Temizplaka = plaka.Replace(" ", "").ToUpper();
        for (int i = 0; i < _kapasite; i++)
        {
            if (_parkyerleri[i] != null && _parkyerleri[i].Plaka == Temizplaka)
            {
                Arac cıkacakarac = _parkyerleri[i];
                double hesaplanacaksaat = saatisar;

                if (hesaplanacaksaat <= 0)
                {
                    hesaplanacaksaat = (DateTime.Now - cıkacakarac.GirişSaati).TotalHours;
                    if (hesaplanacaksaat > 1) hesaplanacaksaat = 1;
                }
                decimal fiyat = hesablama.Hesapla(cıkacakarac.GetBazFiyat(), hesaplanacaksaat);
                _toplamgelir += fiyat;
                for (int j = 0; j < _kapasite; j++)
                {
                    if (_parkyerleri[j] != null && _parkyerleri[j].Plaka == Temizplaka)
                        _parkyerleri[j] = null;
                }
                AraclarıKaydet();

                LogYaz($"Çıkıs: {cıkacakarac.Plaka} - Süre: {saatisar} saat - Tutar: {fiyat} TL");
                Console.WriteLine($"{plaka} ({saatisar} saat uzerinden )çıkış yaptı. Ödenecek Tutar: {fiyat} TL");
                return;
            }
        }
        Console.WriteLine("Arac bulunamadı");
    }
    private void AraclarıKaydet()
    {
        using (StreamWriter writer = new StreamWriter(AracDosyaYolu))
        {
            for (int i = 0; i < _parkyerleri.Length; i++)
            {
                if (_parkyerleri[i] != null)
                {
                    writer.WriteLine($"{i}*{_parkyerleri[i].ToSaveString()}");
                }
            }
        }
    }
    private void AraclarıYukle()
    {
        if (!File.Exists(AracDosyaYolu)) return;

        string[] satırlar = File.ReadAllLines(AracDosyaYolu);
        foreach (string satır in satırlar)
        {
            string[] bolumler = satır.Split('*');
            int index = int.Parse(bolumler[0]);
            string[] veri = bolumler[1].Split("|");

            Arac arac = AracFabrikası.AracUret(veri[0], veri[1]);
            arac.GirişSaati = DateTime.Parse(veri[2]);
            _parkyerleri[index] = arac;
        }
        Console.WriteLine($"Sistem: {satırlar.Length} adet park halındeki arac yuklenmiştir.");
    }
    private void LogYaz(string işlem)
    {
        string dosyayolu = "otopark_log.txt";
        string logsatırı = $"{DateTime.Now}: {işlem}";
        File.AppendAllText(dosyayolu, logsatırı + Environment.NewLine);
    }
    public void DolulukRaporu()
    {
        int dolu = 0;
        foreach (var yer in _parkyerleri)
        {
            if (yer != null) { dolu++; }
        }
        double dolulukornanı = (double)dolu / _kapasite * 100;
        Console.WriteLine($"\n RAPOR  \n Doluluk oranı: %{dolulukornanı}");
        Console.WriteLine($"Toplam elde edilen gunluk gelir: {_toplamgelir} TL");
    }
}
public static class AracFabrikası
{
    public static Arac AracUret(string Tur, string Plaka)
    {
        switch (Tur.ToLower())
        {
            case "oto": return new Otomobil(Plaka);
            case "mini": return new Minibus(Plaka);
            case "moto": return new Motor(Plaka);
            case "tır": return new Tır(Plaka);
            default: throw new ArgumentException("gecersiz arac turu");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Otopark sistemi");

        Otopark otopark = new Otopark(15);

        otopark.GorevliEkle(new Kayıt());

        IFiyatHesablama tarife = new StandartTarife();

        bool devam = true;
        while (devam)
        {
            Console.WriteLine("MENU");
            Console.WriteLine("1. Araç Girişi ");
            Console.WriteLine("2. Araç Çıkışı");
            Console.WriteLine("3. Rezervasyon Yap");
            Console.WriteLine("4. Rezervasyonları Goster");
            Console.WriteLine("5. Rezervasyon İptal");
            Console.WriteLine("6. Doluluk Raporu ve Gunluk Kar");
            Console.WriteLine("7. Tarife Değiştir (Şu an: " + (tarife is StandartTarife ? "Standart" : "Haftasonu") + ")");
            Console.WriteLine("8. Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();
            switch (secim)
            {
                case "1":
                    Console.WriteLine("arac  turu(oto/mini/moto/tır)ve(plaka):");
                    string tur = Console.ReadLine();
                    string plaka = Console.ReadLine();
                    try
                    {
                        Arac yeniarac = AracFabrikası.AracUret(tur, plaka);
                        otopark.AracGirisi(yeniarac);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Hata: " + ex.Message);
                    }
                    break;

                case "2":
                    Console.WriteLine("Cıkıs yapacak plaka:");
                    string cıkısplaka = Console.ReadLine();
                    Console.WriteLine("1. Gerçek zamanlı Hesapla");
                    Console.WriteLine("2. Manuel Olarak Gir");
                    string cıkısturu= Console.ReadLine();

                    if(cıkısturu == "2")
                    {
                        Console.WriteLine("Kaç saat kalmış gibi hesaplasın:");
                        if (double.TryParse(Console.ReadLine(), out double msaat))
                            otopark.AracCıkısı(cıkısplaka, tarife, msaat);
                    }
                    else
                    {
                        otopark.AracCıkısı(cıkısplaka, tarife);
                    }
                        break;

                case "3":
                    Console.WriteLine("Rezerve edilecek park yeri(0-14)");
                    if (int.TryParse(Console.ReadLine(), out int yeri))
                    {
                        Console.WriteLine("Hangi plaka için:");
                        string rezplaka = Console.ReadLine();
                        otopark.RezervasyonYap(yeri, rezplaka);
                    }
                    else
                    {
                        Console.WriteLine("Gecersiz numara ");
                    }
                    break;

                case "4":
                    otopark.RezervasyonlarıGoster();
                    break;
                case "5":
                    Console.WriteLine("İptal edilecek park yeri no: ");
                    if (int.TryParse(Console.ReadLine(), out int iptalyeri))
                    {
                        otopark.Rezervasyonİptali(iptalyeri);
                    }
                    break;

                case "6":
                    otopark.DolulukRaporu();
                    break;

                case "7":
                    if (tarife is StandartTarife)
                    {
                        tarife = new HaftaSonuTarife();
                        Console.WriteLine("Tarife 'Haftasonu' (%20 Zamlı) olarak güncellendi");
                    }
                    else
                    {
                        tarife = new StandartTarife();
                        Console.WriteLine("Tarife 'Standart' olarak güncellendi.");
                    }
                    break;

                case "8":
                    devam = false;
                    Console.WriteLine("Sistem kapanıyor. tum işlemler kaydediliyor");
                    break;

                default:
                    Console.WriteLine("Gecersiz işlem tekrar deneyin.");
                    break;
            }
        }
    }
}