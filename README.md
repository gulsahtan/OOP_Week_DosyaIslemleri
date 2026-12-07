# 📂 OOP_week_DosyaIslemleri – C# Dosya ve Klasör İşlemleri

Bu proje, **Nesne Tabanlı Programlama (Object-Oriented Programming – OOP)** dersi kapsamında C# programlama dili kullanılarak hazırlanmıştır.

Bu haftada C# programlama dilinde dosya ve klasör oluşturma, dosyaya veri yazma, dosyadan veri okuma, dosya ve klasör bilgilerine erişme, kopyalama, taşıma, yeniden adlandırma ve silme işlemleri ele alınmıştır.

Dosya işlemlerini gerçekleştirmek için `System.IO` kütüphanesinde bulunan sınıflar kullanılmıştır.

Bütün uygulamalar `Program.cs` dosyası içerisinde ayrı ayrı metotlar halinde hazırlanmış ve konsol menüsü üzerinden çalıştırılabilir hale getirilmiştir.

---

## 🎯 Bu Haftanın Konuları

- Dosya ve klasör işlemleri
- `System.IO` kütüphanesi
- Dosya yollarının tanımlanması
- Normal string ve verbatim string kullanımı
- `Path` sınıfı
- `Environment` sınıfı
- `File` sınıfı
- `Directory` sınıfı
- `FileInfo` sınıfı
- `DirectoryInfo` sınıfı
- `FileStream` sınıfı
- `StreamWriter` sınıfı
- `StreamReader` sınıfı
- Dosya oluşturma
- Dosyaya veri yazma ve veri ekleme
- Dosyadan veri okuma
- Dosya içerisinde arama yapma
- Dosya ve klasör kopyalama, taşıma ve silme
- Dosya ve klasörleri listeleme
- `using` bloğu ile kaynak yönetimi
- `try-catch` ile hata yönetimi

---

## 🧠 Projenin Amacı

Bu proje ile öğrencilerin:

- Dosya ve klasör yollarını doğru şekilde tanımlayabilmesi,
- Dosya sistemi üzerinde işlem gerçekleştirebilmesi,
- Program içerisinde oluşturulan verileri kalıcı olarak saklayabilmesi,
- Metin dosyalarına veri yazabilmesi ve okuyabilmesi,
- Dosya içerisindeki belirli verilere ulaşabilmesi,
- Dosya ve klasör özelliklerini inceleyebilmesi,
- Dosya ve klasörleri taşıyabilmesi, yeniden adlandırabilmesi ve silebilmesi,
- Dosya işlemlerinde oluşabilecek hataları yönetebilmesi,
- Nesne tabanlı programlamada kullanılan hazır sınıfları ve metotları kullanabilmesi

hedeflenmiştir.

---

# 📂 1. Proje Yapısı

```text
OOP_week_DosyaIslemleri/
│
├── Program.cs
├── OOP_week_DosyaIslemleri.csproj
└── README.md
```

| Dosya | Açıklama |
|---|---|
| `Program.cs` | Bütün dosya ve klasör işlemlerinin gerçekleştirildiği dosya |
| `OOP_week_DosyaIslemleri.csproj` | Proje yapılandırma dosyası |
| `README.md` | Ders içeriği ve uygulama açıklamaları |

**Kullanılan teknoloji:** C# Console Application

---

# 📘 2. System.IO Kütüphanesi

C# dilinde dosya ve klasör işlemlerini gerçekleştirmek için `System.IO` isim alanı kullanılır.

IO, Input/Output (Giriş/Çıkış) anlamına gelmektedir.

Program.cs dosyasının başlangıcında aşağıdaki kütüphaneler tanımlanır:

```csharp
using System;
using System.IO;
using System.Text;
```

| Kütüphane | Kullanım Amacı |
|---|---|
| `System` | Temel C# işlemleri ve konsol işlemleri |
| `System.IO` | Dosya ve klasör işlemleri |
| `System.Text` | Metin kodlama işlemleri |

## System.IO İçerisinde Kullanılan Sınıflar

| Sınıf | Açıklama |
|---|---|
| `Path` | Dosya ve klasör yollarını düzenler |
| `File` | Dosyalar üzerinde doğrudan işlem gerçekleştirir |
| `Directory` | Klasörler üzerinde doğrudan işlem gerçekleştirir |
| `FileInfo` | Dosya bilgilerine ve dosya işlemlerine nesne üzerinden erişir |
| `DirectoryInfo` | Klasör bilgilerine ve klasör işlemlerine nesne üzerinden erişir |
| `FileStream` | Dosya üzerinde bayt tabanlı akış işlemleri gerçekleştirir |
| `StreamWriter` | Dosyaya metin yazmak için kullanılır |
| `StreamReader` | Dosyadan metin okumak için kullanılır |

---

# 📍 3. Dosya Yollarının Tanımlanması

Dosya işlemleri gerçekleştirilmeden önce işlem yapılacak dosyanın veya klasörün konumu belirlenmelidir.

C# dilinde dosya yolları farklı şekillerde tanımlanabilir.

## 3.1. Normal String Kullanımı

```csharp
string dosyaYolu = "C:\\KlasorAdim\\dosyam.txt";
```

C# dilinde ters eğik çizgi (`\`) özel karakterlerin tanımlanmasında kullanılır.

Bu nedenle normal string içerisinde bir ters eğik çizgi yazmak için iki adet ters eğik çizgi kullanılmalıdır.

## 3.2. Verbatim String Kullanımı (@)

```csharp
string dosyaYolu = @"C:\KlasorAdim\dosyam.txt";
```

String ifadesinin başına `@` işareti eklenerek ters eğik çizgilerin doğrudan kullanılması sağlanabilir.

Bu yapıya **Verbatim String Literal** adı verilir.

### Karşılaştırma

```csharp
string dosyaYolu1 = "C:\\KlasorAdim\\dosyam.txt";

string dosyaYolu2 = @"C:\KlasorAdim\dosyam.txt";

Console.WriteLine(dosyaYolu1);
Console.WriteLine(dosyaYolu2);
```

Her iki kullanım da aynı çıktıyı üretir.

```text
C:\KlasorAdim\dosyam.txt
C:\KlasorAdim\dosyam.txt
```

---

# 🛣️ 4. Path Sınıfı

`Path` sınıfı, dosya ve klasör yolları üzerinde işlem gerçekleştirmek için kullanılır.

