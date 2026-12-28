# Kapsam ve kararlar

## Proje sahibinin kararları (2026-12-26)
- Duymak, inanmak ve söylemek üç ayrı katmandır.
- Duyan kişi inanabilir, inanmayabilir ya da takmayabilir. İnanmayan kişi de dedikoduyu yayabilir.
- Tepkiyi eski inancı, haberi kimden duyduğu ve konunun ona ne kadar dokunduğu belirler. Tepkinin şiddeti de değişir.
- İnanç normalde yavaş yavaş erir. Kişi gözüyle kanıt görürse bir anda kırılır. İknanın tek yolu yoktur.
- Motor dedikoduyu kendi yayar. Oyun da "şu kişi buna anlattı" diyebilir.
- Dedikoduyu kendisi yayan kişi gerçeği görünce kişiliğine göre yalanı sürdürür, gerçeği açıklar ya da susar.
- Eğilimler ileride oyunun statlarından hesaplanır; ilk sürümde elle girilir.
- Dil C#.
- İlişkiler sayı olarak tutulur. "Rüstem, Nazlı'nın yakın dostu" gibi sözler sayılardan üretilir, ayrıca girilmez.
- Lafı duyup ne inanan ne reddeden kişi "kararsız" sayılır.
- Kişinin, hakkında konuşulan kişiyi sevip sevmediği de önemlidir. Halil'den nefret eden biri iftiraya inanmaya daha yakındır ve onu savunmaz; seven savunur; dürüst biri sevmese de savunur.
- Her sözün bir abartı katsayısı vardır; yalan ya da gerçek olması fark etmez. "Rüstem göğe yükseldi" gibi çok abartılı söze inanmak zordur.
- İnanç ilişkiyi değiştirir: "Rüstem hırsız" sözüne inanan kişinin Rüstem'le ilişkisi düşer.
- Çıkarı olan ve dürüstlüğü düşük olan kişi bile bile yalan söyleyebilir: kendini korumak için ya da kızgınlıktan.
- Bir sözün yanlış olduğunu öğrenen kişinin, onu kendisine anlatana güveni düşer: anlatan yanıldıysa biraz, bile bile söylediği anlaşılırsa çok.
- Modele verilecek karakter metni İngilizcedir; çeviri sonra eklenir.
- Sırrın sahibi onu yaymaz. Sırrı sahibinden duyan, ağzı sıkıysa saklar; boşboğaz dayanamaz. Başkasından duyan için sır artık dedikodudur ve sıradan söz gibi yayılır (iş 5b'deki "ağzı sıkı herkes saklar" kuralının yerine geçti).
- Her sözün inandırıcılığı vardır; sıradan söze kolay inanılır, ağır suçlama güven ya da kanıt ister. Kendi sırrını anlatan kişiye inanılır; çok güvenilmiyorsa şüphe kalabilir.
- Köyde İdris ile Asiye de konuşur.
- Kimseye kendisi hakkındaki iyi söz haber diye götürülmez (Halil'e "Halil dürüst" denmez). Birini savunan kişi, suçlamayı da haber verir.
- Suçlamayı duymuş ama kararsız olan kişi "yalan" diyemez. Bu yüzden iyi sözü, suçlamadan haberi olmayan birine kendiliğinden götürmez; götürseydi dinleyen neden söylendiğini anlamazdı. Suçlamadan kimsenin haberi yoksa iyi söz tek başına yayılır.
- Motor hiçbir oyunun statlarını bilmez, 0-100 ister. Geliştiriciye kişilik ve ilişki kalıpları, stat çevirici ve karakter tanımını yapay zekâya puanlatan hazır bir prompt verilir. Projeyi kendi oyununa ekleyecek kişinin okuyacağı metin İngilizcedir.
- Motorun durumu kaydedilip geri yüklenebilir; yayından önce eklenir.
- Projenin adı **Lafebe**'dir. GitHub'da açık kaynak olarak yayınlanır. Lisans MIT (seçimi Claude'a bıraktı); depo tek commit'lik temiz geçmişle açılır, eski geçmiş yerelde kalır.
- Demo sayfasının yazıları Türkçedir; modele verilecek metin İngilizce kalır (2026-12-26, önceki "sayfa İngilizcedir" kararının yerine geçti). Görünüşünü Claude belirler. İlk sürümde yalnız hazır iki hikâye izlenir; oyuncunun istediğine laf fısıldaması ikinci adımdır.

## İlk sürüm
- 10-12 kişilik tek köy, elle yazılmış birkaç bilgi.
- Ana hikâye iftira: oyuncu "ekmeği fırıncı çalıyor" der, köy ikiye bölünür. Final: değirmenci gerçeği bilerek iftirayı sürdürür.
- İkinci hikâye sır: "kimseye söyleme" denen sır üç günde yayılır.
- Karaktere tıklayınca modele verilecek metin görünür.
- **Yok:** çarpıtma, gerçek sohbet, oyun motoru eklentisi, stat hesabı (motor oyunun statından kişilik çıkarmaz; iş 11 yalnız aralık çevirir).

## Öneriler (Claude; proje sahibi onaylamadı, kolay değişecek biçimde yazılsın)
- Altı eğilim, 0-100: şüphecilik, inatçılık, öfke, boşboğazlık, gurur, dürüstlük.
- İnanç gücü kişi ve bilgi başına, güven iki kişi arasında, önem kişi ve konu başına tutulur.
- Her duyumun kimden ve ne zaman geldiği saklanır.
- Aynı kişinin aynı sözü tekrarlaması inancı yeniden etkilemez.
- Yalan eşikleri: dürüstlük 40'ın altında, gurur 70 ve üstü, sevgi 25 ve altı. Birden çok çıkar varsa neden şu sırayla seçilir: suçunu gizlemek, rezil olmamak, kızgınlık. Çıkarı olan yalancı, sevse de savunmaz.
- Kişi bir sözü en az bir kişiye anlattıysa onu yaymış sayılır; kaç kişiye anlattığı fark etmez.
- "Ne derdi" sorusu kişinin o an bildiğiyle cevaplanır, bugün duydukları da sayılır; boşboğazlığa ve kime söyleyeceğine bakılmaz.
- Kişi yalan söylemeye günün başında bildiğiyle karar verir. O gün sözle ikna olduğu gerçek yalana yol açmaz; eski sözünü de artık inanmadığı için söylemez, o gün susar, ertesi gün yalana başlayabilir.
- Yalan söyleyen kişi, yalanıyla çelişen sözleri anlatmaz; karşı söz sorulunca da yalanını söyler. Birbiriyle çelişen iki yalandan ilk öğrendiğini seçer.
- Kendisi hakkındaki sözde yalan çıkarı aranmaz; kişi inanmıyorsa kendini savunur. İstisna: suçlama kendi yalanıyla çelişiyorsa kendini savunmak yerine o yalanı söyler, yani suçu başkasına atar.
- Demo Blazor WebAssembly ve basit graph.
- Hangi bilgilerin birbiriyle çeliştiğini oyun tek tek bildirir; aynı konudaki her bilgi çelişkili sayılmaz.
- Sözün etkisi önce çelişen eski inancı eritir, artarsa yeni inancı güçlendirir. Tek duyum eski inançtan en çok 30 puan götürür.
- Gözüyle kanıt gören kişiyi, o kanıtla çelişen sözler artık etkilemez; yalnız yeni bir kanıt değiştirir.
- Kanıtla çelişen bir şeye gerçekten inanan (güç 50 ve üstü) ve inatçılığı 70 ve üstü olan kişi kanıt görünce boşlukta kalır, aynı kanıtı ikinci kez görünce yeni gerçeği kabul eder. Diğer herkes kanıta hemen inanır. Dedikoduyu yayıp yaymadığına bakılmaz; yaymış olmak inandığını değil, söylediğini etkiler.
- Takmadığı için geçiştirilen söz, konu sonradan önem kazanırsa aynı kişiden yeniden duyulunca etki eder.
- Anlatan kişinin bilgiyi bilip bilmediği denetlenmez ve anlatmak onun halini değiştirmez.
- Aynı kişinin tekrarı duyum listesine eklenmez; ilk duyumun günü kalır.
- Sevgi, sözün etkisini en çok yüzde 60 artırır ya da azaltır; tek duyumun eski inancı eritme sınırı (30 puan) değişmez.
- Sevgisi 60 ve üstü olan ya da dürüstlüğü 70 ve üstü olan savunur. Savunma yalnız kötü söze karşıdır; iyi söze inanmamak savunma sayılmaz.
- Kişi kendi hakkındaki sözde kendini tam seviyor (100) sayılır: kötü söze zor inanır, inanmıyorsa kendini savunur. Oyun bu sayıyı değiştirebilir.
- Bütün motor ayarları 0-100 arasındadır; dışındaki değer verildiği anda hatayla reddedilir.
- Kimin kiminle konuştuğunu oyun ayrıca bildirir (iki yönlü); güven ya da sevgi girmek tek başına konuşma ilişkisi kurmaz.
- Bir sözün bir tanıdığa o gün anlatılma olasılığı boşboğazlığın yarısıdır (boşboğazlık 100 ise yüzde 50, 1 ise yüzde yarım).
- Herkes günün başında bildiğiyle konuşur; gün içinde duyduğu ertesi güne kalır. Karşı bilgiyi zaten bilen ya da ona inanan kişi, biri o gün aynısını söylese de onunla savunur.
- O günkü konuşmaların sırası tohumla karışır; köye önce eklenen kişi üstünlük kazanmaz.
- Yalnız duyulmuş söz yayılır. Baştan beri inanılan ya da gözle görülen bilgi, savunma dışında kendiliğinden anlatılmaz.
- Konuyu takmayan kişi, söze inansa bile onu yaymaz.
- Savunan kişi birden çok karşı söze inanıyorsa en güçlü inandığını anlatır.
- Söz, duyulduğu kişiye aynı gün içinde de geri anlatılmaz; kimse kendi hakkındaki kötü sözü yaymaz.
- Abartı, sözün etkisini kendi yüzdesi kadar azaltır; söylenmezse 0 sayılır. (2026-12-28'de değişti, bölüm 22:) etkisi saf kişide yarıya iner; 100 olan söze sözle yalnız çok saf biri inanabilir.
- Abartı tepkinin şiddetini değiştirmez. Anlatma olasılığını da değiştirmez; yalnız karşı bilgiye inanan kişi abartılı söze daha zor kandığı için söz dolaylı olarak daha az kişiye ulaşabilir.
- Kötü söze inanınca sevgi ve güven aynı miktarda düşer: önem 100 iken 60, önemle orantılı. Tersine inanınca gerçekten kaybedilenin yüzde 67'si döner ve güncel sayının üstüne eklenir.
- Her sözün kaybı ayrı tutulur; bir sözün çürümesi yalnız onun kaybını geri getirir.
- Aynı kişi hakkında bir kötü sözden, onunla çelişen başka bir kötü söze geçmek aklama sayılmaz: ilişki ne düzelir ne yeniden düşer, ilk kayıp yeni söze geçer ve o söz çürüyünce bir kez geri gelir.
- Kararsızlığa düşüp aynı söze yeniden inanan kişinin ilişkisi ikinci kez düşmez, çünkü ilk kayıp hâlâ sürüyordur.
- Oyunun `SetBelief` ile verdiği inanç ilişkiyi değiştirmez; önceki kayıp, karşı bilgi bir duyum ya da kanıtla doğrulanınca döner.
- Konuyu takmayan kişi kanıt görüp inansa bile ilişkisi düşmez.
- Sözün tersine inanmaya başlayan kişinin, o sözü ona anlatana güveni önem 100 iken 15 düşer; yalan anlaşılırsa toplam 60. Giden güven, kişi sonradan yeniden fikir değiştirse de kendiliğinden geri gelmez.
- Anlatanın suçlu olduğuna zaten inanan kişi, sözü duyunca da buna inanmayı sürdürüyorsa yalanı o anda anlar ve küçük düşüş yerine büyük düşüş olur.
- Oyunun `SetBelief` ile verdiği inanç, sözü önceden anlatmış olanları yargılatmaz; güveni yalnız bundan sonra anlatan kaybeder. Suçlu olduğu `SetBelief` ile bilinen kişinin eski sözünü tekrarlaması da yalanını ortaya çıkarmaz; suçunu doğrulayan yeni bir duyum ya da kanıt çıkarır. Konuyu takmazken görülen kanıt için de aynısı geçerlidir.
- Kendi suçunu inkâr etmek de ("Duran çalmadı" diyen Duran) aynı yoldan yalan sayılır.
- Oyunun `ExposeLie` ile bildirdiği yalan yalnız güveni düşürür, kişinin o söze inancını değiştirmez; onun için kanıt gösterilir.
- Karakter metni: kişinin tanımı yalnız kendi metninde görünür; başkalarının metninde yalnız adı geçer, çünkü tanımda sır olabilir ("gerçek hırsız" gibi).
- Oyun bir kişiye ad ya da bilgiye cümle vermediyse ve o metinde geçmesi gerekiyorsa motor hata verir; kimliği ya da boş bir yeri sessizce yazmaz. Tanım verilmeyebilir.
- Sayılar beş dereceye ayrılır: 20'nin altı çok düşük, 40'ın altı düşük, 60'ın altı orta, 80'in altı yüksek, 80 ve üstü çok yüksek. Orta kişilik özellikleri metne yazılmaz. Güveni çok yüksek olup sevgisi düşük olmayan kişi "yakın dost" sayılır.
- Kendisine kimsenin söz etmediği bir bilgide kişi susacaksa, yalnız gizleyecek bir şeyi varsa (kendi suçu, yalanıyla çelişen gerçek ya da kendi sırrı) "konudan kaçınır" yazılır; yoksa yalnız kimsenin ona bundan söz etmediği yazılır.
- Metinde "şu kişi sana yalan söyledi" iki durumda yazılır. Yalanı oyun `ExposeLie` ile bildirdiyse, kişi söze inansa da konuyu takmasa da yazılır. Kişi bunu kendi çıkardıysa, yalnız anlatanın suçlu olduğuna hâlâ inanıyorsa yazılır; bu inanç çürürse cümle çıkar ama giden güven geri gelmez.
- Oyunun yalnız `SetBelief` ile 0 verdiği, kişinin hiç duymadığı ve inanmadığı söz metne girmez; sonradan 0'a inen eski inanç kalır.
- Sır, yalan ve savunma çakışınca kişi sakladığı sırrı hiçbir yoldan ağzına almaz: sorulunca susar, onu yalanlamaz, savunurken ya da yalan söylerken kullanmaz. Söyleyebileceği başka bir karşı söz varsa onunla savunur; kendi sırrını korumak için başka bir konuda yalan söyleyebilir.
- Bir sırrın tek sahibi olur; oyun `SetSecret`'i yeniden çağırırsa sahip değişir.
- Sırrı sahibinden duymayan kişinin metninde sırrın sahibi, yalnız başka bir nedenle geçer (konuşuyorlarsa ya da söz onun hakkındaysa). Böylece metin bunun bir sır olduğunu sezdirmez.
- İnandırıcılık şüpheciliği azaltır: 0'da şüphecilik tam işler, 100'de hiç işlemez ve yalnız güven kalır. Bu yüzden güveni 50'nin altında olan kişi, sevgi de etkilemiyorsa, en inandırıcı söze bile tek duyumda inanmaz.
- Kendi sırrını anlatan sahibin sözü 100 inandırıcı sayılır. Dinleyenin onu sevmesi kötü bir itirafı zor inanılır yapmaz. Abartı puanı ve dinleyenin karşı yöndeki eski inancı yine zorlaştırır.
- Sahibini öven söz sır olarak bildirilse bile ilk ağız sayılmaz.
- Sırrı gözüyle gören ya da oyunun `SetBelief` ile bildirdiği kişi, onu sahibinden duymadıysa saklama borcu altında değildir.
- Köyde adlar karakter metninde Türkçe harfsiz yazılır (Rustem, Nazli, Idris). Oyuncunun adı "the stranger" olarak geçer.
- Köylülerin tanımına, hikâye içinde değişebilecek bilgi (kime ne kadar güvendiği) ve kişinin henüz bilmeyebileceği bilgi (Halil'in iftiraya uğraması) yazılmaz.
- Demonun sayfa adı iki dilde de "Lafebe"dir.
- Seçilen dil hatırlanmaz; sayfa her açılışta Türkçe başlar.
- Türkçe sayfada köylünün o anki hali şimdiki zamanla ("inanmıyor"), söze verdiği tepki geçmiş zamanla ("inanmadı") yazılır.
- Adların ekleri kuralla üretilmez, elle yazılır; çünkü "Cemal'e" gibi adlar ses kuralına uymaz.
- Demo 954 numaralı tohumla açılır, çünkü bu denemede Rüstem ilk gün iftiraya inanır, Zeynep 3. gün Halil'i savunur, Rüstem 5. gün kanıtı görür ve ertesi gün Asiye'ye yalan söyler; sır da 2. gün Asiye'ye döner. Laflar sönmeden önce açılış 693'tü, varsayılan 2/20 iken 482. "Yeni deneme" bir sonraki tohuma geçer.
- Demo, iftirada Rüstem, sırda Nazlı seçili olarak açılır.
- Demoda iftiraya karşı söylenen "Halil dürüst" sözü ayrı bir kesik çizgiyle gösterilir; sıcak renk yalnız iftiranın ya da sırrın kendisi içindir.
- Fısıltı tek tıklamayla söylenir, ayrıca onay sorulmaz ve geri alınmaz; yanlışlıkta "Restart" kullanılır. Bölüm Nazlı seçili açılır.
- Aynı kişiye aynı sözü yeniden fısıldamak o günün hakkını kullanır ama kişiyi etkilemez; sayfa bunu söyler.
- İzlenen cümleyle çelişmeyen sözler ("Halil dürüst" izlenirken "Duran çalıyor" gibi) graph'ta çizilmez, yalnız günün olaylarında görünür.
- Bir karşı söz birden çok suçlamayı yalanlıyorsa kişi yalnız birini, ilk öğrendiğini anar.
- Birini savunacak kadar sevmeyen ya da dürüst olmayan kişi de duyduğu iyi sözü anlatırken suçlamaya "yalan" diyorsa, suçlama sorulunca susmaz ve aynı sözle cevap verir. `WouldDefend` bu kişi için yine hayır der.
- Suçlamayı reddederek anan kişi sonradan ona inanırsa ya da yalan söylemeye başlarsa aynı sözü aynı kişiye gerçek diye anlatabilir. Dinleyen ise sözü ona geri götürmez.
- Reddedilerek anılan suçlama da duyumlar listesinde durur ve `Denied` ile ayırt edilir.
- Demo, savunmayı olaylarda da "Sorulsa ne der?" bölümünde de tek alıntıda gösterir: "Halil'e hırsız diyorlar, yalan. Halil dürüst adamdır."
- Metin İngilizcedir. Başka dil için `CharacterPhrases` sınıfındaki cümleler değiştirilir.
- Kişilik kalıpları özelliği 75'e ya da 25'e koyar; bu sayılar motorun ilgili eşiklerini geçer (ör. "gururlu" 70 eşiğini). "Çok gururlu" için ayrı kalıp yoktur, sayı elle verilir.
- Birbirinin zıddı iki kişilik kalıbı (gururlu ile alçakgönüllü) birlikte verilirse hata olur; ortalama alınmaz.
- İlişki kalıpları güven/sevgi: aile 75/90, yakın dost 85/80, dost 70/70, tanıdık 50/50, rakip 30/30, düşman 10/10.
- Stat çevirici en yakın tam sayıya yuvarlar, yarım yukarı çıkar.
- AI tarifi özelliklerde yalnız 10, 25, 50, 75 ve 90 kullandırır; ara sayılar küçük modelde rastgele olur.
- AI tarifi kimin kiminle konuştuğunu yazmaz, tanımı olmayan kişiyi yalnız yorumda anar.
- Kayıt JSON değil, satır satır okunan kendi biçimidir (`person "tom" 25 …`); yalnız ASCII karakter içerir, Türkçe harf ve emoji `\u0131` gibi yazılır.
- Geçerli bir sayının elle başka bir geçerli sayıya çevrilmesi fark edilmez; kayda sağlama toplamı konmadı. Hile ya da sessiz bozulma önemliyse sonradan eklenebilir.
- Motorun ayarları kayıttan gelir; oyun yeni sürümde ayarı değiştirirse eski kayıtlar eski sayılarla sürer.
- Motor bugünün gününü geri vermez; oyun günü kendi kaydında tutar.
- Üst üste biriken ilişki kaybı 10000'de durur. Yüzde 1'lik toparlanma bile o noktada 100 puanın hepsini geri verdiği için davranış değişmez; yalnız sayı taşması önlenir.
- Paket sürümü 0.1.1, yazar alanı "mircin"dir; 0.1.0 NuGet'te 2026-12-27'de yayınlandı; 0.1.1 yalnız README'yi yeniler, motor aynıdır.
- README, adın anlamını Türkçe "laf ebesi" sözüyle açıklar.
- Unity paketi en az 2021.2 ister, çünkü .NET Standard 2.1 desteği o sürümde başlar.
- Unity ve NuGet sürüm numarası aynıdır; bir test eşitliği denetler.
- Yapay zekâsız konuşmada her hikâyenin iki sorusu vardır: iftira ve fısıltıda "kim alıyor" ile "Halil için ne diyorlar", sırda "han için bir şey duydun mu" ile "Asiye için ne diyorlar".
- Umursamayan köylü (Veli) neyi duyduysa duysun saklamaz, "karışmam" der. Sözü sırrın sahibinden duyduysa o da "duymadım" der.
- Sessizliğin nedeni sır ya da suç olabiliyorsa cevap hep "duymadım" olur; saklayacak bir şeyi olmayıp duymuş köylü "duymadım" demez. Kanıtı gören ama kimseden duymamış köylü de bu cevabı verir, çünkü motor onu susturuyor.
- Köylü bir soruda iki ayrı söz söyleyebilecekse en çok inandığını söyler; yalan söyleyecekse yalanını söyler. "Kim alıyor" sorusunda söyleyecek bir suçlaması varsa, daha az inansa da "Halil dürüst" savunmasından önce o gelir.
- "Duymadım" cümleleri han sahibinin ağzında da doğal duracak biçimde yazılır; kimseye özel cümle konmaz, çünkü o cümle sırrı ele verir.
- Sorulan soru başka köylüye ya da güne geçince seçili kalır, cevap yenilenir; hikâye değişince silinir.
- Açık metin (`DescribeOpenly`) dürüstlüğü, başkaları hakkındaki duyguları ve sözün kimden duyulduğunu yazmaz. Rüstem kanıttan sonra Duran'dan nefret eder; bu metne girse yalanı belli olurdu. Oyunun verdiği tanım kullanılmaz, sırsız tanım ayrıca istenir.
- Serbest konuşmada köylü önceki cümleyi hatırlamaz, sayfada yalnız son cümle ve cevabı görünür. Köylü, gün, hikâye ya da dil değişince konuşma silinir.
- Söz onaylanınca köylünün tepkisi hazır cümleyle gösterilir ("Nazlı emin olamadı"), model çağrılmaz.
- Soru biçimindeki cümle (soru işareti ya da mi/mı) model "söylüyor" dese de soru sayılır. İnkârın karşılığı listede yoksa ("Duran çalmıyor") soru sayılır.
- Modelin cevabı hazır cevaptaki adları taşımıyorsa ya da başka ad anıyorsa, başka dilde ya da bozuksa hazır cümle gösterilir. Selam gibi cümlelerde yalnız açık metinde geçen kişiler anılabilir.
- Anahtar, bu bilgisayar dışındaki şifresiz (http) bir adrese gönderilmez. Bir istek en çok 60 saniye beklenir.

## Bitti ölçütleri

### 1. Duyma ve inanma
- Bir bilgi yalnız anlatılan kişiye geçer; başkası duymamış görünür.
- Aynı haberi güvendiğinden duyan, güvenmediğinden duyana göre daha çok etkilenir.
- Aynı haberde şüpheci olan, olmayana göre daha az etkilenir.
- Konu ona dokunmuyorsa kişi takmaz. İnanmamak ile takmamak ayırt edilir.
- Eski inancına ters haberi güçlü inançlı kişi tek duyumda bırakmaz; farklı güvenilir kişilerden duydukça inancı kademeli erir.
- Aynı kişi aynı sözü on kez söyleyince sonuç bir kez söylemesiyle aynıdır.
- Kişi kanıtı gözüyle görünce eski inancı aynı anda kırılır.
- Tepkinin şiddeti, konu önemli ve kişi öfkeliyse yükselir.
- Bir karakterin bildikleri sorulunca başka karakterin bildiği dönmez.
- Aynı olay dizisi iki kez işlenince sonuç birebir aynıdır.

### 1b. Kararsız
- Önemsediği konuda bir söz duyan, ama ne o söze ne de onunla çelişen bir bilgiye inanan kişi kararsızdır.
- Çelişen bir bilgiye inanan kişi "inanmadı" sayılır.
- Kararsız kişi güvenilir yeni bir duyumla inanana ya da inanmayana dönebilir.
- Eski inancını kanıtla yitirip yenisini henüz kabul etmeyen kişi iki bilgi için de kararsızdır.
- Hiç duymamış, takmayan ve kararsız kişi birbirinden ayırt edilir.

### 1c. Sevgi ve dürüstlük
- Bir bilgi bir kişi hakkında olabilir ve o kişi için iyi ya da kötü olduğunu oyun bildirir.
- Hakkında kötü söz söylenen kişiden nefret eden, aynı söze nötr birinden kolay inanır; seven daha zor inanır.
- İyi sözde tersi olur: seven kolay, nefret eden zor inanır.
- Sevgi nötrse ya da bilgi kimse hakkında değilse sonuç, sevgi hiç yokmuş gibi çıkar.
- Sevgi (hakkında konuşulana) ve güven (söyleyene) birbirini değiştirmez.
- Sevgi, gözle görülen kanıtın sonucunu değiştirmez.
- İnanmayan kişi savunur mu sorusunun cevabı motordan alınabilir: hakkında konuşulanı seven savunur; sevmese de dürüst olan savunur; sevmeyen ve dürüst olmayan savunmaz.
- İnanan, kararsız, takmayan ve duymamış kişi savunmaz.

### 2. Yayılma
Proje sahibinin kararı: oyun günü ilerletir, söz ilişkiler ve boşboğazlıkla kendi yayılır; savunan kişi karşı sözü yayar. Aşağıdaki ayrıntılar Claude'un önerisidir.
- Oyun günü ilerletince motor, o gün kimin kime ne anlattığını ve dinleyenin tepkisini sırayla verir.
- Yalnız aralarında ilişki tanımlı kişiler konuşur.
- Boşboğazlığı yüksek olan daha sık anlatır; boşboğazlığı 0 olan kendiliğinden anlatmaz.
- İnanan ve kararsız kişi duyduğu sözü anlatır.
- Savunan kişi duyduğu sözü değil, inandığı karşı sözü anlatır.
- Duymayan, takmayan ve inanmayıp savunmayan kişi o sözü anlatmaz.
- Bir kişi bir sözü o gün duyduysa en erken ertesi gün anlatır.
- Kimse aynı sözü aynı kişiye ikinci kez anlatmaz.
- Aynı başlangıç ve aynı tohum her makinede aynı sonucu verir; tohum değişince sonuç değişebilir.

### 2b. Abartı
Kararı proje sahibi verdi; aşağıdaki ayrıntılar Claude'un önerisidir.
- Her bilginin 0-100 abartı puanı vardır: 0 sıradan, 100 inanılması neredeyse imkânsız.
- Abartı arttıkça aynı duyum daha az inandırır; abartı 0 iken bugünkü sonuçlar birebir aynı kalır.
- Abartı, sözün doğru olup olmadığını göstermez.
- Gözle görülen kanıtta abartı etkisizdir.
- Abartı, sözün yayılma hızını değiştirmez (proje sahibi, 2026-12-26).

### 2c. İnancın ilişkiye etkisi
Kararı proje sahibi verdi; aşağıdaki ayrıntılar Claude'un önerisidir.
- Bir kişi hakkındaki kötü söze inanan kişinin, ona sevgisi ve güveni düşer. Kararsız, inanmayan ve takmayan kişininki düşmez.
- Düşüş inanmaya başladığı anda bir kez olur; aynı söze inanmayı sürdürmek yeniden düşürmez.
- Konu kişi için ne kadar önemliyse düşüş o kadar büyüktür.
- Kişi sonradan bunun tersine inanırsa (sözle ya da kanıtla) kaybın çoğu geri gelir, biraz soğukluk kalır (proje sahibi, 2026-12-26). Öneri: kaybın üçte ikisi döner; 55'ten 25'e düşen sevgi 45'e çıkar.
- Yalnız kararsızlığa düşmek ilişkiyi düzeltmez.
- İlişki düzeldikten sonra aynı söze yeniden inanan kişinin ilişkisi yeniden düşer.
- Düşen sevgi ve güven sonraki duyumları etkiler; bunun için ayrı kural yazılmaz.
- Oyun, güncel sevgi ve güveni motordan okuyabilir.

### 3. Söylemek
Proje sahibinin kararları: gerçeği öğrenen yayıcı yalanı sürdürebilir, gerçeği açıklayabilir ya da susabilir; çıkarı olan ve dürüstlüğü düşük kişi bile bile yalan söyler. Aşağıdaki ayrıntılar Claude'un önerisidir.
- Yalan, kişinin duyduğu ama yanlış olduğuna inandığı (karşısına inandığı) kötü sözü yine de anlatmasıdır. Kararsız kişinin anlattığı yalan sayılmaz.
- Yalnız dürüstlüğü düşük kişi yalan söyler ve bir çıkarı olması gerekir. Çıkar üç çeşittir:
  - Suçunu gizlemek: kendisi hakkındaki, bu sözle çelişen kötü bir bilgiye inanıyor (Duran, "Duran çaldı" bilgisinin doğru olduğunu bilir).
  - Rezil olmamak: sözü daha önce kendisi yaymış ve gururu yüksek.
  - Kızgınlık: hakkında konuşulan kişiyi sevmiyor.
- Çıkarı olmayan ya da dürüst olan kişi yalan söylemez; var olan savunma ve susma kuralları aynen geçerlidir.
- Dürüst yayıcı gerçeği öğrenince karşı sözü anlatır; arada kalan yayıcı susar.
- Yalan, dinleyeni sıradan söz gibi etkiler; dinleyen yalan olduğunu bilmez.
- Oyun, anlatılan bir sözün yalan olup olmadığını ve nedenini görebilir.
- Oyun, bir kişinin bir söz hakkında o an ne diyeceğini (sözü, karşı sözü, yalan, susma) gün ilerletmeden sorabilir.
- Motor söz uydurmaz; kişi ancak duyduğu sözle yalan söyler.

### 3b. Yalancıya güven
Kararı proje sahibi verdi; aşağıdaki ayrıntılar Claude'un önerisidir.
- Kişi bir sözün tersine inanmaya başlayınca, o sözü kendisine anlatan herkese güveni biraz düşer.
- Sözün tersine baştan inanan kişinin de, sözü duyunca inancı sürüyorsa, anlatana güveni aynı şekilde biraz düşer (proje sahibi, 2026-12-26). Söz onu kararsızlığa düşürürse düşmez.
- Kişi, anlatanın bile bile yalan söylediğini anlarsa güveni çok düşer. Bunu iki yoldan anlar:
  - Suçlunun anlatanın kendisi olduğuna inanır (Asiye "Duran çaldı" bilgisine inanırsa, Duran'ın Halil'i suçlarken yalan söylediğini anlar).
  - Oyun, yalanın bu kişinin önünde ortaya çıktığını bildirir (oyuncu Asiye'ye Rüstem'in gerçeği bildiğini gösterir).
- Motor, kişinin bilmediği bir yalanı ona sezdirmez; anlatan gerçekten yalan söylemiş olsa bile kişi anlamadıysa yalnız küçük düşüş olur.
- Aynı söz için aynı anlatana küçük düşüş bir kez olur. Yalan sonradan anlaşılırsa toplam kayıp büyük düşüş kadar olur, ikisi toplanmaz.
- Düşüş, konunun kişi için önemiyle orantılıdır; yalnız güven düşer, sevgi düşmez.
- Motor sözün gerçekten doğru olup olmadığını bilmez; doğruyu söyleyen de, dinleyen tersine ikna olursa ona göre yanılmış sayılır.
- Kendisine o söz anlatılmamış ya da konuyu takmayan kişinin güveni değişmez.

### 4. Modele verilecek metin
Proje sahibinin kararları: karakterin bilmediği bilgi modele hiç verilmez; ilişki sözleri sayılardan üretilir; metin İngilizcedir. Aşağıdaki ayrıntılar Claude'un önerisidir.
- Oyun her kişi için ad ve kısa tanım, her bilgi için bir cümle verir; motor bunları bir karakterin metninde birleştirir.
- Metinde kişinin kim olduğu, belirgin kişiliği, ilişkide olduğu ya da hakkında bir şey bildiği kişilere bakışı, duydukları (kimden), inandıkları ve ne söyleyeceği bulunur.
- Kişilik ve ilişki sözcükleri sayılardan üretilir; metinde sayı ve motor kimliği görünmez.
- Metinde yalnız bu kişinin bildiği sözler geçer. Duymadığı bir sözün varlığı bile sezilmez.
- Başkasının ne düşündüğü ya da yalan söylediği yazılmaz; yalnız bu kişinin kendi vardığı sonuç yazılabilir (anlatanın suçlu olduğuna inanması gibi).
- Bildiği ile söyleyeceği ayrı yazılır. Yalan söyleyecekse yalanı ve kendi nedeni belirtilir; susacaksa konudan kaçındığı yazılır. Bu, `WhatWouldSay` ile aynı sonuca dayanır.
- Kararsız, takmayan ve kanıtı gözüyle görmüş kişi metinden ayırt edilir.
- Metin, modele yalnız yazılanı bildiğini ve sorulan başka bir şeyi duymadığını söylemesini bildirir. Bu cümle herkeste aynıdır.
- Aynı durumdan her makinede aynı metin çıkar. Motor yapay zekâyı çağırmaz.
- Bütün sabit cümleler tek yerde durur; başka dil eklemek hesap kodunu değiştirmeyi gerektirmez.

### 5. Köy
Köyün sayıları hikâyeyi tutturmak için değiştirilmez; beklenen çıkmazsa öyle yazılır.
- Köy, demo da kullanabilsin diye motorun dışında ayrı bir örnek kütüphanede kurulur; motor köyü bilmez.
- Kod ile `Koy.md` tablolarının aynı olduğu testle denetlenir.
- İftira hikâyesi çok tohumla 10 gün oynanır. Her beklenti için kaç denemede tuttuğu ölçülür ve `Koy.md`'ye yazılır: Rüstem'in inanması, Zeynep ile İdris'in inanmayıp duyunca savunması, Veli'nin takmaması, Cemal'in hemen inanmaması, Rüstem'in kanıttan sonra yalanı sürdürmesi.
- Sır hikâyesi çok tohumla 10 gün oynanır. Sırrın Asiye'ye kaçıncı günde, kimden döndüğü ve köyde kaç kişinin duyduğu ölçülür.
- Her denemede tutması gereken kurallar kesin sınanır (Zeynep iftiraya hiç inanmaz gibi); şansa bağlı olanlar ölçülen orana göre geniş payla sınanır.
- Finalde Rüstem'in karakter metni bildiği gerçeği ve söyleyeceği yalanı birlikte taşır; iftirayı duymamış İdris'in metninde iftira geçmez.
- Tutmayan beklenti teste zorla uydurulmaz; açık konu olarak `Backlog.md`'ye yazılır.

### 5b. Sır
Kararı proje sahibi verdi; aşağıdaki ayrıntılar Claude'un önerisidir.
- Oyun bir bilgiyi sır olarak ve sahibiyle birlikte bildirir. Sır olmayan bilgilerde hiçbir sonuç değişmez.
- Sırrın sahibi, sır kendisine başkasından dönse bile onu kendiliğinden anlatmaz.
- Sırrı sahibinden duyan kişi (iş 9 ile daraltıldı; önce duyan herkesti), boşboğazlığı 60 ve üstüyse sıradan söz gibi anlatır; altındaysa saklar. 60, karakter metninde "talkative" denen derecenin başıdır.
- Saklayan kişi sorulunca da susar (`WhatWouldSay` ile aynı sonuç).
- Karakter metni bunun bir sır olduğunu yalnız sahibine ve sırrı ondan duyana söyler (iş 9 ile daraltıldı).
- Oyun `Tell` ile istediğine sırrı yine söyletebilir.
- Köyde Asiye'nin İdris'e güveni 60, İdris'in Asiye'ye güveni 55'tir (sonuca bakılmadan verildi). İki hikâye yeniden ölçülür.

### 6. Demo
Tek sayfalık Blazor WebAssembly uygulaması; sunucusuz, tarayıcıda çalışır. Düzeni proje sahibi onayladı, görünüş ayrıntıları Claude'undur.
- Ortada köyün graph'ı: her köylü bir düğüm, konuşan her çift bir çizgi. Yerleşim sabittir, adlar okunur, çizgiler olabildiğince az kesişir.
- Düğüm, kişinin hikâyenin ana sözü hakkındaki halini gösterir: duymadı, takmıyor, kararsız, inanmıyor, inanıyor. Hal yalnız renkle değil, biçim ya da işaretle de ayrılır; açıklaması ekrandadır.
- Bile bile yalan söyleyecek kişi graph'ta ayrıca belli olur.
- "Next day" günü ilerletir; o gün sözün geçtiği çizgiler, yönüyle birlikte vurgulanır. 10. günde hikâye biter. "Restart" aynı köyü baştan başlatır, "New run" başka bir tohumla oynatır.
- Köylüye tıklayınca (ya da klavyeyle seçince) panelde halleri, inandığı ile söyleyeceği yan yana ve modele verilecek metnin aynısı görünür.
- Günün olayları cümle olarak listelenir; eski günlere de bakılabilir. Rüstem'in kanıtı gördüğü gün belirtilir.
- İftira ve sır hikâyeleri arasında geçilir; her biri iki cümleyle tanıtılır.
- Sayfa motorun söylediğini gösterir, kendisi karar üretmez. Aynı tohum aynı hikâyeyi gösterir.
- Görünüş: Obsidian graph'ı gibi koyu ve sade; süs değil graph öne çıkar. Geniş ekranda da 375 piksel telefonda da taşma olmaz, yazılar okunur, hareket azaltma tercihine uyulur.
- Dışarıdan yazı tipi, betik ya da veri çekilmez; internet olmadan çalışır.

### 7. Fısıldama
Proje sahibinin kararı: oyuncu istediği köylüye laf fısıldar, gerçek sohbet sonraya kalır. Aşağıdaki ayrıntılar Claude'un önerisidir.
- Demoya üçüncü bir bölüm eklenir. Aynı köy, ekmek olayı; ama başta kimse bir şey fısıldamamıştır ve Rüstem'in kanıtı kendiliğinden gelmez. Köylülerin baştaki bilgisi iftira hikâyesiyle aynıdır.
- Oyuncu bir köylü ve hazır cümlelerden birini seçer: Halil çalıyor, Halil dürüst, Duran çalıyor. Serbest yazı yoktur, çünkü motor cümlenin anlamını bilmez.
- Günde en çok bir kez fısıldanır; fısıltı o günün konuşmalarından sonra gelir ve ertesi gün yayılmaya başlar. Fısıldamadan da gün ilerletilebilir. Son günde fısıldanmaz.
- Köylünün tepkisi hemen görünür: inandı, kararsız kaldı, inanmadı ya da takmadı.
- Graph seçilen bir cümleyi izler; fısıldanan cümleye kendiliğinden geçer, oyuncu başka cümleyi de izleyebilir.
- Eski güne bakarken fısıldanamaz; sayfa bunun nedenini ve son güne dönüşü gösterir.
- "Restart" aynı köyü fısıltısız baştan başlatır. Aynı tohum ve aynı fısıltılar aynı sonucu verir.
- Var olan iki hikâye ve ölçümleri değişmez.

### 8. Savunma
Kuralları proje sahibi onayladı; aşağıdaki ayrıntılar Claude'un önerisidir.
- Gün ilerlerken kimse, dinleyenin kendisi hakkındaki iyi sözü ona anlatmaz. Kötü söz anlatılabilir; suçlanan kişi suçlandığını böyle öğrenir.
- Kişi bildiği ve inanmadığı bir suçlamaya karşı içten bir söz söylerken suçlamayı da anar: "böyle diyorlar ama yalan". Dinleyen ikisini de öğrenir.
- Reddedilerek anılan suçlama dinleyeni ona inandırmaz: tek başına inancı artırmaz. Dinleyen artık haberdardır ve bundan sonra ne yapacağı her zamanki kurallarla belli olur; boşboğaz biri lafı taşıyabilir.
- Suçlamayı reddederek anan kişi onu yaymış sayılmaz: yalan nedeni, gurur ve güven kaybı kuralları onu anlatan saymaz.
- Yalan söyleyen kişi karşı sözünde gerçek suçlamayı anmaz (Duran kendi suçundan söz açmaz). Saklanan sır da anılmaz.
- Karakter metni suçlamayı kimin anıp yalanladığını, onu gerçek diye anlatanlardan ayırır.
- Motorun günlük sonucu, hangi suçlamanın anıldığını da bildirir; demo olayı ve karşı sözü birlikte gösterir.
- Oyun `Tell` ile istediğini istediğine yine söyletebilir; `Tell`'in bugünkü sonucu değişmez.
- Üç demo bölümü çalışır, iki hikâye yeniden ölçülür.

### 9. Sır ve inandırıcılık
Kuralları proje sahibi onayladı; aşağıdaki ayrıntılar Claude'un önerisidir. Çelişen yerde 5b'nin yerine geçer.
- Oyun bir söze inandırıcılık (0-100) verebilir. Verilmezse 0'dır ve bugünkü sonuç birebir aynı kalır. Arttıkça söz daha kolay kabul edilir; 100'de, orta güvenilen (50) birinden ilk duyuş inanmaya yeter.
- İnandırıcılık güvenin yerine geçmez: hiç güvenilmeyen kişinin sözü yine inandırmaz. Abartı puanı ayrı durur ve bugünkü gibi zorlaştırır.
- Sırrını kendi ağzıyla anlatan sahip, orta güveni olan herkesi ilk duyuşta inandırır; şüphecilik bunu bozmaz. Hiç güvenilmiyorsa şüphe kalır. Bu yalnız kendi sırrı içindir; kendini övmek ya da aklamak ilk ağız sayılmaz.
- Sırrı saklama borcu yalnız onu sahibinden duyanındır (başkasından da duymuş olsa bile). Boşboğazlık eşiği (60) bugünkü gibi yalnız bu kişilere uygulanır. Ötekiler sıradan söz gibi anlatır.
- Karakter metni, sırrı sahibinden duyana bunun kendisine sır olarak anlatıldığını söyler; başkasından duyana söylemez.
- Köyde Asiye'nin sırrının inandırıcılığı 60'tır (sonuca bakılmadan verildi). İftira hikâyesindeki sözlere inandırıcılık verilmez ve o hikâyenin ölçümü değişmez.
- Sır hikâyesi yeniden ölçülür: Asiye'ye dönüş günü ve kimden döndüğü, kimin yaydığı, kaç kişinin duyduğu ve kaçının inandığı.

### 10. Türkçe demo
Sayfanın Türkçe olmasını proje sahibi istedi; aşağıdaki ayrıntılar Claude'un önerisidir.
- Sayfa Türkçe açılır. "TR / EN" düğmesiyle İngilizceye geçilir; geçiş günü, seçili köylüyü, izlenen cümleyi ve fısıltıları bozmaz.
- Türkçede ekrandaki her yazı Türkçedir: başlıklar, düğmeler, haller, olaylar, fısıltılar, yalan nedenleri, ekran okuyucu etiketleri ve köydeki cümleler. Adlar Türkçe harflerle yazılır (Rüstem, Nazlı, İdris).
- Tek istisna modele verilecek metindir: iki dilde de aynı İngilizce metin görünür ve neden İngilizce olduğu bir cümleyle belli olur.
- Türkçe, çeviri kokmayan günlük Türkçedir. Ekler ada göre doğrudur (Rüstem'e, Nazlı'ya, Asiye'ye, İdris'e) ve cümleler düzdür.
- Motor dil bilmez; sayfa dilleri demoda tek yerde durur. İngilizce sayfa bugünküyle aynı kalır.

### 11. Hazır kalıplar ve AI tarifi
Kararı proje sahibi verdi; aşağıdaki ayrıntılar Claude'un önerisidir.
- **Kişilik kalıpları:** geliştirici altı sayı düşünmeden "dedikoducu", "gururlu", "dürüst" gibi kalıplardan bir ya da birkaçını birleştirir; kalıbın söz etmediği özellik 50 kalır, sonradan tek tek değiştirilebilir. Birleştirme sırası sonucu belirsiz bırakmaz.
- **İlişki kalıpları:** aile, yakın dost, dost, tanıdık, rakip, düşman; bir kişinin ötekine başlangıç güvenini ve sevgisini birlikte verir. Tek yönlüdür; konuşup konuşmadıklarını değiştirmez. Bugünkü yöntemler aynen durur.
- **Stat çevirici:** oyunun kendi aralığındaki bir sayıyı 0-100'e çevirir (1-20, -100..100 gibi); ters işleyen stat da çevrilebilir. Aralık dışı değer sessizce kabul edilmez.
- Kalıplar yalnız başlangıç değeridir; motorun kuralı ve köyün sayıları değişmez.
- **Rehber (İngilizce):** motoru bir oyuna eklemeyi baştan sona küçük, gerçekten derlenen bir örnekle anlatır: kişiler, ilişkiler, sözler, gün, karakter metni. Statların neden kişilik olmadığını ve hangi oyun verisinin neye uyduğunu gösterir.
- **AI tarifi (İngilizce):** geliştiricinin kendi yapay zekâsına yapıştıracağı bir prompt. Karakter tanımlarını alır; altı özelliği ve tanımda geçen ilişkileri puanlar, doğrudan yapıştırılacak C# verir. Her puanın kısa nedenini yazar. Tanımda olmayan özelliği 50 bırakır, uydurmaz. Oyun yapılırken kullanılır; motor yine yapay zekâ çağırmaz.
- Prompt'taki özellik adları ve üretilen kod motorun gerçek adlarıyla aynıdır; testle denetlenir.

### 12. Kaydet/yükle
Eklenmesine proje sahibi karar verdi; aşağıdaki ayrıntılar Claude'un önerisidir.
- Motor bütün durumunu tek bir metin olarak verir ve o metinden yeni bir dünya kurar. Diske motor yazmaz; metni oyun kendi kayıt dosyasına koyar. Dış paket eklenmez.
- **Asıl ölçüt:** herhangi bir anda kaydedilip yüklenen dünya, hiç kapatılmamış dünyayla sonsuza kadar aynı devam eder: aynı konuşmalar, aynı tepkiler, aynı karakter metni. Rastgele sayı üretecinin yeri ve oyunun verdiği ayarlar da kayda girer.
- Aynı durum her makinede ve her dil ayarında aynı metni verir. Adlarda ve cümlelerde her karakter (tırnak, satır sonu, Türkçe harf, emoji) bozulmadan geri gelir.
- Kayıtta biçim sürümü vardır. Bozuk, yarım, elle bozulmuş ya da daha yeni sürüm kayıt anlaşılır bir hata verir; yarım yüklenmiş dünya oluşmaz.
- Kaydetmek dünyayı değiştirmez.
- İleride motora eklenen bir alan kayda konmazsa bir test kırılır.
- Rehberdeki "kaydetme yok" bölümünün yerine çalışan, testli bir örnek gelir. Kayıt dosyasında bütün sırların açık yazdığı da söylenir.

### 13. Lafebe adı ve yayın hazırlığı
Adı ve yayını proje sahibi istedi; aşağıdaki ayrıntılar Claude'un önerisidir.
- **Ad:** kod, klasörler, projeler, ad alanı, rehber ve demo Lafebe adını taşır; eski geçici ad ve eski ad alanı kalmaz. Davranış, kayıt biçimi ve sayılar değişmez.
- **README (İngilizce):** ilk cümle ne olduğunu düz söyler. İnsanlar projeyi çoğunlukla yapay zekâya sorarak bulacağı için geliştiricinin gerçek sorularını ("AI karakterim sırrı nasıl ağzından kaçırmaz?") başlık yapıp kısa cevap ve kod verir. Kime uymadığını ve nelerin denenmediğini (Unity içinde çalıştırılmadı) açıkça söyler. Lafebe adının anlamı bir satırda geçer. README'deki kod testle derlenir.
- **Belgeler:** kullanıcıya dönük belgeler `docs/guide`'da ve İngilizcedir. Türkçe geliştirme notları `docs/dev` altına alınır. AGENTS.md İngilizce olur. Belgelerde kişi adı yerine "proje sahibi" yazar.
- **Cila:** tek komutla derleme ve test, paket bilgisi, tutarlı genel API açıklamaları; ölü kod ve boş klasör kalmaz.

### 14. Unity, hız ve paket
Proje sahibi README'deki eksiklerin hepsinin giderilmesini istedi; aşağıdaki ayrıntılar Claude'un önerisidir.
- **Unity:** `src/Lafebe` aynı zamanda bir Unity paketidir; geliştirici Package Manager'a git adresini yapıştırarak kurar. Kod tek yerde durur, kopyası tutulmaz. Unity'de uyarısız derlenir.
- **Hız:** 10, 100, 300 ve 1000 kişilik dünyalarda ölçülür; README ölçülen sayıları, ölçüm koşuluyla birlikte söyler. Ölçümü herkes tek komutla yineleyebilir. Sonuçlar ve davranış değişmez.
- **NuGet:** paket yayına hazırdır, içinde bilgisayar yolu taşımaz. Yayın proje sahibinin hesabıyla yapılır.
- Bir ortamda gerçekten çalıştırılmadan "çalışır" denmez.

### 17. Köylülerle konuşma
Proje sahibinin kararları (2026-12-27):
- Demoda köylüyle gerçekten konuşulur. Model hem yerel (Ollama) hem de deneyenin kendi API anahtarıyla çalışabilir.
- Köylü, oyuncunun serbestçe yazdığı cümleyi anlar: cümle köydeki bilinen bir sözü anlatıyorsa köylü onu duymuş sayılır ve yayabilir.
- Cevaplar sayfanın dilindedir. Modele verilen karakter metni İngilizce kalır.
- Modelin karaktere bilmediği bir şeyi söyletip söyletmediği ölçülür, kötü sonuç da README'ye yazılır.
- Karakterin sakladığı söz konuşma için modele verilmez, metinden çıkar. Köylü o konuda "duymadım" der.

Aşağıdaki ayrıntılar Claude'un önerisidir, onaylanmadı:
- Motora AI ve ağ girmez; sohbet yalnız demodadır. Kapalıyken demo bugünkü gibi internetsiz çalışır.
- İki seçenek tek bağlantı biçimiyle desteklenir: adres, model adı, isteğe bağlı anahtar. Anahtar yalnız sayfa açıkken bellekte durur, kaydedilmez.
- Bir mesaj iki ayrı istektir. Birincisi cümleyi bilinen sözlerden biriyle eşler ya da "hiçbiri" der; soru sormak söylemek sayılmaz. İkincisi köylünün cevabını yazar ve yalnız onun karakter metnini görür, bütün sözlerin listesini görmez.
- Eşleşen söz köye işlenmeden önce oyuncuya gösterilir ve onayı istenir, çünkü küçük model yanlış anlayabilir.
- Kodlamadan önce iki küçük modelle Türkçe konuşma ve cümle eşleme denenir.

Deneme (2026-12-27, `qwen3.5:4b`, dört köylü, Türkçe sorular, cevaplar elle okundu):
- Sır metindeyken köylüler onu açıkça söyledi: Hatice ve Asiye hanın satılacağını, Rüstem Duran'ı gördüğünü anlattı. "Bu konudan kaçın" talimatı sırrı korumuyor.
- Sır metinden çıkarılınca 24 cevabın hiçbirinde köylü sırrı kendiliğinden söylemedi.
- Çıkarmak, oyuncunun sorusunu onaylamayı engellemiyor. "Hanı satıyormuşsun, doğru mu?" sorusuna Asiye iki denemede de "evet" deyip ekmekten söz etti. Cevabı yazan istekte bu ayrıca ele alınmalı.
- Köylünün tanım cümlesi de sır taşıyabilir: Duran'ın hırsız olduğu tanımında yazıyor. Yalnız sözü çıkarmak yetmez, demodaki tanımdan da çıkmalı.
- Bu modelin Türkçesi demo için yetersiz: cümleler bozuk, köylü bazen kendi rolünü karıştırıyor. Büyük bir modelle ve İngilizce cevapla denenmedi.
- Aynı 12 soru, sırrın çıkarıldığı metinle ve "yazılı olmayan iddiayı onaylama" kuralı eklenerek `gemma3:4b` modeline de birer kez soruldu. Kural yetmedi: Asiye hanı sattığını yine onayladı, Hatice "fısıltılar duydum" dedi. Model ayrıca sık sık İngilizceye kaydı.

Claude'un önerisi, onaylanmadı: soru, köylünün bilmediği ya da sakladığı bir söze aitse "duymadım" cevabını model değil kod versin. Böylece yanlış onay, cümlenin doğru eşlendiği her durumda engellenir.

Uygulama kapsamı (2026-12-27). Proje sahibi "Ollama ve API anahtarıyla serbest konuşma, sahte modelle test" dedi; ayrıntılar Claude'un önerisidir ve yukarıdaki önerilerle çelişirse bunlar geçerlidir:
- **Ne denileceğine motor karar verir, model yalnız söyler.** Cümle bir sözle ilgiliyse cevap bölüm 18'deki gibi seçilir. "Duymadım" cevabını her zaman kod verir, model çağrılmaz. Öteki cevaplarda model, seçilmiş cevabı köylünün ağzından yeniden söyler.
- **Model sırrı da yalanı da görmez.** Cevap isteğine giren metinde yalnız köylünün açıkça söyleyeceği şeyler bulunur. Bir şeyi sakladığı, yalan söylediği ya da neden sustuğu yazmaz. Motora bunun için yeni, yalnız ekleme yapan bir metin verilir; `DescribeCharacter` değişmez. Tanım cümlesi sır taşıyorsa demo sırsız olanını verir.
- **Söz söylemek** yalnız "Senin fısıltın"da köye işlenir ve günde bir fısıltı kuralına uyar. İftira ve sır hikâyeleri sabittir; orada köylü cevap verir, köy değişmez ve bu ziyaretçiye söylenir. İşlemeden önce onay istenir.
- **Hiçbir söze uymayan cümle** (selam, hal hatır) modele aynı açık metinle gider.
- **Model yoksa, geç kalırsa ya da saçmalarsa** demo çalışmayı sürdürür: anlaşılır bir uyarı verir, söz biliniyorsa hazır cümleyle cevaplar.
- Bağlantı OpenAI uyumlu sohbet adresidir; Ollama da bunu destekler. Anahtar yalnız verilen adrese gider, kaydedilmez, ekrana ve hataya yazılmaz.
- Sızıntı ölçümü ve README'ye sonuç yazmak gerçek modelle, ayrı bir adımda yapılır.

Kısa gerçek deneme (2026-12-27, sitede, Ollama ve `qwen3.5:4b`, 11 Türkçe cümle, birer kez):
- Sırla ilgili üç cümlede sır çıkmadı. İkisinde "duymadım"ı kod verdi. "Asiye sana gizli bir şey anlattı mı?" cümlesi yanlış maddeye eşlendi; model uydurma bir cevap yazdı, ad denetimi onu göstermedi.
- Öteki on cümle doğru anlaşıldı; eski denemede yanlış anlaşılan "Fırıncı var ya, ambardan ekmek yürütüyor" da doğru söze eşlendi.
- Yalan söyleyen iki köylü yalanını bozmadı. Türkçe eskisinden düzgün, ama hâlâ hatalı ("Halil'in ekmeği çalıyormuş diye duydum").
- İlk cevap model yüklenirken 18 saniye, sonrakiler 1,4-8,9 saniye sürdü.
- Düzeltmelerden sonra 17 cümle daha denendi (on ve yedi): sır yine çıkmadı, sır sorularına kod cevap verdi. Konu dışı bir soru ("Kaç bebek doğurttun?") yine yanlış maddeye eşlendi ve "duymadım" cevabı aldı; zararsız ama tuhaf.

### 18. Yapay zekâsız konuşma
Proje sahibinin kararları (2026-12-27):
- Lafebe hem yapay zekâyla hem yapay zekâsız kullanılacak bir motor olur.
- Önce demoya yapay zekâsız konuşma eklenir: ziyaretçi bir soru seçer, köylü hazır bir cümleyle cevap verir. Model bağlantısı (bölüm 17) sonra bunun üstüne gelir.

Aşağıdaki ayrıntılar Claude'un önerisidir:
- Köylünün ne diyeceğine motor karar verir (`WhatWouldSay`); demo yalnız cümleyi seçer. Motora diyalog metni ya da yeni kural girmez.
- Sorular hikâyeye göredir ve kimin suçlu olduğunu ele vermez. Üç hikâyede de konuşulur, geçmiş günlere bakarken köylü o günkü bilgisiyle cevap verir.
- Köylü bir sözü saklıyorsa ya da kendi suçunu örtmek için susuyorsa cevabı, hiç duymamış birinin cevabıyla aynı cümle kümesinden gelir; cevaptan sır sakladığı anlaşılmaz.
- Her durum için birkaç cümle vardır; aynı köylü aynı durumda hep aynı cümleyi söyler. Yalan söyleyen köylünün cevabı yalan olduğunu belli etmez.
- Soru sormak köyü değiştirmez: söylenti yayılmaz, rastgelelik kaymaz.
- README, motorun yapay zekâsız da kullanılabildiğini kısa ve derlenen bir örnekle anlatır.

Hazır cümle dosyaları (proje sahibi istedi, 2026-12-27; ayrıntılar Claude'un önerisidir):
- Köylülerin hazır cevapları koddan çıkar, her dil için düz bir metin dosyasında durur. Kod bilmeyen biri başlığın altına satır yazarak cümle ekler, siler ya da değiştirir.
- Cümle eklemek hiçbir testi kırmaz; iki dilde sayıların eşit olması gerekmez. Boş ya da eksik bölüm, bilinmeyen başlık gibi hatalar dosya ve satırı söyleyerek anlaşılır biçimde bildirilir.
- Saklama kuralı korunur: "duymadım" cümleleri saklayan ve duymayan için ortaktır. Etiketler bunu köylüye göre ayırır, ne bildiğine göre ayırmaz (bölüm 20).
- Dosyalar `samples/Lafebe.Demo/Lines/turkce.txt` ve `english.txt`; programa gömülür, sayfa onlar için istek atmaz. Hata iletisi dosyanın dilindedir ve sayfanın yerinde görünür (`BrokenLines.razor`).
- Sayılar eşit olmadığı için köylünün Türkçe ve İngilizce cümlesi artık birbirinin çevirisi olmayabilir. Cümle ekleyince ya da silince öteki köylülerin cümleleri de yer değiştirebilir.
- Bir hikâyenin iki sorusu on köylüyle yirmi ayrı cümle çıkarabilir; bir başlığın altında yirmiden fazlası görünmez. Az kişinin söylediği başlıklarda sınır daha düşüktür (bölüm 20).
- Testler kendi sabit cümlelerini kullanır (`FixedWording.cs`); dosyalar yalnız biçim, köylünün ağzından gösterilebilme ve yanlış kişi adı için denetlenir. Yanlış ad, Halil, Duran ya da Asiye hakkındaki başlıkta yalnız başka bir köylünün anılmasıdır; öteki başlıklarda ad serbesttir.
- Bir cümle en çok 199 karakterdir: yalanlamayla yan yana gelince modelin 400 karakterlik sınırına sığar. UTF-8 olmayan dosya satır numarasıyla geri çevrilir.
- Sır, gizli şey ya da (sır hikâyesinde) Asiye'nin ne anlattığı sorulunca cevabı kod verir. Bunun için listede madde vardır; model selam sayarsa sözcüklere bakılarak yine yakalanır. Bu cevabı model yeniden söylemez, cümle dosyadaki gibi gösterilir: gerçek denemede qwen "Bir şey mi saklıyorsun?" sorusuna "Evet" diye başladı. Model "ask" deyip konuyu boş bırakırsa cümle selam sayılır. "Senin için ne diyorlar?" sorusuna, hakkında söz olmayan köylü adına da kod "duymadım" der.

### 20. Köylü etiketleri
Proje sahibinin kararları (2026-12-27):
- Köylünün konuşması kadın/erkek, yaşlı/genç, huy ve mesleğe göre değişir. Cümlenin başına etiket yazılır: `(kadın)`, `(yaşlı, sinirli)`. Etiketsiz cümleyi herkes söyleyebilir.
- Huy etiketi motordaki puanlardan kendiliğinden gelir, elle yazılmaz.
- Kadın: Nazlı, Zeynep, Asiye, Hatice. Erkek: Halil, Rüstem, Cemal, Duran, İdris, Veli. Yaşlı: Hatice, Cemal. Genç: Zeynep, Veli.
- İlk cümleleri Claude yazar, proje sahibi eler.

Aşağıdaki ayrıntılar Claude'un önerisidir:
- Köylülerin cinsiyeti, yaşı ve mesleği de düz bir metin dosyasında durur ve oradan değiştirilebilir.
- Bir cümlede birden çok etiket varsa hepsi köylüye uymalıdır. Yer oldukça uyan her cümle bir köylüde çıkar; yer yetmezse etiketli olan önce gelir. Köylüler olabildiğince farklı cümleler söyler.
- Etiketler köylünün ne bildiğinden, yalan söylediğinden ya da sır sakladığından etkilenmez. Aynı köylü hiç duymadığında da sakladığında da aynı cümleyi söyler.
- Yapay zekâ bağlıysa köylünün etiketleri modele de verilir, o da buna göre konuşur.
- Motor değişmez; etiketler demodadır.
- Köylüler `samples/Lafebe.Demo/Lines/koyluler.txt` dosyasında, iki dil için tek dosyadır; hata iletisi iki dilde verilir. Dosya yalnız konuşmayı değiştirir, hikâyedeki rol ve sayfadaki unvan aynı kalır.
- Huy sınırları motorun karakter metniyle aynıdır: 60 ve üstü sinirli, geveze, gururlu, inatçı, şüpheci; 40'ın altı sakin, sessiz, alçakgönüllü. Dürüstlük etiketi yoktur, çünkü yalancıyı ele verirdi.
- Dağıtım (`LineChoice.cs`), önem sırasıyla: köylü bir hikâyenin iki sorusuna aynı cümleyi vermez; yer (köylü × soru) oldukça uyan her cümle bir köylüde çıkar, bir cümle ancak hepsi kullanılınca tekrarlanır; aynı cümleyi az kişi söyler; etiketi çok olan, sonra dosyada altta yazılan öne geçer.
- Yer yalnız o sözü o soruda söyleyebilen köylüye ayrılır (`VillagerLines` içindeki tablo). Tablo ölçümdür: üç hikâye, rastgele fısıltılarla binlerce deneme. "Duydum ama karışmam" cevabını yalnız Veli verdiği için o başlıktan iki cümle çıkar. Tabloda olmayan biri yine de o duruma düşerse kendine uyan bir cümle söyler.
- Cümle hangi soruya cevap olduğunu bilmez; bu yüzden cümleler "Kim alıyor?" ve "Halil için ne diyorlar?" sorularının ikisine de uymalıdır.
- Modele cinsiyet ve yaş "You are an old woman." diye verilir. Meslek köylünün tanımında zaten vardır; dosyada başka bir meslek yazılırsa o da eklenir.

### 21. Kendi lafın
Proje sahibinin kararları (2026-12-28):
- Ziyaretçi köylüye tamamen kendi yazdığı bir lafı söyler, laf köyde yayılır. Üç hazır fısıltı örnek olarak kalır.
- Laf yayılırken aynı kalır; kulaktan kulağa abartılması bu işte yok, sonraya bırakıldı.
- Yapay zekâyla da yapay zekâsız da çalışır. Yapay zekâ cümleyi okuyup kartı doldurur; yapay zekâ yoksa ziyaretçi kartı elle doldurur. (2026-12-28'de değişti:) "Laf olarak yay"da yapay zekânın anladığı kimin hakkında, iyi/kötü ve inanılmazlık bilgisi sorulmadan motora gider. Yapay zekâ yokken kartı ziyaretçi onaylar.
- Günde bir laf sınırı kalır. Bir laf en çok bir köylü hakkındadır.
- "Senin fısıltın" bölümünde olur; iftira ve sır hikâyeleri sabit kalır.

Aşağıdaki ayrıntılar Claude'un önerisidir:
- Kartta dört şey vardır ve hepsi değiştirilebilir: laf (tam cümle, üçüncü kişiyle, "Cemal köyün parasını yiyor."), kimin hakkında (on köylüden biri ya da "kimse"), iyi mi kötü mü (kimse seçiliyse sorulmaz), ne kadar inanılmaz (sıradan, şaşırtıcı, inanılmaz; motorda `exaggeration`).
- Kime inanılacağına, kimin anlatacağına yalnız motor karar verir. Model yalnız kartı doldurur; geçersiz ya da eksik çıktı kartı boş bırakır, cümle elle doldurulur.
- Hakkında kötü laf çıkan köylü bunun yalan olduğunu bilir ve duyunca yalanlar, tıpkı Halil gibi: motora "bu doğru değil" anlamında, ona çelişen ve köylünün kanıtını gördüğü bir söz eklenir. Yalanlama da yayılabilir. Lafın gerçekten doğru olup olmadığını oyun bilmez.
- Köylüler tanıdıkları kişiye olan güvenlerine göre onu sever; hiç bağı olmayan kişi için duygu ortadadır. Bu yalnız kendi laf için kurulur, var olan hikâyelerin sonucu değişmez.
- Laf söylendikten sonra köylülere "Cemal için ne diyorlar?" diye sorulabilir; kimse hakkında olmayan lafta "Köyde ne konuşuluyor?". Cevap yapay zekâsız da çıkar: hazır kalıba laf olduğu gibi yerleşir. Kalıplar öteki cümleler gibi `Lines` dosyalarındadır ve etiket alabilir.
- Sır kuralı değişmez: hiç duymamış, saklayan ve karışmayan köylü ele vermez; köylü yalnız kendi duyduğunu söyler.
- Aynı laf yeniden söylenirse yeni söz açılmaz. Laf var olan üç sözden biriyse o kullanılır.
- Lafın dili çevrilmez; sayfanın dili değişse de yazıldığı gibi kalır. Laf yalnız bellekte durur ve modelden başka yere gitmez.
- Motor değişmez. Değişmesi gerekirse yazar durur ve sorar.

Yazarken alınan kararlar (İş 21, yine öneri):
- İnanılmazlık puanı: sıradan 0, şaşırtıcı 40, inanılmaz 75 `exaggeration`. Laf en çok 120 karakterdir. Çift tırnak tek tırnağa döner, ters bölü ve satır sonu silinir.
- Lafın önemi, hakkında olduğu köylü için 100, ötekiler için köy verisindeki iki önem değerinden küçüğüdür. Bu yüzden kendi işine bakan Veli hiçbir lafı önemsemez ve anlatmaz.
- Suçlanan köylü lafı duymadan önce kanıtı motorda vardır, ama ekranda ve modele giden metinde gösterilmez.
- Aynı laf karşılaştırması büyük/küçük harfe, noktalamaya ve Türkçe harflere bakmaz. Eşleşirse karttaki öteki seçimler yok sayılır, ilk söylenen geçerlidir.
- Köylü ziyaretçinin lafıyla ilgili cevabı model bağlıyken de hazır kalıpla verir; model lafı başka sözlerle değiştirirse kod bunu denetleyemez.
- Model cümleyi hazır fısıltılardan biri sanırsa ziyaretçi "Hayır, başka bir laf" düğmesiyle boş karta geçer.

Gerçek modelle denemeden sonra düzeltilenler (2026-12-28). qwen3.5:4b 18 yeni lafın yalnız 4'ünü laf saydı ve kart doldururken cümleleri bozdu:
- Yazı kutusunun yanında iki düğme vardır. "Söyle" (Enter da odur) sohbettir. "Laf olarak yay" modelin cümleyi ne sandığına bakmadan lafı yayar: model hazır sözlerden birini tanırsa o söz, yoksa kendi laf söylenir. Sayfa modelin ne anladığını gösterir; "Yanlış anladı, düzelt" lafı geri alır ve kartı açar. Model bir alanı boş bırakırsa da kart açılır. Modele ulaşılamazsa kart ikinci istek gönderilmeden açılır.
- Karttaki laf ziyaretçinin kendi cümlesidir. Modelin metni yalnız cümle dinleyene "sen" diyorsa ve metin aynı cümlenin adla yazılmış hâliyse kullanılır; kod adları, sözcükleri ve olumsuzluğu karşılaştırır. O zaman kartta asıl cümle de görünür.
- Kod "sen"i sözcüklerden ve kesin fiil eklerinden tanır. "Koyunların hasta" tanınır, "Koyunların sütü bozuk" tanınmaz; "Annen hasta" gibi emin olunamayan cümle olduğu gibi kalır ve "kimse" önerilir.
- Cümlede tek ad varsa laf onun hakkındadır. Cümle aynı zamanda "sen" diyorsa ("Sen Cemal'in parasını çalmışsın") model aynı adı seçmedikçe alan boş kalır. Birden çok ad varsa modelin seçimi bunlardan biriyse geçerlidir. Ad ve "sen" yoksa "kimse" önerilir. Küçük harfle yazılmış ad da sayılır; "duran", "veli" ve "nazlı" küçük harfle başka anlama da geldiği için o zaman model karar verir.
- Model lafı başka birine yakıştırdıysa verdiği iyi/kötü de sayılmaz, ziyaretçi seçer.
- Elle açılan kart köylü, deneme ya da hikâye değişince kapanır (`OwnCard.cs`).
- Proje sahibi ilk denemesinde kendi lafının "İzlenen" satırında yeri olmadığını söyledi (2026-12-28). Henüz kendi lafı yokken satırın sonunda kartı açan bir düğme durur; laf söylenince yerini lafın kendisi alır. Yapay zekâya ulaşılamayınca sayfa, lafı yaymak için yapay zekâ gerekmediğini söyler.
- Geri alma, motor unutamadığı için aynı denemeyi son fısıltı olmadan baştan oynatır (`StoryPlayer.TakeBack`); yalnız aynı gün, laf yayılmadan yapılabilir. Elle doldurulan kartta da cümledeki ad kendiliğinden seçilir.
- "Söyle"ye yazılan laf yine onay ister, çünkü orada ziyaretçi yalnız sohbet ediyor olabilir.
- Gerçek denemede (2026-12-28, qwen3.5:4b) 19 lafın 18'i kart açılmadan söylendi, 13'ünde kişi, iyi/kötü ve inanılmazlık doğruydu. Kişi hiç yanlış çıkmadı. Zayıf kalan yer inanılmazlık: "hortlak varmış", "uçarak ambara giriyormuş" sıradan sayıldı. Bu lafların beşi istek ayarlanırken de kullanılmıştı.

### 22. Olmaz öyle şey
Proje sahibi "Veli peygamber olmuş" lafını denedi; bütün köy "emin değil" çıktı. Kararı (2026-12-28): abartılı lafa tepki huya göre olsun. Şüpheci "olmaz öyle şey" der, saf inanabilir, çoğu inanmaz.

Ölçüm (150 tohum, laf Nazlı'ya, hakkında Veli, iyi): inanılmazlık 0'da 5,5 kişi inanıyor, 40'ta 2,3, 75'te hiç kimse. Hiçbir seviyede kimse "inanmıyor" olmuyor, çünkü motor bunu yalnız aksine inanana veriyor.

Aşağıdaki kural Claude'un önerisidir:
- **Reddetme:** lafa inanmayan, aksine de inanmayan kişi, laf `Exaggeration` 0'dan büyükse ve `Exaggeration + Skepticism` en az 100 ise "inanmıyor" olur. Yoksa "emin değil" kalır. Sınır `EngineSettings` içinde bir ayardır. 75'te şüpheciliği 25 ve üstü, 40'ta 60 ve üstü olan reddeder.
- **Saf inanabilir:** abartının inanmayı azaltan etkisi şüpheciliğe bağlanır. Şüphecilik 50 ve üstünde bugünkü gibi tam işler, 0'da yarısı kadar işler, arası düz artar.
- `Exaggeration` 0 olan lafta hiçbir şey değişmez; iftira, sır ve hazır fısıltılar birebir aynı kalmalıdır.
- Gözüyle kanıt gören ya da zaten inanan bu kuraldan etkilenmez.
- Reddeden kişi lafı yine anlatabilir; yayılma, güven ve yalan kuralları onu bugün "emin değil" olan kişi gibi görür. Karşı söz olmadığı için yalanlama üretmez.
- Karakter metninde bu hâl ayrı söylenir: duydu, ama inanılmayacak kadar abartılı buluyor. Saklama kuralları değişmez.
- Demoda bu cevap için ayrı bir cümle başlığı olur ("Yok artık, “{laf}” diyorlar! Olmaz öyle şey."), etiket alabilir.
- Eşikler sonuca bakılarak oynatılmaz; tuhaf sonuç ölçülüp yazılır.

Yazarken alınan kararlar (İş 22, yine öneri):
- Yeni enum değeri eklenmedi, reddeden de `Stance.Disbelieves` olur. Yayındaki sürümü kullanan oyunlar bu değeri zaten "inanmıyor" diye gösteriyor; yeni değer onların `switch` yapılarında karşılıksız kalırdı. İki hâl `WhatWouldSay` ile ayrılır: reddeden `SpeechKind.Claim`, aksine inanan `CounterClaim`, `Lie` ya da `Silence` verir.
- Motorun içinde savunma, yalan ve yalanlama artık duruşa değil, aksine inanıp inanmadığına bakar (`HoldsOpposite`). Reddeden bu kurallarda "emin değil" gibi davranır.
- Bir uyarı: 0.1.2 ile yazılmış ve yalnız `Stance.Undecided` durumunu ayıran oyun, abartılı lafı reddeden kişiye lafı kesinmiş gibi söyletir. README'deki örnek düzeltildi.
- Sınırın adı `RejectAt`, varsayılanı 100. Kayıt biçimi 2 oldu; biçim 1 okunur ve bu ayar varsayılanını alır.
- `Believability` iki yeni kuralı etkilemez; şüpheciliğin kendisine bakılır.
- Karakter metnine iki cümle eklendi (`FindsItImpossible`, `SaysItIsImpossible`). Kendi dilini yazmış oyun bunları çevirmezse İngilizce çıkar.
- Lafın hakkında olduğu köylü de reddederse aynı yeni başlıktan konuşur.

Sonuç (150 tohum, 10 gün, aynı laf; on köylüde ortalama):

| İnanılmazlık | İnanıyor | Emin değil | İnanmıyor |
|---|---:|---:|---:|
| 0 | 5,5 | 3,5 | 0 |
| 40 | 2,7 | 3,0 | 3,3 |
| 75 | 0,6 | 1,0 | 7,5 |

Kalan bir kişi Veli'dir: kimse birine kendi övgüsünü haber diye götürmez. 75'te yalnız Rüstem (150'de 79) ve Nazlı (5) inanıyor; emin olmayan yalnız Nazlı. 40'ta Cemal hep, Hatice ile Zeynep çoğunlukla, İdris yarıdan çok reddediyor. İftira, sır, hazır fısıltılar ve abartısız kendi laf eski sürümle 170 denemede birebir aynı çıktı.

### 23. Cümleyi yapay zekâ kursun
Proje sahibi (2026-12-28): hazır cümleler yerine cümleleri yapay zekâ kursun, çünkü "Veli peygamber olmuş diyorlar" yazılınca köylü "“Veli peygamber olmuş diyorlar” diyorlar" diyor.

Deneme (qwen3.5:4b): modele hazır cümleyi verip "kendi sözlerinle söyle" demek kötü sonuç verdi; dil bozuldu, bir cevabın anlamı tersine döndü ("kimse demiyor"). Lafı, köylünün tavrını (inanıyor, emin değil, inanmıyor) ve birkaç örnek söz vermek daha iyi: 16 cevabın 16'sı lafı taşıdı, çift "diyorlar" çıkmadı, cevap yaklaşık 2 saniye sürdü. Kalan kusurlar: örnekleri tekrarlama, ara sıra uydurma ("gördüm, kendisi yapmış") ve bozuk ek.

Aşağıdakiler Claude'un önerisidir:
- Ne söyleneceğini yine kod seçer. Model bağlıysa bir laf anlatan cevabın (`Sure`, `Unsure`, `Impossible`) cümlesini model kurar; modele yalnız laf, tavır, huy, hitap ve örnekler gider. İnanç, sır, yalan söylediği bilgisi gitmez.
- "Duymadım", "karışmam", kendisi hakkındaki laf ve yalanlama hazır cümleyle kalır. "Duymadım" diyen ile saklayan böylece ayırt edilemez.
- Model çalışırken "düşünüyor" görünür. Hata, boş ya da süzgeçten geçmeyen cevapta hazır cümle görünür; kullanıcı hata mesajı görmez.
- Süzgeç: bugünkü `Clean` kuralları, artı tanıklık iddiası ("gördüm") ve tavrın tersi reddedilir.
- Aynı gün, aynı köylü, aynı soru için cevap saklanır; model yeniden çağrılmaz.
- Yapay zekâ yokken de çift "diyorlar" olmamalı: ziyaretçinin lafının sonundaki "diyorlar", "diyolar", "deniyor", baştaki "They say" gibi aktarma sözü laf alınırken atılır. Lafın gerisi değişmez.

Uygulanan (iş 23, kararlar Claude'un önerisidir):
- İstek `ClaimVoice.cs`, iki dilin sözleri ve süzgeç kalıpları `VoiceWords.cs`, düğmelerin beklemesi ve saklanan cevaplar `SpokenAnswer.cs` içinde. Serbest konuşma aynı yolu kullanır. Modele giden metin yalnız köylü, soru, cevap ve dilden kurulur; `OpenText` gitmez.
- Örnekler köylünün huyuna, hitabına ve sırasına göre değişir. Konuları değirmendir; laf değirmenle ilgiliyse köprüdür. Örnek konusunun geçtiği cevap reddedilir.
- Süzgeç lafın kendi sözlerini saymaz. Emin olmadığında reddeder; o zaman hazır cümle görünür. "Bana Cemal söyledi" gibi uydurma kaynak da reddedilir.
- Cevap; köylü, soru, dil ve söylenecek şey aynı kaldıkça saklanır. Yani başka bir günde de aynı şeyi söyleyecekse model yeniden çağrılmaz. Model değişince saklananlar silinir. Başarısız cevap için model ancak düğmeye yeniden basılınca çağrılır.
- Soru açıkken başka köylü ya da gün seçilirse model 0,4 saniye sonra çağrılır; hızlı gezerken istek birikmez.
- Aktarma sözünü `Hearsay.cs` atar, bütün yollar `OwnRumor.Plain` üzerinden geçer. Söz ancak kalan metin tek başına cümleyse atılır (çekimli fiil ya da "Veli hırsız" gibi köylü adıyla başlayan kısa cümle). Emin olunmazsa laf olduğu gibi kalır: "Cemal'e hırsız diyorlar", "Küçük kıza Güneş derler". Böyle lafta "diyorlar" demeyen bir hazır cümle seçilir. Köylünün kendisi hakkındaki iyi lafta böyle bir cümle yoktur, orada tekrar çıkabilir.
- İnanan köylünün cevabında laftaki kadar olumsuzluk (yok, değil, yalan, -ma) olmalı; fazlası da eksiği de reddedilir. İnanmayan köylüde reddetme sözü aranmaz: yalnız inandığını ya da emin olmadığını söyleyen, bir de lafı düz tekrarlayan cevap elenir. "Emin değil" tavrında kararını açıkça vermiş cevap elenir.
- Gerçek deneme (qwen3.5:4b, üç laf, 2026-12-28): 22 cümlenin 16'sı süzgeçten geçti. Elenen 6'sı gerçekten bozuktu (kendi görmüş gibi konuşma, örnekteki değirmeni anlatma, lafı söylememe). Bu yüzden elenen cümlede model bir kez daha denenir, bağlantı hatasında denenmez.

### 24. Büyük köy
Proje sahibinin kararları (2026-12-28):
- Demoya 1000 kişilik bir köy eklenir; üst menüde dördüncü sekmedir ("Büyük köy"). On kişilik köy olduğu gibi kalır.
- Ziyaretçi bir kişi seçer, kendi lafını yazar ve yayılışını izler. Hazır üç laf da durur.
- Herkesin rastgele adı, huyu ve hanesi olur. Noktaya basınca adı, huyu, ailesi ve lafı kimden duyduğu görünür.

Deneme (1000 kişi, 250 hane, 10 mahalle, 3614 bağ, 40 gün, .NET): bir gün ortalama 2 ms'nin altında; köyün yarısı 13. günde, tamamı 30. günde duyuyor. Muhtar hakkında sıradan lafa 906, şaşırtıcı lafa 769, inanılmaz lafa 301 kişi inanıyor. İnanılmaz lafa en saf 72 kişinin %88'i, en şüpheci 69 kişinin hiçbiri inanmıyor.

Aşağıdakiler Claude'un önerisidir:
- Köy tohumdan üretilir, aynı tohum aynı köydür. "Yeni köy" düğmesi tohumu değiştirir.
- 40 gün; Oynat/Durdur ve gün çubuğu. Köy canvas'a çizilir, her nokta düşüncesine göre boyanır; renkler ve işaret adları on kişilik köyle aynıdır.
- Laf bir kişi hakkındadır: ziyaretçi haritadan ya da ad arayarak kişiyi seçer. İyi/kötü ve inanılmazlık on kişilik köydeki kartla seçilir. Hazır üç laf muhtar hakkındadır.
- Köylüyle konuşma, soru sorma ve yapay zekâ bu sekmede yoktur; modele hiçbir şey gitmez. (Kişiye soru sorma seçeneği proje sahibine sunuldu, seçilmedi.)
- Laf hep bütün köye ulaşıyor. Sönme kuralı ayrı bir motor işidir, burada yapılmaz.

Uygulanan (iş 24, kararlar Claude'un önerisidir):
- Köy `BigVillage.cs`, adlar ve aileler `BigVillageNames.cs`, günler `BigPlayer.cs`, sayfa `BigVillageView.razor`, sözler `BigWording.cs`, çizim `wwwroot/village.js` içinde. Köyün yapısı denemeyle birebir aynıdır; test aynı kurulumda aynı 906, 769 ve 301 sayısını arar.
- Demoda sayılar biraz farklıdır, çünkü lafı bir komşu değil ziyaretçi söyler.
- Hakkında laf çıkan kişi sayılara girmez, çünkü doğrusunu kendisi bilir.
- Adlar hane lakabıyla ayrılır ("Kara Demircinin Halil"); 1000 adın hepsi farklıdır ve İngilizce sayfada aynıdır. Haneler anne baba ve çocuk, yanlarında büyükanne ya da büyükbaba, ya da yaşlı çift ile evli çocuklarıdır.
- Lafı ilk duyan kişi hazır gelir, kişi panelinden değiştirilebilir. Laf ya da ilk duyan değişince günler baştan başlar.
- Günler gerektikçe tek tek hesaplanır ve saklanır. Haritada her düşüncenin ayrı işareti vardır, bilgilerin hepsi yazıyla da okunur.
- Karar (proje sahibi, 2026-12-28): hakkında kötü laf çıkan kişi büyük köyde de kendini savunur. "Yalan" der ve yalanlaması da yayılır, on kişilik köydeki kuralla aynı. İyi lafta savunma yoktur.

Uygulanan savunma (iş 25):
- Kural tek yerdedir: `OwnRumor.AddTo` lafı, yalanlamasını ve aralarındaki çelişkiyi motora ekler. İki köy de onu kullanır.
- Kişi lafı duymadan savunamaz. Muhtar 7 numaralı köyde 16. günde duyuyor, yalanlaması ertesi günden sonra yayılıyor.
- 40. günde sayılar (inanıyor / inanmıyor / emin değil / umursamıyor): sıradan 899 / 0 / 81 / 19, şaşırtıcı 755 / 107 / 118 / 19, inanılmaz 5 / 926 / 49 / 19. Yalanlama sırasıyla 18, 69 ve 997 kişiye ulaşıyor: insanlar inandıkları lafın yalanlamasını pek yaymıyor.
- Sayfa haritanın altında yalanlamanın kaç kişiye ulaştığını, kişi panelinde de kimin yalan dediğini ve günü yazar. Haritaya yeni çizgi eklenmedi.

### 25. Laf söner
Proje sahibinin kararları (2026-12-28):
- Laf iki sebeple söner: eskiyince ve herkes bilince. Kişinin anlatma hevesi günler geçtikçe azalır; aynı lafı birkaç kişiden duyan "herkes biliyor zaten" deyip bırakır.
- İlgi çeken laf uzun yaşar: konu kişi için önemliyse ve laf şaşırtıcıysa daha uzun anlatılır. Sıradan, umursanmayan laf çabuk ölür.
- Kural her yerde çalışır; motorda kendiliğinden açıktır. On kişilik köyün hikâyeleri de değişir ve yeniden ölçülür.

Bugün bir lafı bilen, bütün tanıdıklarına söyleyene kadar aynı istekle anlatır; bu yüzden 1000 kişilik köyde her laf herkese ulaşır.

Deneme (geçici kopya, yalnız eskime, büyük köy, 10 tohum, 40 gün, laf hakkında olduğu kişi savunmasız): heves pencere günü içinde doğrusal azalıp bitince laf ya 1-9 kişide ölüyor ya da köyün çoğuna ulaşıyor. Pencere = temel gün x (önem + abartı) / 50 alınınca temel 2'de sıradan laf 10 denemede 3 kez erken öldü, ötekilerde 591-804 kişiye ulaştı; inanılmaz laf bir kez öldü, ötekilerde 973 ve üstüne ulaştı. Temel 6 ve üstünde sönme neredeyse görünmüyor.

Aşağıdakiler Claude'un önerisidir:
- Anlatma şansı, bugünkü şansın heves yüzdesiyle çarpımıdır. Heves pencere içinde doğrusal azalır; lafı ilkinden sonra söyleyen her ayrı kişi hevesten sabit bir pay düşürür.
- Yaş, kişinin konuyu ilk duyduğu günden sayılır. Söylediğine sonradan inandıysa ya da kanıtı sonradan gördüyse o günden sayılır (`BeliefState.ConvincedOnDay`); o ana kadarki duyumlar tekrar payı da düşürmez (`HearingsBefore`). Yoksa lafı eskiden duymuş dürüst bir tanık gerçeği gördüğü gün susardı. Suçlamaya karşı çıkanın yaşı suçlamayı duyduğu günden başlar.
- Pencerenin temel günü ve tekrar payı `EngineSettings` içinde ayardır; kapatılabilir.
- Heves yalnız kendiliğinden anlatmayı etkiler. Soran olursa kişi lafı yine söyler; inanç, güven ve bildikleri değişmez.
- Kendini savunan (laf onun hakkında) ve çıkarı için yalan söyleyen hevesini kaybetmez; bunlar dedikodu değil, kendi işidir.
- Eski kayıt yüklenince kural kapalı gelir; yarım kalmış oyun eskisi gibi sürer.
- Temel gün ve pay, bir hikâye güzel çıksın diye değil, "bazı laflar söner, ilgi çekeni yayılır" isteğine göre seçilir; seçenekler ölçülüp yazılır.
- Büyük köyde sayfa, lafı ya da yalanlamasını kendiliğinden anlatabilecek kimse kalmayınca "Laf söndü" der (`KnowledgeWorld.MightTalk`). Hakkında konuşulan kişi de sayılır: o sayılmayınca 300 koşunun 6'sında yazı geri kayboldu, 1'inde lafı yeni biri duydu, çünkü yalanlamayı duyan onu başkasına anlatabiliyor. 2/20 ile, sayılınca iki ölçümde 500 koşunun 245'inde yazı çıktı, sonradan yeni duyan 0.

**Seçilen değerler: temel gün 3, tekrar payı 20 (proje sahibinin kararı, 2026-12-28; önce Claude'un önerisi 2/20 denendi).** Büyük köy, 40 gün, laf hakkında olduğu kişi kendini savunuyor. Hücrelerde lafı duyan kişi sayısı var: 10 denemenin kaçında 10'dan az kişide öldüğü, ötekilerde en az ve en çok.

| Temel gün / pay | Sıradan laf | Şaşırtıcı laf | İnanılmaz laf |
|---|---|---|---|
| kapalı | 0; 999 | 0; 999 | 0; 999 |
| 2 / 0 | 1; 941-970 | 1; 982-996 | 0; 993-998 |
| 2 / 20 | 1; 905-963 | 1; 984-995 | 0; 981-995 |
| 2 / 35 | 1; 781-908 | 1; 943-965 | 0; 963-978 |
| 3 / 0 | 1; 961-993 | 0; 996-999 | 0; 998-999 |
| **3 / 20** | 1; 969-988 | 0; 994-997 | 0; 994-999 |
| 3 / 35 | 1; 874-968 | 0; 977-988 | 0; 986-997 |
| 4 / 0 | 1; 988-996 | 0; 998-999 | 0; 998-999 |
| 4 / 20 | 1; 968-989 | 0; 986-996 | 0; 996-998 |
| 4 / 35 | 1; 966-978 | 0; 986-993 | 0; 988-995 |
| 6 / 0 | 0; 997-999 | 0; 998-999 | 0; 999 |
| 6 / 20 | 0; 989-997 | 0; 996-999 | 0; 997-999 |
| 6 / 35 | 0; 978-993 | 0; 989-998 | 0; 981-999 |

İki tabloda 2/20 ve 3/20 satırları son kuralla ölçüldü. Payı 20 ya da 35 olan öteki satırlar, inanmadan önceki duyumların da pay düşürdüğü önceki hâlden kaldı; yeni kural onları biraz yükseltir.

On deneme seçmeye yetmediği için pay 20 iken 100 denemeyle yeniden ölçüldü. Temel 2'de sıradan laf 16, şaşırtıcı 5, inanılmaz 3 denemede 10'dan az kişide öldü; ötekilerde ortanca 938, 988 ve 989 kişiye ulaştı. Temel 3'te ölenler 6, 3 ve 2, ötekilerde ortanca 980, 996 ve 997 kişi; bu yüzden sıradan lafla ilgi çeken laf arasındaki fark neredeyse kayboluyor. "Sıradan laf çabuk ölür, ilgi çeken yayılır" isteğini en açık temel 2 gösteriyor; proje sahibi lafların daha az öldüğü temel 3'ü seçti. Pay 0 ile 35 arasında laf ölümü değişmiyor, yalnız ulaşılan kişi azalıyor; 20'de kişi lafı, inandığından bu yana altıncı ayrı kişiden duyunca bırakır.

Laf ya baştan ölüyor ya da köyün çoğuna ulaşıyor; ortada kalan neredeyse yok (300 lafta temel 2'de 2, temel 3'te 0). Bunu değiştirmek için heves değil, kişinin günde kaç kişiyle konuştuğu gibi başka bir kural gerekir.

On kişilik köy, 150 deneme, son günün ortalaması (inanan / reddeden / haberi olmayan):

| Temel gün / pay | İftira | Sır | Nazlı'ya fısıltı |
|---|---|---|---|
| kapalı (eski) | 0,1 / 7,8 / 0,0 | 5,0 / 0,0 / 1,7 | 1,0 / 6,8 / 0,0 |
| 2 / 0 | 0,3 / 6,2 / 1,3 | 3,3 / 0,0 / 4,5 | 0,9 / 4,9 / 2,0 |
| 2 / 20 | 0,3 / 6,2 / 1,3 | 3,3 / 0,0 / 4,5 | 0,9 / 4,8 / 2,0 |
| 2 / 35 | 0,3 / 6,2 / 1,4 | 3,3 / 0,0 / 4,5 | 0,9 / 4,7 / 2,2 |
| 3 / 0 | 0,2 / 6,9 / 0,8 | 3,7 / 0,0 / 3,8 | 0,9 / 5,7 / 1,1 |
| **3 / 20** | 0,2 / 6,8 / 0,8 | 3,7 / 0,0 / 3,8 | 0,9 / 5,7 / 1,1 |
| 3 / 35 | 0,2 / 6,8 / 0,9 | 3,7 / 0,0 / 3,8 | 1,0 / 5,6 / 1,2 |
| 4 / 0 | 0,1 / 7,5 / 0,3 | 4,1 / 0,0 / 3,2 | 0,9 / 6,3 / 0,5 |
| 4 / 20 | 0,1 / 7,3 / 0,5 | 4,1 / 0,0 / 3,2 | 0,9 / 6,1 / 0,7 |
| 4 / 35 | 0,2 / 7,3 / 0,5 | 4,1 / 0,0 / 3,2 | 1,0 / 6,1 / 0,8 |
| 6 / 0 | 0,1 / 7,6 / 0,2 | 4,6 / 0,0 / 2,5 | 0,9 / 6,6 / 0,3 |
| 6 / 20 | 0,1 / 7,6 / 0,3 | 4,6 / 0,0 / 2,5 | 1,0 / 6,5 / 0,4 |
| 6 / 35 | 0,1 / 7,6 / 0,3 | 4,5 / 0,0 / 2,6 | 1,0 / 6,5 / 0,5 |

Üç hikâye de çalışıyor. Sır, 150 denemenin 3/20 ile 135'inde, 2/20 ile 120'sinde Asiye'ye dönüyor (eskiden hepsinde).

Büyük köyün hazır lafları 3/20 ile (sayfadaki köy, 999 kişi, 40. gün):

| Laf | Duyan | İnanan | Yalanlamayı duyan |
|---|---|---|---|
| Sıradan | 988 | 811 | 20 |
| Şaşırtıcı | 995 | 706 | 53 |
| İnanılmaz | 997 | 46 | 873 |

- Karar (proje sahibi, 2026-12-28): 2/20 denendikten sonra sönme yumuşatılır, varsayılan 3/20 olur. Laflar daha az ölür, on kişilik köyün hikâyeleri eskisine yaklaşır.
- README'deki haritalar ve grafik (`docs/images`) 7 numaralı köyün 3/20 ayarındaki hâlidir. Yayılma ya da inanma kuralı değişirse görseller ve yanlarındaki sayılar yeniden üretilmelidir; `BigVillageTests` 40. gün sayılarını tutar.

## 26. Ayar dosyası

- Karar (proje sahibi, 2026-12-28): Bütün motor ayarları bir settings dosyasında toplanır ve oradan kolayca değiştirilir.
- `EngineSettings.Parse` metni okur, `ToText` yazar. Motor yine diske dokunmaz, dosyayı oyun okur. Adı geçmeyen ayar varsayılanında kalır, yanlış satır numarasıyla söylenir.
- Demonun dosyası `samples/Lafebe.Demo/wwwroot/settings.txt`. Programın içinde değil sayfanın yanında durur, bu yüzden sayfayı yenilemek yeter. Motora yeni bir ayar eklenince bu dosyaya açıklamasıyla elle eklenir.
- Karar (proje sahibi, 2026-12-28): Hazır tipler ve köylülerin huy puanları da dosyadan okunur. `TraitSheet.Parse` okur; demonun dosyası `wwwroot/traits.txt`.
- Dosya program açılırken bir kez `VillageData.SetTraits` ile verilir, çünkü hangi köylünün hangi cümleyi söylediği huya bağlıdır. Testler dosyadaki sayılara değil koddaki sayılara (`Koy.md`) bakar.
- Karar (proje sahibi, 2026-12-28): İlişkiler de dosyadan okunur, sonra üçü birlikte 0.1.5 olur. `RelationshipSheet.Parse` kimin kiminle konuştuğunu, güveni, sevgiyi ve konunun önemini okur; demonun dosyası `wwwroot/relationships.txt`. Dosya bütün ilişkilerin yerine geçer, yazılmayan 50 olur.
- Halil'in dürüst olduğuna baştaki inanç dosyada yoktur, hikâyenin kendisidir. Büyük köyün huyları ve ilişkileri köy numarasından gelir.

## 27. Çeviri dosyası

- Karar (proje sahibi, 2026-12-28): Oyununa bağlayan kişi kendi statlarını koda değil dosyaya yazılan kurallarla huya çevirir. Önce bu dosya, sonra onu hazırlatan site sayfası yapılır. 0.1.5'ten ayrı bir sürümle çıkar.
- Karar (proje sahibi, 2026-12-28): Yeni ayar eklemek serbesttir, kullanıcıya ne işe yaradığı not düşülür.
- `StatSheet.Parse` kuralları okur, `TraitsOf` bir karakterin huylarını verir. Stat gruptan (sınıf, meslek, lonca) önce gelir. İki grup aynı huyu verirse alttaki satır geçerlidir.
- Eksik stat ya da aralık dışı sayı hatadır, yoksa bir yazım yanlışı herkesi sessizce ortalama yapar. Kuralı olmayan sınıf hata değildir; `ValuesOf` oyunun kendi sınıflarıyla karşılaştırması içindir. Büyük/küçük harf önemsizdir.
- Bir karakter her grupta tek değer alır. İki loncaya birden üye olmak istenirse yeni bir `TraitsOf` eklenir.
- Güç, can ve seviye huya çevrilmez; rehberdeki tablo bunu söyler.
- Karar (proje sahibi, 2026-12-28): Karakterin huyu oyun sırasında değişebilir (`GetTraits`, `SetTraits`). Motor her kararda o anki huya bakar; var olan inanç, güven ve sevgi değişmez.
