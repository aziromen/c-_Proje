# Kapsülleme

#temel

Kapsülleme, bir nesnenin verisini dışarıdan kontrolsüz değiştirilmeye karşı korumaktır. Alanlar `private` tutulur, erişim metot veya özellik üzerinden verilir.

## Örnek

```csharp
class Hesap
{
    public decimal Bakiye { get; private set; }
    public void Yatir(decimal tutar)
    {
        if (tutar > 0) Bakiye += tutar;
    }
}
```

## İlgili notlar

- [[Sınıflar ve Nesneler]] — kapsülleme sınıf içinde yapılır
- [[Koşul Yapıları]]] — gelen değer kontrol edilir
