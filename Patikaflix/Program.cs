using Patikaflix;
List<Diziler> dizilers = new List<Diziler>();   // dizilers adında boş bir liste oluşturduk.

while (true)
{
    Console.WriteLine("Dizilerin Bilgilerini Giriniz!");  // Kullanıcıdan dizi bilgileri alınması için bir while döngüsü oluşturduk.

    Diziler yenidizi = new Diziler();

    Console.Write("Dizinin Adı: ");
    yenidizi.DiziAdi = Console.ReadLine();

    Console.Write("Dizinin Yapım Yılı: ");
    yenidizi.YapimYili = Convert.ToInt32(Console.ReadLine());

    Console.Write("Dizinin Türü: ");
    yenidizi.Turu = Console.ReadLine();

    Console.Write("Yayınlanmaya Başladığı Yıl: ");
    yenidizi.YayinYili = Convert.ToInt32(Console.ReadLine());

    Console.Write("Dizinin Yönetmeni: ");
    yenidizi.Yonetmen = Console.ReadLine();

    Console.Write("Dizinin Yayınlandığı İlk Platform: ");
    yenidizi.Platform = Console.ReadLine();

    dizilers.Add(yenidizi); // Oluşturulan bilgileri dizilers listesine ekledik 

    Console.Write("Yeni bir dizi eklemek ister misiniz? (E/H): ");
    string cevap = Console.ReadLine().ToUpper();

    if (cevap == "H")  // Eğer kulllanıcı başka bir dizi eklemek istemezse while döngüsünden cıkar.
    {
        break;
    }
}

// Listeyi döngüden sonra yazdırdık
Console.WriteLine("\n-------DİZİ LİSTESİ------");
foreach (var d in dizilers)
{
    Console.WriteLine(d);
}


Console.WriteLine("---------------------------------------------");

List<KomediDiziler> komediDizilers = dizilers  // Yeni bir liste oluşturup eski listeden where komutu ile komedi türündeki dizileri çektik. 
    .Where(x => x.Turu.Equals("Komedi"))  // Equal x.turu değişkeninin değerinin "Komedi" mi diye kontrolünü sağlar.
    .Select(x => new KomediDiziler
    {
        DiziAdi = x.DiziAdi,
        Turu = x.Turu,
        Yonetmen = x.Yonetmen
    })
    .ToList();

Console.WriteLine("-----KOMEDİ DİZİLERİ----");
foreach (var kdizi in komediDizilers)       // Komedi listesindeki dizileri foreach ile alt alta yazdırdık.
{
    Console.WriteLine(kdizi);
}

Console.WriteLine("-------------------------------------------------");



var siraliKomediDizi = komediDizilers.OrderBy(x => x.DiziAdi).ThenBy(x => x.Yonetmen).ToList();

foreach(var sdizi  in siraliKomediDizi)
{
    Console.WriteLine(sdizi);
}