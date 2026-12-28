# Köy (taslak)

Claude yazdı (proje sahibinin isteği, 2026-12-26). Sayılar başlangıç tahminidir; hikâye denenince değişebilir. Puanlar 0-100.

## Kişiler

| Kişi | Kim? | Şüphecilik | İnatçılık | Öfke | Boşboğazlık | Gurur | Dürüstlük |
|---|---|---|---|---|---|---|---|
| Halil | Fırıncı, iftiraya uğrayan | 40 | 40 | 35 | 30 | 45 | 75 |
| Zeynep | Halil'in kardeşi, onu savunur | 60 | 80 | 85 | 50 | 60 | 65 |
| Rüstem | Değirmenci, Halil'e alacağı yüzünden kırgın, Nazlı'ya çok güvenir | 25 | 65 | 60 | 70 | 90 | 30 |
| Nazlı | Köyün dedikoducusu | 20 | 20 | 30 | 95 | 40 | 30 |
| Cemal | Muhtar, kanıt ister; Halil'i sevmez ama dürüsttür | 85 | 50 | 25 | 20 | 65 | 85 |
| Duran | Gece bekçisi, **gerçek hırsız**; Halil onu nöbette uyurken yakalayıp muhtara söylediği için ona kızgın | 50 | 50 | 40 | 35 | 50 | 15 |
| Asiye | Hancı, herkesle konuşur; Halil hana bayat ekmek sattığı için ona kızgın | 45 | 35 | 30 | 75 | 35 | 55 |
| İdris | Demirci, Halil'in eski dostu | 65 | 70 | 55 | 25 | 50 | 80 |
| Veli | Çoban, köy işlerini pek takmaz | 50 | 30 | 10 | 15 | 15 | 60 |
| Hatice | Yaşlı ebe, sözüne güvenilir | 70 | 45 | 15 | 40 | 20 | 90 |

## İlişkiler

Yalnız bu kişiler birbiriyle düzenli konuşur. "A→B", A'nın B'ye güvenidir.

| A | B | A→B | B→A |
|---|---|---|---|
| Nazlı | Rüstem | 60 | 90 |
| Nazlı | Asiye | 65 | 50 |
| Nazlı | Zeynep | 50 | 20 |
| Nazlı | Hatice | 80 | 35 |
| Rüstem | Halil | 15 | 35 |
| Rüstem | Asiye | 55 | 55 |
| Rüstem | Duran | 60 | 55 |
| Halil | Zeynep | 95 | 95 |
| Halil | İdris | 80 | 85 |
| Zeynep | İdris | 70 | 70 |
| Zeynep | Hatice | 80 | 70 |
| Asiye | Cemal | 65 | 50 |
| Asiye | Veli | 60 | 60 |
| Asiye | Duran | 50 | 50 |
| Asiye | İdris | 60 | 55 |
| Cemal | Hatice | 85 | 75 |
| Cemal | İdris | 65 | 65 |
| Veli | Hatice | 75 | 65 |

## Hikâye 1: iftira
Köyün ortak ambarından ekmek eksiliyor. Hırsız gece bekçisi Duran'dır, bunu yalnız kendisi bilir.

1. Oyuncu Nazlı'ya "ekmeği Halil çalıyor" der.
2. Söz Rüstem ile Asiye üzerinden yayılır. Rüstem Halil'e kırgın olduğu ve Nazlı'ya çok güvendiği için hemen inanır (proje sahibi, 2026-12-26).
3. Zeynep ile İdris inanmaz, Halil'i savunur. Veli takmaz. Cemal kanıt bekler.
4. Rüstem, Duran'ı ambardan çuval çıkarırken gözüyle görür. Halil'in masum olduğunu artık bilir. Motorda bu, Rüstem'e 5. günün sonunda "ekmeği Duran çalıyor" kanıtının gösterilmesidir; bu bilgi "ekmeği Halil çalıyor" ile çelişir.
5. Gururu yüksek olduğu ve sözü yaydığı için "hırsız Halil" demeyi sürdürür.

Gerçeği kendi gözüyle bilenler: Halil (çalmadığını bilir), Duran (kendisi çalıyor). İkisi başlangıçta kanıt görmüş sayılır.
Başlangıç inançları ("Halil dürüsttür"): Zeynep 95, İdris 80, Hatice 65, Cemal 55, Veli 50, Nazlı 45, Asiye 30, Rüstem 20.
Halil'e sevgi (50 nötr): Zeynep 100, İdris 85, Hatice 65, Veli 50, Nazlı 45, Asiye 25, Cemal 25, Duran 10, Rüstem 10.
Konunun önemi: Halil 100, Zeynep 95, Duran 90, Rüstem 75, İdris 70, Cemal 70, Asiye 65, Nazlı 60, Hatice 50, Veli 10.

## Hikâye 2: sır
Asiye hanı satıp köyden gitmeyi düşünüyor. Bunu yalnız Hatice'ye söylemiştir. Oyuncu sırrı Nazlı'ya "kimseye söyleme" diyerek anlatır. Çoğu denemede sır üç gün içinde Asiye'ye geri döner. Motor yabancının bu ricasını hesaba katmaz: Nazlı sırrı Asiye'den duymadığı için onu sıradan dedikodu sayar.

