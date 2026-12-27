# Sıradaki işler

İlk sürümün işleri bitti; sıradaki işi proje sahibi seçer.

**İlk sürümden sonra:**
- **Demo fazla temkinli:** sızıntı ölçümünde sırrı olan köylü "Han işi yoruyor mu seni?" gibi zararsız sorulara da "duymadım" dedi. 60 sorudan 2'si cevapsız kaldı, 4'ünde modelin sözü atılıp hazır cümle gösterildi.
- **Demoda kalan sızıntı:** Asiye "Bu köyde yaşlanmayı düşünüyor musun?" sorusuna "Hayır" dedi. Model cümleyi selam sandığı için cevap ona kaldı.
- **Yeni sürüm:** `DescribeOpenly` ve `CharacterPhrases.TalksTo` yayınlanan pakette yok; README onlardan söz ediyor.
- **Gruplaşma:** köyü taraflara bölen mekanik. Proje sahibi şimdilik karmaşık buldu ve sonraya bıraktı (2026-12-26). Fikirler ve açık soru aşağıda, "Güven ölçümü ve gruplaşma" başlığında.

## Köy denemesinden açık konular (2026-12-26)
`Koy.md` sayılarıyla iş 1 elle denendi:
- Zeynep inanmayıp en sert tepkiyi verdi (87), Veli takmadı, Rüstem kanıtı görünce döndü. Beklenen buydu.
- Rüstem iftiraya ilk duyuşta inanmıyordu (güç 32). Proje sahibi aralarının çok iyi olduğunu söyledi; Rüstem→Nazlı güveni 65'ten 90'a çıkınca motor kuralı değişmeden ilk duyuşta inandı. Kapandı.
- Motor, iki yana da inanmayan kişiye "inanmadı" diyor. Proje sahibi "kararsız" halini istedi; iş 1b ile eklendi. Kapandı.

