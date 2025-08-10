# Dizi Listesi Uygulaması - Patikaflix

Bu konsol uygulaması, kullanıcıdan dizi bilgileri alarak bir liste oluşturur ve ardından bu dizileri filtreleyip sıralayarak ekrana yazdırır.

---

## Özellikler

- Kullanıcıdan dizi adı, yapım yılı, türü, yayın yılı, yönetmeni ve platform bilgilerini alma  
- Girilen dizileri bir listeye kaydetme  
- Türü "Komedi" olan dizileri seçip sadece belirli bilgileri içeren yeni bir liste oluşturma  
- Komedi dizilerini dizi adına ve yönetmene göre sıralayarak ekrana yazdırma  

---

## Kullanılan Teknolojiler

- C#  
- LINQ  
- Konsol uygulaması  

---

## Kullanım

1. Program çalıştırıldığında kullanıcıdan dizi bilgileri istenir.  
2. İstenilen bilgileri girip yeni dizi eklemek isteyip istemediğiniz sorulur.  
3. Tüm diziler liste halinde gösterilir.  
4. Daha sonra sadece komedi türündeki diziler filtrelenir ve ekrana yazdırılır.  
5. Komedi dizileri dizi adına ve yönetmene göre sıralanarak tekrar ekrana yazdırılır.  

---

## Sınıflar

- **Diziler**: Dizi ile ilgili tüm detayları tutar (Ad, Yapım Yılı, Tür, Yayın Yılı, Yönetmen, Platform)  
- **KomediDiziler**: Sadece `DiziAdi`, `Turu` ve `Yonetmen` bilgilerini içeren daha sade bir yapı  