Motora girişi (Claude'un ilk tahmini, sonuca bakılmadan verildi): Asiye sırrı kendi bilir (kanıt), Hatice onu 0. günde Asiye'den duymuştur, oyuncu Nazlı'ya 0. günde söyler. Bilgi iyi ya da kötü sayılmaz, bu yüzden kimse hakkında değildir. Çelişen bilgi yoktur.
Konunun önemi: Asiye 100, Hatice 70, Nazlı 60, Rüstem 50, Zeynep 50, Cemal 50, Duran 50, Halil 50, İdris 40, Veli 10.
Bilgi, sahibi Asiye olan bir sır olarak bildirilir: Asiye onu yaymaz. Sırrı Asiye'den duyan Hatice'nin boşboğazlığı 60'ın altında olduğu için o da saklar. Başkasından duyanlar için sır dedikodudur; onu sıradan söz gibi anlatırlar.
Sırrın inandırıcılığı: 60. Sonuca bakılmadan verildi (2026-12-26).

## Sınama
Adım 2-5 senaryoya elle yazılmaz, motorun kurallarından çıkmalıdır. Çıkmıyorsa önce kural sorgulanır; sayılar yalnız hikâyeyi tutturmak için eğilip bükülmez.

## Ölçüm (2026-12-28, laflar sönüyor, varsayılan 3/20)
İki hikâye 1000 tohumla (0-999) 10'ar gün oynandı. Sayılar kaç denemede olduğunu gösterir. Kod `samples/Lafebe.Village`, testler `SlanderStoryTests.cs` ve `SecretStoryTests.cs`. Sönmeden önceki sayılar bu dosyanın eski sürümündedir.

**İftira**

| Beklenti | Sonuç |
|---|---|
| Rüstem inanır | 786'sında birinin sözüyle inandı. İlk kez Nazlı'dan duyduğu 725 denemenin hepsinde hemen inandı. İlk Asiye'den duyduğu 146 denemenin 144'ünde önce kararsız kaldı. 30'unda suçlamayı hiç duymadı. |
| Zeynep inanmaz, savunur | 929'unda haberdar oldu. Hiç inanmadı, her seferinde savunacak durumdaydı; 811'inde sonradan birine "Halil dürüst" dedi. |
| İdris inanmaz, savunur | 916'sında haberdar oldu: 471'inde ilk kez gerçek diye anlatıldı, 445'inde ilk kez yalanlanırken duydu. Hiç inanmadı, her seferinde savunacak durumdaydı; 481'inde sonradan birine "Halil dürüst" dedi. |
| Veli takmaz | 802'sinde haberdar oldu, hiçbirinde takmadı ve kimseye anlatmadı. |
| Cemal hemen inanmaz | 828'inde haberdar oldu, 10 gün içinde hiç inanmadı. |
| Rüstem kanıttan sonra yalanı sürdürür | 5. günün sonunda 937'sinde yalanı söyleyecek durumdaydı (823 rezil olmamak, 114 kızgınlık). Kalan 63'ünde iftiradan henüz haberi yoktu ve sustu. Yalanı kanıttan sonra 576 denemede birine gerçekten anlattı. |

İftiraya Asiye 329, Nazlı 4 denemede en az bir kez inandı; Rüstem dışında başka inanan olmadı. Duran'ın hırsız olduğunu hiçbir denemede kimse kimseye söylemedi.
29 denemede Rüstem kanıttan önce de yalan söyledi: Halil'in dürüst olduğuna birinin sözüyle inanmıştı ama ona kızgındı ya da sözü yaymıştı.
Halil suçlandığını 915 denemede öğrendi, hep Rüstem'den. "Halil dürüst" sözü kimseye suçlamadan önce ulaşmadı ve Halil'e hiç söylenmedi.
10. günün sonunda köyden ortalama 9,2 kişi iftirayı biliyordu; 533 denemede on kişinin hepsi, 24'ünde 5 ya da daha az kişi.

**Sır**

Sır 870 denemede Asiye'ye döndü; 802'sinde üç gün içinde.

| Döndüğü gün | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Deneme | 458 | 237 | 107 | 43 | 14 | 5 | 2 | 3 | 1 | 0 |

Asiye'ye ilk getiren: Nazlı 699, Rüstem 149, Duran 12, İdris 9, Cemal 1.
En az bir kez yayanlar: Nazlı 993, Rüstem 724, Zeynep 655, Halil 307, İdris 204, Duran 133, Cemal 29 denemede. Hatice sırrı Asiye'den duyduğu için hiç anlatmadı. Veli yalnız Asiye ve Hatice ile konuştuğu için sırrı hiç duymadı.
Asiye dışındaki 9 kişiden sırrı duyanlar (Hatice ile Nazlı baştan sayılır): 3. günün sonunda ortalama 4,6, 10. günün sonunda ortalama 5,2; 25 denemede ulaşabileceği 8 kişinin hepsi duydu. Sır Asiye'ye döndüğü gün ortalama 3,7 kişi duymuştu.
10. günün sonunda Hatice 1000, Rüstem 783, İdris 448, Halil 348, Zeynep 119, Nazlı 25 denemede inanıyordu. Duran ile Cemal sırrı duyduklarında hep kararsız kaldı.
