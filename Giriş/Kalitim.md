# Kalıtım

#temel

Kalıtım, bir sınıfın başka bir sınıfın özellik ve metotlarını devralmasıdır. `virtual` bir metot, alt sınıfta `override` ile değiştirilebilir.

## Örnek

```csharp
Hayvan h = new Kedi();
h.SesCikar(); // Miyav

class Hayvan
{
    public virtual void SesCikar() => Console.WriteLine("...");
}

class Kedi : Hayvan
{
    public override void SesCikar() => Console.WriteLine("Miyav");
}
```

## İlgili notlar

- [[Sınıflar ve Nesneler]]] — kalıtımın temeli
- [[Metotlar]] — override edilen yapı
