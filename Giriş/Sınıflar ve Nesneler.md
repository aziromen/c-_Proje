# Sınıflar ve Nesneler

#temel

Sınıf, nesnelerin şablonudur; özellikleri ve davranışları tanımlar. Nesne ise `new` ile sınıftan oluşturulan örnektir.

## Örnek

```csharp
var o = new Ogrenci { Ad = "Ali" };
o.Tanit();

class Ogrenci
{
    public string Ad { get; set; } = "";
    public void Tanit() => Console.WriteLine($"Ben {Ad}");
}
```

## İlgili notlar

- [[Kapsulleme]] — verileri korumak için
- [[Kalitim]] — sınıftan sınıf türetmek için
- [[Metotlar]] — sınıfın davranışları