`Path` sınıfı statik bir sınıftır. Bu nedenle nesne oluşturmadan metotlarına erişilebilir.

## 4.1. Path.Combine()

Birden fazla dosya veya klasör yolu parçasını birleştirmek için kullanılır.

```csharp
string klasorYolu = @"C:\NesneTabanliProgramlama";

string dosyaAdi = "Notlar.txt";

string tamDosyaYolu = Path.Combine(
    klasorYolu,
    dosyaAdi
);

Console.WriteLine(tamDosyaYolu);
```

Çıktı:

```text
C:\NesneTabanliProgramlama\Notlar.txt
```

`Path.Combine()` kullanılarak klasör ve dosya yollarının arasındaki ayırıcı karakterler uygun şekilde düzenlenebilir.

## 4.2. Path.GetFileName()

Dosya yolundan dosyanın adını ve uzantısını almak için kullanılır.

```csharp
Console.WriteLine(
    Path.GetFileName(tamDosyaYolu)
);
```

Çıktı:

```text
Notlar.txt
```

## 4.3. Path.GetExtension()

Dosyanın uzantısını almak için kullanılır.

```csharp
Console.WriteLine(
    Path.GetExtension(tamDosyaYolu)
);
```

Çıktı:

```text
.txt
```

## 4.4. Path.GetFileNameWithoutExtension()

Dosya adını uzantısı olmadan almak için kullanılır.

```csharp
Console.WriteLine(
    Path.GetFileNameWithoutExtension(tamDosyaYolu)
);
```

Çıktı:

```text
Notlar
```

## 4.5. Path.GetDirectoryName()

Dosyanın bulunduğu klasör yolunu almak için kullanılır.

```csharp
Console.WriteLine(
    Path.GetDirectoryName(tamDosyaYolu)
);
```

Çıktı:

```text
C:\NesneTabanliProgramlama
```

## Path Metotlarının Özeti

| Metot | Açıklama |
|---|---|
| `Path.Combine()` | Yol parçalarını birleştirir |
| `Path.GetFileName()` | Dosya adını uzantısıyla birlikte döndürür |
| `Path.GetExtension()` | Dosyanın uzantısını döndürür |
| `Path.GetFileNameWithoutExtension()` | Uzantısız dosya adını döndürür |
| `Path.GetDirectoryName()` | Dosyanın bulunduğu klasör yolunu döndürür |

**Önemli:** Path sınıfı dosya oluşturmaz, silmez veya taşımaz. Dosya yolları üzerinde işlem gerçekleştirir.

---

# 💻 5. Environment Sınıfı

`Environment` sınıfı, programın çalıştığı sistem hakkında bilgi almak için kullanılır.

Bu sınıf `System` isim alanında bulunmaktadır.

## 5.1. Environment.GetFolderPath()

Bilgisayardaki özel klasörlerin konumlarını almak için kullanılır.

```csharp
string belgeler = Environment.GetFolderPath(
    Environment.SpecialFolder.MyDocuments
);

Console.WriteLine(belgeler);
```

Örnek çıktı:

```text
C:\Users\Kullanici\Documents
```

Kullanıcının sistem ayarlarına göre bu yol değişebilir.

### Belgeler Klasörü İçerisinde Dosya Yolu Oluşturma

```csharp
string belgeler = Environment.GetFolderPath(
    Environment.SpecialFolder.MyDocuments
);

string klasorYolu = Path.Combine(
    belgeler,
    "BelgelerKlasorum"
);

string dosyaYolu = Path.Combine(
    klasorYolu,
    "Notlar.txt"
);

Console.WriteLine(dosyaYolu);
```

Bu işlem yalnızca dosya yolunu oluşturur. Fiziksel klasör veya dosya henüz oluşturulmaz.

## 5.2. Environment.NewLine

İşletim sistemine uygun yeni satır karakterini oluşturur.

```csharp
string metin = "Gülşah - 65"
    + Environment.NewLine
    + "Ayşe - 90";

Console.WriteLine(metin);
```

Çıktı:

```text
Gülşah - 65
Ayşe - 90
```

## Projede Kullanılan Ana Klasör

Projede bütün dosya işlemlerinin gerçekleştirileceği ana klasör aşağıdaki şekilde tanımlanmıştır:

```csharp
static readonly string AnaKlasor = Path.Combine(
    Environment.GetFolderPath(
        Environment.SpecialFolder.MyDocuments),
    "NesneTabanliProgramlama"
);
```

Dosya yolu ise:

```csharp
static readonly string DosyaYolu =
    Path.Combine(AnaKlasor, "Notlar.txt");
```

şeklinde tanımlanmıştır.

Bu sayede program farklı bilgisayarlarda kullanıcının kendi Belgeler klasörünü kullanabilir.

---

# 📁 6. Directory Sınıfı – Klasör İşlemleri

`Directory` sınıfı, klasörler üzerinde işlem gerçekleştirmek için kullanılan statik bir sınıftır.

Nesne oluşturmadan doğrudan metotlarına erişilebilir.

## 6.1. Directory.Exists()

Bir klasörün mevcut olup olmadığını kontrol eder.

```csharp
string klasor = @"C:\NesneTabanliProgramlama";

if (Directory.Exists(klasor))
{
    Console.WriteLine("Klasör mevcut.");
}
else
{
    Console.WriteLine("Klasör bulunamadı.");
}
```

Metot `bool` türünde değer döndürür.

- `true`: Klasör mevcut.
- `false`: Klasör bulunamadı veya varlığı doğrulanamadı.

## 6.2. Directory.CreateDirectory()

Yeni bir klasör oluşturmak için kullanılır.

```csharp
string klasor = Path.Combine(
    AnaKlasor,
    "BelgelerKlasorum"
);

if (!Directory.Exists(klasor))
{
    Directory.CreateDirectory(klasor);

    Console.WriteLine("Klasör oluşturuldu.");
}
else
{
    Console.WriteLine("Klasör zaten mevcut.");
}
```

Buradaki `!` operatörü mantıksal değerin tersini alır.

```csharp
!Directory.Exists(klasor)
```

ifadesi klasör mevcut değilse `true` değerini döndürür.

**Not:** `Directory.CreateDirectory()` metodu, klasör zaten mevcutsa klasörü yeniden oluşturmaz ve mevcut içeriğini silmez.

---

# 📄 7. File Sınıfı – Dosya İşlemleri

