# Sık Karşılaşılan C# Hataları ve Çözümleri

## 1. Noktalı Virgül Eksikliği (`; expected`)
- **Sorun:** Satır sonunda `;` unutulduğunda derleyici hata verir.
- **Çözüm:** Hata mesajının gösterdiği satırın sonuna `;` ekleyin.

## 2. Tip Dönüşüm Hatası (`FormatException`)
- **Sorun:** `Convert.ToInt32(Console.ReadLine())` kullanırken kullanıcı sayı yerine metin girdiğinde program çöker.
- **Çözüm:** Sayı doğrulaması için `int.TryParse()` kullanın.

```csharp
string giris = Console.ReadLine();
if (int.TryParse(giris, out int sayi))
{
    Console.WriteLine("Girilen sayı: " + sayi);
}
else
{
    Console.WriteLine("Lütfen geçerli bir sayı girin.");
}