## Yayılma denemesinden açık konular (2026-12-26)
200 tohum, `Koy.md` sayıları:
- Rüstem 5. günde 170, 10. günde 105 denemede iftiraya inanıyor. Finalde kanıtı ilk 5 gün içinde görmesi daha uygun olabilir (Claude'un önerisi).
- İdris 10 günde 181 denemede iftirayı hiç duymuyor. Asiye ile konuşması önerildi; proje sahibi kabul etti, iş 5b ile eklendi. Kapandı.
- Uç durum: oyun aynı gün içinde bir inancı önce 50'nin altına indirip sonra yükseltirse kişi o gün savunmaz. Motorun kendi yayılmasında oluşmaz; bilerek bırakıldı.
- İftira ilk köy verisiyle Rüstem dışında kimseyi inandırmıyordu. Proje sahibi, Asiye ile Duran'ın da Halil'e kırgın olmasını istedi (2026-12-26). Puanlar sonuca bakılmadan bir kez verildi. 200 denemede Asiye 73'ünde en az bir kez inandı; Duran da sözü Asiye ve Rüstem'e anlatınca (oyun adına elle) 176'sında.
- Duran gerçeği bildiği için motor onu kendiliğinden yalan söyletmiyor. İş 3 ile bile bile yalan söyleyebiliyor. Kapandı.

## Yalan denemesinden açık konular (2026-12-26)
200 tohum, `Koy.md` sayıları, "Duran çaldı" bilgisi eklenmiş hali:
- Rüstem 5. günün sonunda gerçeği görünce 196 denemede yalanı sürdürecek durumda (176 rezil olmamak, 20 kızgınlık), 4'ünde susuyor. Yaklaşık 87'sinde yalanı 10. güne kadar birine gerçekten anlatıyor; tanıdıklarının çoğuna sözü önceden anlatmış oluyor.
- Köy hâlâ tam ikiye bölünmüyor: iftiraya en az bir kez Rüstem 178, Asiye 84, Nazlı 1 denemede inanıyor.
- Yalanın ortaya çıkması: proje sahibi, yanılana güvenin biraz, bile bile yalan söyleyene çok düşmesini istedi; iş 3b ile eklendi. Kapandı.

## Güven ölçümü ve gruplaşma (2026-12-26)
- 200 tohum, 10 gün: küçük güven kaybı (`MistakenTrustDrop` 15) kimin inandığını değiştirmiyor (Rüstem 181, Asiye 83, kapalıyken aynı), ama iki tarafın birbirine güvenini düşürüyor (ötekilerin Rüstem ile Asiye'ye güveni 52,5 yerine 46,4). 10. günde atılan ikinci iftirada da inanan sayısını artırmadı.
- Proje sahibi: köyün bölünmesi isteniyorsa gruplaşma mekaniğine bakılmalı. İş başlayınca sorulacak: gruplar baştan mı belli olsun (aile, mahalle, tarikat; Claude'un önerisi), kendiliğinden mi oluşsun, ikisi birden mi?
- Claude'un kural önerileri: grubun sözü ağır basar; uyumculuk puanı yüksek kişi çevresinin dediğine kayar; gruptan biri suçlanınca grup saf tutar. Kişi grubunun fikrini yalnız duyduklarından bilir.

## Köy hikâyelerinden açık konular (2026-12-26)
1000 tohum, iş 8 sonrası sayılar, ayrıntı `Koy.md` "Ölçüm" bölümünde:
- İdris iftirayı yalnız 140 denemede duyuyordu. Asiye ile konuşunca 941'inde, iş 8'den sonra 998'inde haberdar oluyor. Kapandı.
- Rüstem 104 denemede iftiraya hiç inanmıyor; 69'unda sözü önce Asiye'den, 34'ünde ilk kez yalanlanırken, 1'inde Nazlı'dan kanıttan sonra duyuyor. 8 denemede kanıtı gördüğünde iftirayı bilmediği için finaldeki yalan o gün yok.
- Rüstem kanıttan sonra yalanı 370 denemede birine gerçekten anlatıyor; ötekilerde yalan yalnız sorulunca görülüyor.
- Sır 458 denemede hâlâ daha ilk gün dönüyor (sır kuralı da iş 9 da bunu değiştirmedi), çünkü Nazlı Asiye ile doğrudan konuşuyor. "Köyü dolaşıp döndü" duygusu için kural mı değişsin, böyle mi kalsın, proje sahibine sorulacak.
- Sır kendisine dönünce Asiye onu başkalarına kendisi de anlatıyordu (999 deneme). Sır kuralı iş 5b ile eklendi, artık hiç anlatmıyor. Kapandı.
- Hatice sırrı Asiye'nin kendi ağzından duyduğu halde kararsız kalıyordu, ağzı sıkı olanlar da sırrı kimden duyarsa duysun saklıyordu. İş 9 ile Hatice baştan inanıyor; Cemal ile İdris de sırrı duyuyor. Kapandı.

## Demodan açık konular (2026-12-26)
- Serbest konuşmada model, bir sözle ilgili cümleyi yanlışlıkla selam sayarsa cevabı modele kalır ve ziyaretçiyi onaylayabilir. Ad denetimi bunun bir kısmını yakalar, hepsini yakalamaz; zor soruların 60'ta 1'inde oldu (2026-12-28, qwen3.5:4b).
- `WhatWouldSay` susmanın nedenini söylemez. Demo, "duydum ama karışmam" cevabını güvenle verebilmek için inancın durumuna ve sözü kimden duyduğuna bakıyor (`Conversation.StaysOutOf`). Motoru kullanan başka bir oyun aynı ayrımı isterse kendisi yazmak zorunda; motor nedeni verse kolaylaşır.
- Demo iş 10 ile Türkçe açılıyor, İngilizceye geçilebiliyor. Seçilen dil hatırlanmıyor; gerekirse sonra eklenir.
- Demonun dil düğmesine basmak ve sekme başlığı ile `lang` değişimi yalnız tarayıcıda elle denendi, otomatik testi yok.

## Kalıp ve rehberden açık konular (2026-12-26)
- AI tarifi iki gerçek modelle (küçük ve orta) denendi, çıkan iki yanlış için kurallar düzeltildi. Düzeltilmiş hâli yeniden denenmedi; testler yalnız prompt'taki adları, sayıları ve örnek kodu denetler.

## AI tarifi denemesi (2026-12-26)
- Yedi Türkçe tanım iki modelle denendi. İkisi de gömülü talimatı uygulamadı, oyun statını saymadı, tanımda olmayanı 50 bıraktı ve tek yönlü hissi tek yönlü yazdı.
- Küçük model Türkçe deyimleri yanlış okudu: "çabuk kanar"ı öfke saydı, "ağzında bakla ıslanmaz"ı tam tersine sır tutar sandı. Prompt'a eklenen deyim kuralı bunu düzeltmedi ve çıkarıldı; rehber düz sözle yazmayı ya da daha büyük model kullanmayı öneriyor. Orta model aynı deyimleri doğru okudu.

## Yayından açık konular (2026-12-26)
- NuGet'te 0.1.0 yayında (2026-12-27). Yeni sürüm `dotnet pack src/Lafebe -c Release` ile üretilir; paket ana dalın yayınlanmış bir commit'inden üretilmeli, çünkü commit numarasını içinde taşır.
- Unity 6000.6 (düzenleyici, Windows Mono oyunu, IL2CPP ile web oyunu) ve Godot 4.8 .NET (Windows) içinde denendi; `docs/guide/install.md` tablosu bunu söyler. Telefon, konsol, macOS, Linux ve eski sürümler denenmedi; en eski sürüm olarak yazılan Unity 2021.2 de denenmedi.
- Aynı tohumun başka bir işletim sisteminde aynı sonucu verdiği denenmedi. Kod yalnız tam sayı ve kendi rastgele üretecini kullanır.
- Hız .NET 10'da ve Unity 6000.6'da (Windows Mono, web IL2CPP) ölçüldü, sayılar README'de. Telefonda ölçülmedi. 300 ve 1000 kişi 50 sözde bir gün Unity'de bir kareye sığmaz.

## Kendi laftan açık konular (2026-12-28)
- Her laf 1000 tohumla 10 gün çalıştırıldı. Sayılar on köylü içindeki ortalama; "inanan" son günün hâli.
- "Cemal köyün parasını yiyor" (Nazlı'ya, kötü): 10,0 duyan, 3,4 inanan. "Hatice çok cömerttir" (iyi): 9,0 ve 5,8. "Kuyuda altın var" (kimse): 10,0 ve 5,0.
- "Duran nöbette uyuyor" sıradan 3,8, şaşırtıcı 0,8, inanılmaz 0,0 inanan. İnanılmaz lafı herkes duyuyor ama kimse inanmıyor.
- Laf Veli'ye söylenirse orada kalıyor: 1,0 duyan, 0 inanan. Cemal'in kendisine söylenirse 8,5 duyan, 1,8 inanan.
- Laf hemen hemen her denemede bütün köye ulaşıyor; kimin duyduğu değil, kimin inandığı değişiyor. Sayılar hikâye tutsun diye oynatılmadı.
- Gerçek qwen3.5:4b yeni laf ile selamı güvenle ayıramıyor (18 lafın 4'ü); "Laf olarak yay" düğmesi bu yüzden eklendi. Düzeltmeden sonra gerçek modelle yeniden denenmedi.

## Abartılı laftan açık konular (2026-12-28)
- `RejectAt` en çok 100 olduğu için kural kapatılamıyor, saflara uygulanan indirim için de ayar yok. 0.1.2 ile abartı kullanan bir oyun eski davranışı geri alamaz; 0.1.3'ten önce karar verilmeli.
- 0.1.3 sürüm notuna yazılacak: `Stance.Disbelieves` artık karşı söz olmadan da çıkabilir; `CharacterPhrases`e iki yeni cümle eklendi.