`File` sınıfı, dosyalar üzerinde işlem gerçekleştirmek için kullanılan statik bir sınıftır.

Bu sınıf sayesinde dosya oluşturma, yazma, okuma, kopyalama, taşıma ve silme işlemleri yapılabilir.

## 7.1. File.Exists()

Dosyanın mevcut olup olmadığını kontrol eder.

```csharp
if (File.Exists(DosyaYolu))
{
    Console.WriteLine("Dosya mevcut.");
}
else
{
    Console.WriteLine("Dosya bulunamadı.");
}
```

## 7.2. File.Create()

Yeni bir dosya oluşturmak için kullanılır.

```csharp
if (!File.Exists(DosyaYolu))
{
    using (FileStream dosya = File.Create(DosyaYolu))
    {
        Console.WriteLine("Dosya oluşturuldu.");
    }
}
```

`File.Create()` metodu bir `FileStream` nesnesi döndürür.

Bu nedenle dosya oluşturulduktan sonra ilgili akışın kapatılması gerekir.

`using` bloğu sayesinde bu işlem otomatik olarak gerçekleştirilir.

**Dikkat:** File.Create() mevcut bir dosya üzerinde kullanılırsa dosyanın içeriği silinebilir. Bu nedenle önce `File.Exists()` ile kontrol yapılması önemlidir.

---

# ✍️ 8. Dosyaya Veri Yazma ve Veri Ekleme

## 8.1. File.WriteAllText()

Bir dosyaya metin yazmak için kullanılır.

```csharp
File.WriteAllText(
    DosyaYolu,
    "Gülşah - 65"
);
```

Dosya içeriği:

```text
Gülşah - 65
```

Dosya mevcut değilse oluşturulur.

Dosya mevcutsa eski içerik silinir ve yeni içerik yazılır.

## 8.2. File.AppendAllText()

Dosyanın mevcut içeriğini silmeden sonuna yeni veri eklemek için kullanılır.

```csharp
File.AppendAllText(
    DosyaYolu,
    Environment.NewLine + "Ayşe - 90"
);

File.AppendAllText(
    DosyaYolu,
    Environment.NewLine + "Ahmet - 70"
);
```

Dosyanın son hali:

```text
Gülşah - 65
Ayşe - 90
Ahmet - 70
```

## WriteAllText ve AppendAllText Arasındaki Fark

| WriteAllText | AppendAllText |
|---|---|
| Dosyaya yeni içerik yazar | Dosyanın sonuna içerik ekler |
| Eski içeriği siler | Eski içeriği korur |
| Dosya yoksa oluşturur | Dosya yoksa oluşturur |
| İçeriği tamamen değiştirmek için kullanılır | Yeni kayıt eklemek için kullanılır |

**Örnek kullanım:** Öğrenci notlarının tutulduğu bir dosyaya yeni öğrenci eklemek için `AppendAllText()` kullanılabilir.

---

# 📖 9. Dosyadan Veri Okuma

## 9.1. File.ReadAllText()

Dosyanın tamamını tek bir `string` olarak okumak için kullanılır.

```csharp
string icerik = File.ReadAllText(DosyaYolu);

Console.WriteLine(icerik);
```

Çıktı:

```text
Gülşah - 65
Ayşe - 90
Ahmet - 70
```

## 9.2. File.ReadAllLines()

Dosyanın bütün satırlarını okuyarak bir `string` dizisine aktarır.

```csharp
string[] icerikler =
    File.ReadAllLines(DosyaYolu);

foreach (string satir in icerikler)
{
    Console.WriteLine(satir);
}
```

Her satır dizinin ayrı bir elemanı olarak tutulur.

```text
icerikler[0] = Gülşah - 65
icerikler[1] = Ayşe - 90
icerikler[2] = Ahmet - 70
```

## ReadAllText ve ReadAllLines Arasındaki Fark

| ReadAllText | ReadAllLines |
|---|---|
| `string` döndürür | `string[]` döndürür |
| Dosyanın tamamını tek metin olarak okur | Dosyayı satırlara ayırarak okur |
| Genel metin gösterimi için kullanılabilir | Satır bazlı arama ve işlemler için kullanılabilir |

Her iki metot da dosyanın içeriğini belleğe alır. Çok büyük dosyalarda `StreamReader` ile satır satır okuma tercih edilebilir.

---

# 🔍 10. Dosya İçerisinde Arama Yapma

Dosya içerisindeki belirli bir öğrenciye ait kaydı bulmak için `ReadAllLines()` ve `StartsWith()` metotları birlikte kullanılabilir.

```csharp
string[] icerikler =
    File.ReadAllLines(DosyaYolu);

foreach (string satir in icerikler)
{
    if (satir.StartsWith("Ayşe"))
    {
        Console.WriteLine(
            "Ayşe'nin kaydı: " + satir
        );
    }
}
```

Çıktı:

```text
Ayşe'nin kaydı: Ayşe - 90
```

## StartsWith()

Bir metnin belirtilen ifade ile başlayıp başlamadığını kontrol eder.

```csharp
satir.StartsWith("Ayşe")
```

## Contains()

Bir metnin içerisinde belirtilen ifadenin bulunup bulunmadığını kontrol eder.

```csharp
if (satir.Contains("Ayşe"))
{
    Console.WriteLine(satir);
}
```

## EndsWith()

Bir metnin belirtilen ifade ile bitip bitmediğini kontrol eder.

```csharp
if (satir.EndsWith("90"))
{
    Console.WriteLine(satir);
}
```

| Metot | Açıklama |
|---|---|
| `StartsWith()` | Metnin başlangıcını kontrol eder |
| `Contains()` | Metnin içerisinde arama yapar |
| `EndsWith()` | Metnin sonunu kontrol eder |

---

# 📝 11. StreamWriter Sınıfı

`StreamWriter`, metin dosyalarına veri yazmak için kullanılan bir sınıftır.

`File` sınıfından farklı olarak `StreamWriter` kullanırken bir nesne oluşturulur.

## 11.1. StreamWriter Nesnesi Oluşturma

```csharp
StreamWriter yazici =
    new StreamWriter(DosyaYolu, true);

yazici.WriteLine("Gülşah - 65");
yazici.WriteLine("Ayşe - 90");
yazici.WriteLine("Ahmet - 70");

yazici.Close();
```

Burada:

```csharp
new StreamWriter(DosyaYolu, true)
```

