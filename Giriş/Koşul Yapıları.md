# Koşul Yapıları (if - else)

Koşul yapıları, programın belirli bir şartın doğru olup olmamasına göre farklı kod bloklarını çalıştırmasını sağlar. En yaygın kullanılan yapı `if`, `else if` ve `else` bloklarıdır.

## Kısa Örnek
```csharp
int notDegeri = 75;

if (notDegeri >= 50)
{
    Console.WriteLine("Dersi geçtiniz.");
}
else
{
    Console.WriteLine("Dersten kaldınız.");
}