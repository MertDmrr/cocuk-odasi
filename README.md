# Çocuk Odası

**In English:** a 3D shape-sorting game for young children, made with Unity 6. You move the child's hands with the mouse and drop animal pieces into the matching holes.

**▶ Tarayıcıda oyna:** https://mertdmrr.github.io/cocuk-odasi/

Unity 3D ile yapılmış, küçük çocuklar için bir şekil yerleştirme oyunu. Oyun, koltukta oturan bir çocuğun gözünden sade bir çocuk odasında geçer. Oyuncu çocuğun ellerini fareyle yönetir ve masadaki hayvan parçalarını şekil kutusundaki doğru deliğe yerleştirir. Doğru deliğe bırakılan parça kutunun içine iner, konfeti ve alkış sesiyle kutlanır. Yanlış yere bırakılan parça titreyip masadaki yerine geri döner. Beş parçanın hepsi yerleşince "Aferin!" tabelası çıkar.

Parçalar, [Çocuk Bulmacası](https://github.com/MertDmrr/cocuk-bulmacasi) oyunundaki hayvanlardır: ahtapot, balık, kaplumbağa, uğur böceği ve kelebek.

## Nasıl oynanır

| Hareket | Ne olur |
|---|---|
| Fareyi masanın üstünde gezdir | Fare ekranın sağındaysa sağ el, solundaysa sol el uzanır |
| Parçanın üstüne basılı tut | El parçayı tutar ve kaldırır |
| Kutudaki doğru deliğin üstünde bırak | Parça deliğe oturur ve kutunun içine iner |
| Yanlış yerde bırak | Parça titreyip masadaki yerine döner |

## Ana Menü

- **START:** oyunu başlatır
- **Ses butonu:** tüm sesleri açar ya da kapatır, seçim kaydedilir
- **EXIT:** oyundan çıkar

Oyun sırasında sol üstteki ev butonu ana menüye döner. Oyun bitince çıkan panelden oyun tekrar oynanabilir ya da ana menüye dönülebilir.

## Modeller

Odadaki her şey Blender'da modellendi ve kaplandı. Modeller ayrı ayrı FBX olarak `Assets/Modeller` klasöründedir, `Tum_Sahne.fbx` hepsini odadaki yerleriyle birlikte içerir.

| Model | Açıklama |
|---|---|
| Zemin, Duvarlar, Pencere, Halı | Ahşap kaplamalı zemin, sarı ve nane yeşili duvarlar, gökkuşağı halı |
| Koltuk, Masa | Çocuğun oturduğu koltuk ve önündeki alçak masa |
| Şekil Kutusu | Beş hayvanın şeklinde delikleri olan tahta kutu |
| Parçalar | Çocuk Bulmacası görselleriyle kaplı beş tahta yapboz parçası |
| Kollar | Çocuğun kolları ve elleri, omuzdan döner |
| Top, Ahtapot | Odadaki kaplamalı plaj topu ve süs ahtapot |

Blender kaynak dosyası ve kaplamalar `BlenderKaynak` klasöründedir.

## Scriptler

| Script | Görevi |
|---|---|
| `ElKontrol.cs` | Kolları fareyle yönetir, parçayı tutar, bırakınca doğru/yanlış kontrolü yapar |
| `Parca.cs` | Her parçanın hedef deliği, deliğe inme ve geri dönme animasyonları |
| `OyunYoneticisi.cs` | Yerleşen parçaları sayar, sesleri ve konfetiyi çalar, bitince "Aferin!" panelini açar |
| `AnaMenuYoneticisi.cs` | Oyna, ses aç/kapat ve çıkış butonları |

## Projeyi açma

1. Unity Hub ile **Unity 6000.2.11f1** sürümünde projeyi açın.
2. `Assets/Scenes/AnaMenu.unity` sahnesini açıp **Play**'e basın.

Proje URP 3D kullanır. Fare kontrolü yeni **Input System** paketiyle yapılır (`Project Settings → Player → Active Input Handling`: Input System Package).

Sahne sırası (Build Settings): `AnaMenu`, `Oyun`

---

Hazırlayan: Mert Demir (yapay zekâ destekli: Claude, MCP for Unity)