ifadesindeki ikinci parametre, dosyaya ekleme yapılıp yapılmayacağını belirler.

| Parametre | Açıklama |
|---|---|
| `true` | Mevcut içeriğin sonuna ekler |
| `false` | Eski içeriği silerek yeniden yazar |

## 11.2. Write() ve WriteLine() Arasındaki Fark

```csharp
yazici.Write("Gülşah");
yazici.Write(" - 65");
```

`Write()` yazma işleminin ardından otomatik olarak yeni satıra geçmez.

```csharp
yazici.WriteLine("Gülşah - 65");
yazici.WriteLine("Ayşe - 90");
```

`WriteLine()` yazma işleminin ardından yeni satıra geçer.

## 11.3. Using ile StreamWriter Kullanımı

```csharp
string yol = Path.Combine(
    AnaKlasor,
    "StreamNotlari.txt"
);

using (StreamWriter yazici =
    new StreamWriter(yol, false, Encoding.UTF8))
{
    yazici.WriteLine("Gülşah - 65");
    yazici.WriteLine("Ayşe - 90");
    yazici.WriteLine("Ahmet - 70");
}
```

`using` bloğu tamamlandığında `StreamWriter` nesnesi otomatik olarak kapatılır ve bekleyen yazma işlemleri tamamlanır.

Bu nedenle ayrıca `Close()` metodunun çağrılması gerekmez.

---

# 📖 12. StreamReader Sınıfı

`StreamReader`, metin dosyalarından veri okumak için kullanılan bir sınıftır.

Bu sınıf kullanılırken `new` anahtar kelimesi ile nesne oluşturulur.

## 12.1. ReadToEnd()

Dosyanın mevcut okuma konumundan sonuna kadar bütün metni okur.

```csharp
using (StreamReader okuyucu =
    new StreamReader(DosyaYolu))
{
    string icerik = okuyucu.ReadToEnd();

    Console.WriteLine(icerik);
}
```

## 12.2. ReadLine()

Dosyadan bir satır okumak için kullanılır.

```csharp
using (StreamReader okuyucu =
    new StreamReader(DosyaYolu))
{
    string satir = okuyucu.ReadLine();

    Console.WriteLine(satir);
}
```

Örnek çıktı:

```text
Gülşah - 65
```

## 12.3. While ile Satır Satır Okuma

```csharp
using (StreamReader okuyucu =
    new StreamReader(DosyaYolu))
{
    string satir;

    while ((satir = okuyucu.ReadLine()) != null)
    {
        Console.WriteLine(satir);
    }
}
```

`ReadLine()` metodu dosyanın sonuna ulaşıldığında `null` değerini döndürür.

Bu nedenle `while` döngüsü dosyanın sonuna ulaşılana kadar devam eder.

## StreamReader Metotları

| Metot veya Özellik | Açıklama |
|---|---|
| `ReadLine()` | Bir satır okur |
| `ReadToEnd()` | Kalan bütün içeriği okur |
| `Read()` | Karakter okumak için kullanılabilir |
| `EndOfStream` | Akışın sonuna ulaşılıp ulaşılmadığını belirtir |
| `Close()` | Okuma akışını kapatır |

**Önemli:** `ReadToEnd()` çağrıldıktan sonra okuyucu dosyanın sonuna ulaşır. Aynı okuyucu üzerinde hemen ardından `ReadLine()` çağrılırsa `null` döner. İki yöntemi ayrı ayrı denemek için yeni bir `StreamReader` nesnesi oluşturulabilir.

---

# 🔄 13. File ve StreamReader/StreamWriter Arasındaki Fark

| File | StreamReader / StreamWriter |
|---|---|
| Statik sınıftır | Nesne oluşturularak kullanılır |
| `new` kullanılmaz | `new` kullanılır |
| Kısa ve doğrudan işlemler sağlar | Akış üzerinde daha ayrıntılı kontrol sağlar |
| Dosyanın tamamı tek seferde okunabilir | Satır veya karakter bazlı okuma yapılabilir |
| Dosyaya doğrudan metin yazılabilir | Birden fazla yazma işlemi aynı akış üzerinden yapılabilir |
| İlgili metotlar dosyayı otomatik kapatır | Akış kapatılmalı veya `using` kullanılmalıdır |

### File Kullanımı

```csharp
File.WriteAllText(DosyaYolu, "Merhaba");
```

### StreamWriter Kullanımı

```csharp
using (StreamWriter yazici =
    new StreamWriter(DosyaYolu))
{
    yazici.WriteLine("Merhaba");
}
```

Her iki yöntem de dosyaya metin yazabilir. Kullanılacak yöntem uygulamanın ihtiyacına göre belirlenir.

---

# 📊 14. FileInfo Sınıfı

`FileInfo`, bir dosyanın özelliklerine erişmek ve dosya üzerinde nesne tabanlı işlemler gerçekleştirmek için kullanılır.

`File` sınıfından farklı olarak `FileInfo` sınıfından nesne oluşturulur.

## FileInfo Nesnesi Oluşturma

```csharp
FileInfo dosyaBilgisi =
    new FileInfo(DosyaYolu);
```

Bu işlem tek başına fiziksel bir dosya oluşturmaz.

## Dosya Bilgilerini Görüntüleme

```csharp
FileInfo dosyaBilgisi =
    new FileInfo(DosyaYolu);

if (dosyaBilgisi.Exists)
{
    Console.WriteLine(
        "Dosya Adı: " + dosyaBilgisi.Name
    );

    Console.WriteLine(
        "Tam Yol: " + dosyaBilgisi.FullName
    );

    Console.WriteLine(
        "Dosya Boyutu: " + dosyaBilgisi.Length
    );

    Console.WriteLine(
        "Oluşturulma Tarihi: "
        + dosyaBilgisi.CreationTime
    );

    Console.WriteLine(
        "Son Değiştirilme Tarihi: "
        + dosyaBilgisi.LastWriteTime
    );
}
else
{
    Console.WriteLine("Dosya bulunamadı.");
}
```

## FileInfo Özellikleri

| Özellik | Açıklama |
|---|---|
| `Name` | Dosyanın adı |
| `FullName` | Dosyanın tam yolu |
| `Extension` | Dosyanın uzantısı |
| `Length` | Dosyanın bayt cinsinden boyutu |
| `Exists` | Dosyanın mevcut olup olmadığı |
| `CreationTime` | Dosyanın oluşturulma zamanı |
| `LastWriteTime` | Dosyanın son değiştirilme zamanı |
| `DirectoryName` | Dosyanın bulunduğu klasörün yolu |
| `IsReadOnly` | Dosyanın salt okunur olup olmadığı |

