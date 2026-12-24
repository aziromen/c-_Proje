
# Proje :
**Bu proje, C# programlama dilinin temel kavramlarını, konsol uygulaması örneklerini ve karşılaşılan hataların çözümlerini düzenli bir yapıda toplamak amacıyla hazırlanmıştır. Tüm notlar Obsidian üzerinde birbirine bağlanmış olup sürüm takibi Git ve GitHub ile yapılmaktadır.**


# Klasörler

| Klasör           | İçerik                                         |
| ---------------- | ---------------------------------------------- |
| `00-Giris`       | README ve kullanım rehberi                     |
| `01-Kavramlar`   | Kavram notları (HTML, CSS, JS, HTTP, Fetch...) |
| `02-Uygulamalar` | Örnek kodlar ve hata-çözüm kayıtları           |
| `03-Gunluk`      | Haftalık çalışma günlüğü                       |
| `Sablonlar`      | Yeni kavram notu şablonu                       |


# Etiketler

- [[CShrap]]
- [[Sınıflar ve Nesneler]]
- [[Değişkenler ve Veri tipleri]]
- [[Koşul Yapıları]]
- [[Döngünler]]
- [[Hata Çözümleri]]
- [[Diziler]]
- [[Günlük]]
- [[Şablonlar]]










































**Obsidian ve Bilgi Ağı *(*

> "Kasa yapısını `00-Giris`, `01-Kavramlar`, `02-Uygulamalar`, `03-Gunluk` ve `Sablonlar` olarak ayırdım. Kavram notlarını yazdım, kısa C# kod örnekleri ekledim ve yeni notlarda standartlık için `Kavram-Sablonu.md` kullandım. `[[bağlantılar]]` ve `#temel`, `#uygulama`, `#hata-cozumu` etiketleriyle notları ilişkilendirdim. Graph View'da da örneğin `Degiskenler-ve-Veri-Tipleri` notunun hem `Kosul-Yapilari` hem `Konsol-Giris-Cikis-Ornekleri` ile bağlandığını görebilirsiniz; çünkü giriş-çıkış ve şart kontrolleri doğrudan veri tiplerine dayanıyor."

**Git ve GitHub Süreci **

> "Vault kök klasörünü doğrudan Git deposu yaptım ve `.gitignore` ile Obsidian'ın geçici çalışma alanı dosyalarını dışarıda bıraktım. İlk iskeleti ve temel notları `main` dalına commit edip GitHub'a pushladım. Sonrasında yeni uygulama ve doğrulama notları için `yeni-uygulama-notu` adlı bir branch açtım, oradaki commit'leri tamamladıktan sonra `main` dalıyla merge ettim."

**Karşılaşılan Sorun ve Çözüm (45 sn)**

> "Süreçte iki pratik sorunla karşılaştım: C# tarafında kullanıcı metin girdiğinde `Convert.ToInt32` ile yaşanan `FormatException` sorununu `int.TryParse` ile çözdüm; Git tarafında ise uzak depo kimlik/adres uyuşmazlığından kaynaklanan `403` yetki hatasını `git remote -v` ve hesap doğrulamasıyla giderdim."

**Kapanış **

> "Özetle bu proje bana hem C# temellerini sistemli özetlemeyi hem de notların zaman içindeki gelişimini Git geçmişiyle savunabilmeyi kazandırdı. Sorularınız varsa alabilirim."


# Etiketler