## FileInfo Metotları

FileInfo sınıfı yalnızca dosya bilgilerini almak için kullanılmaz. Dosya üzerinde işlem gerçekleştiren metotları da bulunmaktadır.

```csharp
FileInfo dosya = new FileInfo(DosyaYolu);
```

| Metot | Açıklama |
|---|---|
| `Create()` | Dosya oluşturur |
| `CopyTo()` | Dosyayı kopyalar |
| `MoveTo()` | Dosyayı taşır |
| `Delete()` | Dosyayı siler |
| `Refresh()` | Dosya bilgilerini yeniler |

### Ek Örnek: FileInfo ile Kopyalama

```csharp
string hedef = Path.Combine(
    AnaKlasor,
    "FileInfoYedek.txt"
);

if (dosya.Exists)
{
    dosya.CopyTo(hedef, true);
}
```

---

# 📁 15. DirectoryInfo Sınıfı

`DirectoryInfo`, klasör bilgilerine erişmek ve klasörler üzerinde nesne tabanlı işlemler gerçekleştirmek için kullanılır.

## DirectoryInfo Nesnesi Oluşturma

```csharp
DirectoryInfo klasorBilgisi =
    new DirectoryInfo(AnaKlasor);
```

## Klasör Bilgilerini Görüntüleme

```csharp
DirectoryInfo klasorBilgisi =
    new DirectoryInfo(AnaKlasor);

if (klasorBilgisi.Exists)
{
    Console.WriteLine(
        "Klasör Adı: " + klasorBilgisi.Name
    );

    Console.WriteLine(
        "Tam Yol: " + klasorBilgisi.FullName
    );

    Console.WriteLine(
        "Oluşturulma Tarihi: "
        + klasorBilgisi.CreationTime
    );

    if (klasorBilgisi.Parent != null)
    {
        Console.WriteLine(
            "Üst Klasör: "
            + klasorBilgisi.Parent.FullName
        );
    }
}
```

## DirectoryInfo Özellikleri

| Özellik | Açıklama |
|---|---|
| `Name` | Klasörün adı |
| `FullName` | Klasörün tam yolu |
| `Exists` | Klasörün mevcut olup olmadığı |
| `CreationTime` | Oluşturulma zamanı |
| `LastWriteTime` | Son değiştirilme zamanı |
| `Parent` | Bir üst klasör |
| `Root` | Kök dizin |

## DirectoryInfo Metotları

| Metot | Açıklama |
|---|---|
| `Create()` | Klasör oluşturur |
| `CreateSubdirectory()` | Alt klasör oluşturur |
| `GetFiles()` | Dosyaları FileInfo nesneleri olarak döndürür |
| `GetDirectories()` | Alt klasörleri DirectoryInfo nesneleri olarak döndürür |
| `MoveTo()` | Klasörü taşır |
| `Delete()` | Klasörü siler |

### Ek Örnek: DirectoryInfo ile Dosyaları Listeleme

```csharp
DirectoryInfo klasor =
    new DirectoryInfo(AnaKlasor);

FileInfo[] dosyalar = klasor.GetFiles("*.txt");

foreach (FileInfo dosya in dosyalar)
{
    Console.WriteLine(
        dosya.Name + " - " + dosya.Length + " bayt"
    );
}
```

---

# ⚖️ 16. File, FileInfo, Directory ve DirectoryInfo Arasındaki Farklar

| Sınıf | Kullanım Şekli | Kullanım Amacı |
|---|---|---|
| `File` | Statik | Dosya işlemleri |
| `FileInfo` | Nesne oluşturulur | Dosya bilgileri ve işlemleri |
| `Directory` | Statik | Klasör işlemleri |
| `DirectoryInfo` | Nesne oluşturulur | Klasör bilgileri ve işlemleri |

## Statik Metot Kullanımı

```csharp
File.Exists(DosyaYolu);

Directory.Exists(AnaKlasor);
```

Bu örneklerde sınıflardan nesne oluşturulmamıştır.

## Nesne Üzerinden Kullanım

```csharp
FileInfo dosya = new FileInfo(DosyaYolu);

DirectoryInfo klasor =
    new DirectoryInfo(AnaKlasor);

Console.WriteLine(dosya.Exists);

Console.WriteLine(klasor.Exists);
```

Bu örneklerde `new` anahtar kelimesi ile nesne oluşturulmuş ve nesnelerin özelliklerine erişilmiştir.

Bu kullanım, önceki haftalarda öğrenilen sınıf, nesne, constructor, property ve statik metot kavramlarıyla doğrudan ilişkilidir.

---

# 📋 17. File.Copy() – Dosya Kopyalama

Bir dosyayı başka bir konuma kopyalamak veya yedeğini oluşturmak için kullanılır.

```csharp
string kaynak = Path.Combine(
    AnaKlasor,
    "Notlar.txt"
);

string hedef = Path.Combine(
    AnaKlasor,
    "NotlarYedek.txt"
);

File.Copy(kaynak, hedef, true);

Console.WriteLine("Dosya kopyalandı.");
```

## File.Copy() Parametreleri

```csharp
File.Copy(kaynak, hedef, true);
```

| Parametre | Açıklama |
|---|---|
| `kaynak` | Kopyalanacak dosyanın yolu |
| `hedef` | Yeni dosyanın oluşturulacağı yol |
| `true` | Hedef dosya mevcutsa üzerine yazılmasına izin verir |
| `false` | Hedef dosya mevcutsa üzerine yazılmasına izin vermez |

`false` kullanıldığında hedef dosya zaten mevcutsa hata oluşur.

### İşlem Öncesi

```text
NesneTabanliProgramlama/
└── Notlar.txt
```

### İşlem Sonrası

```text
NesneTabanliProgramlama/
├── Notlar.txt
└── NotlarYedek.txt
```

Kopyalama işleminde kaynak dosya silinmez.

---

# 🚚 18. File.Move() – Dosya Taşıma

Bir dosyayı bulunduğu konumdan başka bir konuma taşımak için kullanılır.

```csharp
string kaynak = Path.Combine(
    AnaKlasor,
    "NotlarYedek.txt"
);

string arsiv = Path.Combine(
    AnaKlasor,
    "Arsiv"
);

Directory.CreateDirectory(arsiv);

string hedef = Path.Combine(
    arsiv,
    "NotlarYedek.txt"
);

if (File.Exists(kaynak) && !File.Exists(hedef))
{
    File.Move(kaynak, hedef);

    Console.WriteLine("Dosya arşive taşındı.");
}
```

Dosyanın taşınacağı hedef klasör mevcut olmalıdır.

### İşlem Öncesi

```text
NesneTabanliProgramlama/
├── Notlar.txt
├── NotlarYedek.txt
└── Arsiv/
```

### İşlem Sonrası

```text
NesneTabanliProgramlama/
├── Notlar.txt
└── Arsiv/
    └── NotlarYedek.txt
```

## File.Copy ve File.Move Arasındaki Fark

| File.Copy() | File.Move() |
|---|---|
| Dosyanın kopyasını oluşturur | Dosyayı başka bir konuma taşır |
| Kaynak dosya korunur | Başarılı işlemden sonra kaynak konumda dosya kalmaz |
| Yedekleme için kullanılabilir | Arşivleme ve düzenleme için kullanılabilir |

---

# ✏️ 19. Dosyanın Yeniden Adlandırılması

C# dilinde `File.Move()` metodu dosyanın adını değiştirmek için de kullanılabilir.

```csharp
string eskiAd = Path.Combine(
    AnaKlasor,
    "Arsiv",
    "NotlarYedek.txt"
);

string yeniAd = Path.Combine(
    AnaKlasor,
    "Arsiv",
    "EskiYedek.txt"
);

if (File.Exists(eskiAd) && !File.Exists(yeniAd))
{
    File.Move(eskiAd, yeniAd);

    Console.WriteLine("Dosyanın adı değiştirildi.");
}
```

Burada dosyanın bulunduğu klasör değişmemiştir. Yalnızca dosyanın adı değiştirilmiştir.

```text
NotlarYedek.txt → EskiYedek.txt
```

**Önemli:** Dosya yeniden adlandırılırken hedefte aynı isimli başka bir dosyanın bulunup bulunmadığı kontrol edilmelidir.

---

# 🗑️ 20. File.Delete() – Dosya Silme

Bir dosyayı silmek için kullanılır.

```csharp
string dosyaYolu = Path.Combine(
    AnaKlasor,
    "StreamNotlari.txt"
);

if (File.Exists(dosyaYolu))
{
    File.Delete(dosyaYolu);

    Console.WriteLine("Dosya silindi.");
}
else
{
    Console.WriteLine("Dosya bulunamadı.");
}
```

Dosya silme işleminden önce `File.Exists()` ile dosyanın varlığı kontrol edilebilir.

`File.Delete()` dosya mevcut değilse normal koşullarda hata oluşturmaz. Ancak varlık kontrolü kullanıcıya uygun mesaj verilmesini sağlar.

**Dikkat:** File.Delete() ile silinen dosyalar normalde Geri Dönüşüm Kutusu'na gönderilmez. Bu nedenle silme işlemleri dikkatli yapılmalıdır.

---

# 📑 21. Directory.GetFiles() – Dosyaları Listeleme

Bir klasör içerisinde bulunan dosyaları listelemek için kullanılır.

```csharp
string[] dosyalar =
    Directory.GetFiles(AnaKlasor);

foreach (string dosya in dosyalar)
{
    Console.WriteLine(dosya);
}
```

`Directory.GetFiles()` metodu dosya yollarını `string[]` olarak döndürür.

## Belirli Uzantıdaki Dosyaları Listeleme

Yalnızca `.txt` uzantılı dosyaları listelemek için:

```csharp
string[] dosyalar =
    Directory.GetFiles(AnaKlasor, "*.txt");

foreach (string dosya in dosyalar)
{
    Console.WriteLine(dosya);

    Console.WriteLine(
        Path.GetFileName(dosya)
    );
}
```

Buradaki `*` karakteri arama deseninde herhangi bir karakter dizisini temsil eder.

| Arama Deseni | Açıklama |
|---|---|
| `*.txt` | TXT dosyaları |
| `*.pdf` | PDF dosyaları |
| `*.docx` | Word dosyaları |
| `*.jpg` | JPG dosyaları |
| `Notlar*` | Adı Notlar ile başlayan dosyalar |
| `*` | Bütün dosyalar |

## Ek Örnek: Alt Klasörlerdeki Dosyaları da Listeleme

```csharp
string[] dosyalar = Directory.GetFiles(
    AnaKlasor,
    "*.txt",
    SearchOption.AllDirectories
);

foreach (string dosya in dosyalar)
{
    Console.WriteLine(dosya);
}
```

`SearchOption.AllDirectories` kullanıldığında alt klasörler de taranır.

---

# 📂 22. Directory.GetDirectories() – Klasörleri Listeleme

Bir klasör içerisinde bulunan alt klasörleri listelemek için kullanılır.

```csharp
string[] klasorler =
    Directory.GetDirectories(AnaKlasor);

foreach (string klasor in klasorler)
{
    Console.WriteLine(klasor);

    Console.WriteLine(
        Path.GetFileName(klasor)
    );
}
```

Örnek klasör yapısı:

```text
NesneTabanliProgramlama/
├── Arsiv/
├── BelgelerKlasorum/
└── Notlar.txt
```

Örnek çıktı:

```text
Arsiv
BelgelerKlasorum
```

`Directory.GetDirectories()` dosyaları değil, alt klasörleri döndürür.

---

# 🚚 23. Directory.Move() – Klasör Taşıma ve Yeniden Adlandırma

Bir klasörü taşımak veya yeniden adlandırmak için kullanılır.

```csharp
string klasorKaynak = Path.Combine(
    AnaKlasor,
    "Arsiv"
);

string klasorHedef = Path.Combine(
    AnaKlasor,
    "Yedek"
);

if (Directory.Exists(klasorKaynak)
    && !Directory.Exists(klasorHedef))
{
    Directory.Move(
        klasorKaynak,
        klasorHedef
    );

    Console.WriteLine("Klasör taşındı.");
}
```

### İşlem Öncesi

```text
NesneTabanliProgramlama/
└── Arsiv/
    └── EskiYedek.txt
```

### İşlem Sonrası

```text
NesneTabanliProgramlama/
└── Yedek/
    └── EskiYedek.txt
```

Klasör taşınırken içerisindeki dosyalar ve alt klasörler de taşınır.

**Not:** Directory.Move() hedef klasör zaten mevcutsa hata oluşturabilir. Ayrıca taşıma işlemi farklı diskler arasında desteklenmeyebilir.

---

# 📋 24. Klasör Kopyalama

`File.Copy()` tek bir dosyayı kopyalamak için kullanılır.

Ancak `Directory` sınıfında doğrudan `Directory.Copy()` isimli bir metot bulunmamaktadır.

Bir klasörün kopyalanabilmesi için:

1. Hedef klasör oluşturulur.
2. Kaynak klasördeki dosyalar listelenir.
3. Her dosya `File.Copy()` ile hedef klasöre kopyalanır.
4. Alt klasörler varsa aynı işlemler onlar için de gerçekleştirilir.

## Ek Örnek: Klasördeki Dosyaları Kopyalama

```csharp
string kaynak = Path.Combine(
    AnaKlasor,
    "Arsiv"
);

string hedef = Path.Combine(
    AnaKlasor,
    "ArsivKopyasi"
);

if (Directory.Exists(kaynak))
{
    Directory.CreateDirectory(hedef);

    string[] dosyalar =
        Directory.GetFiles(kaynak);

    foreach (string dosya in dosyalar)
    {
        string dosyaAdi =
            Path.GetFileName(dosya);

        string hedefDosya =
            Path.Combine(hedef, dosyaAdi);

        File.Copy(dosya, hedefDosya, true);
    }

    Console.WriteLine("Dosyalar kopyalandı.");
}
```

Bu örnek yalnızca kaynak klasörün doğrudan içerisindeki dosyaları kopyalar. Alt klasörlerin de kopyalanabilmesi için recursive (özyinelemeli) bir metot oluşturulabilir.

---

# 🗑️ 25. Directory.Delete() – Klasör Silme

Bir klasörü silmek için kullanılır.

## 25.1. Boş Klasör Silme

```csharp
Directory.Delete(klasorYolu);
```

veya:

```csharp
Directory.Delete(klasorYolu, false);
```

Bu kullanımda klasör boş değilse hata oluşur.

## 25.2. Klasörü İçeriğiyle Birlikte Silme

```csharp
Directory.Delete(klasorYolu, true);
```

İkinci parametre `true` olduğunda klasör, içerisindeki dosyalar ve alt klasörlerle birlikte silinir.

## Kullanıcı Onayı ile Klasör Silme

```csharp
string klasorHedef = Path.Combine(
    AnaKlasor,
    "Yedek"
);

if (Directory.Exists(klasorHedef))
{
    Console.Write(
        "Klasör ve içeriği silinsin mi? (EVET): "
    );

    if (Console.ReadLine() == "EVET")
    {
        Directory.Delete(klasorHedef, true);

        Console.WriteLine("Klasör silindi.");
    }
    else
    {
        Console.WriteLine("İşlem iptal edildi.");
    }
}
else
{
    Console.WriteLine("Klasör bulunamadı.");
}
```

| Kullanım | Açıklama |
|---|---|
| `Directory.Delete(yol)` | Boş klasörü siler |
| `Directory.Delete(yol, false)` | Boş klasörü siler |
| `Directory.Delete(yol, true)` | Klasörü bütün içeriğiyle birlikte siler |

**DİKKAT:** `Directory.Delete(yol, true)` kullanılırken hedef klasör mutlaka kontrol edilmelidir. Yanlış klasörün silinmesi önemli veri kayıplarına neden olabilir.

---

# 🔐 26. Using Bloğu ve Kaynak Yönetimi

Dosya işlemleri sırasında açılan dosyaların işlem tamamlandıktan sonra kapatılması gerekir.

Açık kalan dosyalar başka işlemler tarafından kullanılamayabilir veya kaynak tüketimine neden olabilir.

## Close() Kullanımı

```csharp
StreamWriter yazici =
    new StreamWriter(DosyaYolu);

yazici.WriteLine("Merhaba");

yazici.Close();
```

## Using Kullanımı

```csharp
using (StreamWriter yazici =
    new StreamWriter(DosyaYolu))
{
    yazici.WriteLine("Merhaba");
}
```

`using` bloğu sona erdiğinde ilgili nesnenin `Dispose()` metodu otomatik olarak çağrılır.

Bu işlem, kullanılan dosya kaynaklarının serbest bırakılmasını sağlar.

## Using ile FileStream

```csharp
using (FileStream dosya =
    File.Create(DosyaYolu))
{
    Console.WriteLine("Dosya oluşturuldu.");
}
```

## Using ile StreamReader

```csharp
using (StreamReader okuyucu =
    new StreamReader(DosyaYolu))
{
    Console.WriteLine(okuyucu.ReadToEnd());
}
```

Using kullanımı, blok içerisinde bir hata oluşsa bile ilgili kaynağın serbest bırakılmasını sağlar.

---

# ⚠️ 27. Try-Catch ile Hata Yönetimi

Dosya ve klasör işlemleri sırasında çeşitli hatalar oluşabilir.

Örneğin:

- Dosya bulunamayabilir.
- Klasör bulunamayabilir.
- Dosya başka bir program tarafından kullanılıyor olabilir.
- Dosyaya erişim yetkisi bulunmayabilir.
- Hedef dosya zaten mevcut olabilir.
- Dosya yolu geçersiz olabilir.

Bu tür durumlarda `try-catch` yapısı kullanılabilir.

```csharp
try
{
    string icerik =
        File.ReadAllText(DosyaYolu);

    Console.WriteLine(icerik);
}
catch (IOException ex)
{
    Console.WriteLine(
        "Dosya sistemi hatası: " + ex.Message
    );
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine(
        "Erişim yetkisi hatası: " + ex.Message
    );
}
```

## Kullanılan Hata Türleri

| Exception | Açıklama |
|---|---|
| `IOException` | Genel giriş/çıkış işlemi hataları |
| `FileNotFoundException` | Dosya bulunamadığında oluşabilir |
| `DirectoryNotFoundException` | Klasör bulunamadığında oluşabilir |
| `UnauthorizedAccessException` | Erişim yetkisi olmadığında oluşabilir |
| `ArgumentException` | Geçersiz parametre kullanıldığında oluşabilir |

`try-catch` yapısı, yakalanan hataların program tarafından yönetilmesini sağlar.

---

# 💻 28. Program.cs – Menü Sistemi

Bu projede bütün dosya ve klasör işlemleri tek bir `Program.cs` dosyası içerisinde ayrı statik metotlar halinde tanımlanmıştır.

Program çalıştırıldığında kullanıcıya aşağıdaki menü sunulur:

```text
=== DOSYA İŞLEMLERİ ===

1 - Path ve dosya yolları
2 - Klasör oluşturma
3 - Dosya oluşturma
4 - Dosyaya yazma, ekleme ve okuma
5 - Dosyada satır arama
6 - StreamWriter ve StreamReader
7 - FileInfo
8 - Dosya kopyalama, taşıma ve yeniden adlandırma
9 - DirectoryInfo
10 - Dosya ve klasör listeleme
11 - Klasör taşıma
12 - Dosya silme
13 - Klasör silme
0 - Çıkış

Seçiminiz:
```

Kullanıcının girdiği seçime göre ilgili metot `switch-case` yapısı ile çağrılır.

```csharp
switch (secim)
{
    case "1":
        PathOrnegi();
        break;

    case "2":
        KlasorOlusturma();
        break;

    case "3":
        DosyaOlusturma();
        break;

    case "4":
        DosyayaYazmaOkuma();
        break;

    case "0":
        return;

    default:
        Console.WriteLine("Geçersiz seçim.");
        break;
}
```

## Program.cs İçerisindeki Metotlar

| Menü | Metot | Açıklama |
|---|---|---|
| 1 | `PathOrnegi()` | Dosya yollarını inceleme |
| 2 | `KlasorOlusturma()` | Yeni klasör oluşturma |
| 3 | `DosyaOlusturma()` | Yeni dosya oluşturma |
| 4 | `DosyayaYazmaOkuma()` | Dosyaya yazma, ekleme ve okuma |
| 5 | `SatirArama()` | Dosya içerisinde öğrenci arama |
| 6 | `StreamOrnegi()` | StreamWriter ve StreamReader kullanımı |
| 7 | `FileInfoOrnegi()` | Dosya özelliklerini görüntüleme |
| 8 | `KopyalaTasiYenidenAdlandir()` | Kopyalama, taşıma ve ad değiştirme |
| 9 | `DirectoryInfoOrnegi()` | Klasör özelliklerini görüntüleme |
| 10 | `DosyaVeKlasorListeleme()` | Dosya ve klasörleri listeleme |
| 11 | `KlasorTasi()` | Klasörü taşıma veya yeniden adlandırma |
| 12 | `DosyaSil()` | Örnek dosyayı silme |
| 13 | `KlasorSil()` | Örnek klasörü silme |

README içerisinde ayrıca `ReadToEnd()`, `FileInfo.CopyTo()`, `DirectoryInfo.GetFiles()` ve klasör içeriğini kopyalama gibi ek öğrenme örnekleri bulunmaktadır. Bu örnekler öğrenciler tarafından Program.cs dosyasına eklenerek denenebilir.

---

# 📊  Bu Haftanın Metot ve Özellik Özeti

| Sınıf | Metot / Özellik | Açıklama |
|---|---|---|
| `Path` | `Combine()` | Yolları birleştirir |
| `Path` | `GetFileName()` | Dosya adını döndürür |
| `Path` | `GetExtension()` | Dosya uzantısını döndürür |
| `Path` | `GetFileNameWithoutExtension()` | Uzantısız dosya adını döndürür |
| `Path` | `GetDirectoryName()` | Klasör yolunu döndürür |
| `Environment` | `GetFolderPath()` | Özel sistem klasörünün yolunu döndürür |
| `Environment` | `NewLine` | Yeni satır karakterini döndürür |
| `File` | `Exists()` | Dosya varlığını kontrol eder |
| `File` | `Create()` | Dosya oluşturur |
| `File` | `WriteAllText()` | Dosyaya metin yazar |
| `File` | `AppendAllText()` | Dosyaya metin ekler |
| `File` | `ReadAllText()` | Bütün metni okur |
| `File` | `ReadAllLines()` | Satırları dizi olarak okur |
| `File` | `Copy()` | Dosyayı kopyalar |
| `File` | `Move()` | Dosyayı taşır veya yeniden adlandırır |
| `File` | `Delete()` | Dosyayı siler |
| `Directory` | `Exists()` | Klasör varlığını kontrol eder |
| `Directory` | `CreateDirectory()` | Klasör oluşturur |
| `Directory` | `GetFiles()` | Dosyaları listeler |
| `Directory` | `GetDirectories()` | Alt klasörleri listeler |
| `Directory` | `Move()` | Klasörü taşır veya yeniden adlandırır |
| `Directory` | `Delete()` | Klasörü siler |
| `FileInfo` | `Name` | Dosya adı |
| `FileInfo` | `Length` | Dosya boyutu |
| `FileInfo` | `CreationTime` | Oluşturulma zamanı |
| `DirectoryInfo` | `Name` | Klasör adı |
| `DirectoryInfo` | `FullName` | Klasörün tam yolu |
| `DirectoryInfo` | `Parent` | Üst klasör |
| `StreamWriter` | `Write()` | Metin yazar |
| `StreamWriter` | `WriteLine()` | Satır yazar |
| `StreamReader` | `ReadLine()` | Bir satır okur |
| `StreamReader` | `ReadToEnd()` | Kalan bütün metni okur |
| `using` | `Dispose()` | Kullanılan kaynakların serbest bırakılmasını sağlar |

---

# 📌 Sonuç

Bu haftaki uygulamalarda C# programlama dilinde dosya ve klasör işlemleri kapsamlı olarak ele alınmıştır.

- **Path** sınıfı ile dosya yollarının yönetilmesi,
- **Environment** sınıfı ile sistem klasörlerine erişilmesi,
- **File** sınıfı ile dosya işlemlerinin gerçekleştirilmesi,
- **Directory** sınıfı ile klasör işlemlerinin gerçekleştirilmesi,
- **FileInfo** sınıfı ile dosya bilgilerinin incelenmesi,
- **DirectoryInfo** sınıfı ile klasör bilgilerinin incelenmesi,
- **FileStream** sınıfı ile dosya akışının kullanılması,
- **StreamWriter** sınıfı ile dosyaya veri yazılması,
- **StreamReader** sınıfı ile dosyadan veri okunması,
- **using** ile kaynak yönetimi,
- **try-catch** ile hata yönetimi

uygulamalı olarak gösterilmiştir.



