# Aptek İdarəetmə Sistemi

C# Windows Forms ilə hazırlanmış sadə dərs layihəsi.

## Funksiyalar

- Dərman adı, qiyməti və stok sayını daxil edərək yeni dərman əlavə etmək.
- Eyni adlı dərmanın təkrar əlavə edilməsinin qarşısını almaq.
- Dərmanları `DataGridView` cədvəlində göstərmək.
- Seçilmiş dərmanı siyahıdan silmək.
- Dərman seçərək satış etmək.
- Satış zamanı stok sayını avtomatik azaltmaq.
- Stokda kifayət qədər məhsul olmadıqda xəbərdarlıq göstərmək.
- Satış tarixçəsini və ümumi satış məbləğini göstərmək.
- Stok və satış tarixçəsindən ibarət hesabatı `.txt` faylı kimi saxlamaq.

## İşə salmaq

1. Windows-da Visual Studio 2022 açın.
2. `AptekIdareetme.sln` faylını açın.
3. Visual Studio tələb edərsə, `.NET 8.0 SDK` və Windows Forms komponentlərini quraşdırın.
4. `F5` düyməsi ilə proqramı başladın.

Layihə `net8.0-windows` hədəfləyir. Linux və macOS-da Windows Forms proqramı işə salınmır.

## İstifadə qaydası

1. Dərmanın adını, qiymətini və stok sayını daxil edin.
2. **Dərmanı əlavə et** düyməsinə basın.
3. Satış bölməsində dərmanı seçin və satılacaq sayını yazın.
4. **Satışı təsdiqlə** düyməsinə basın.
5. Satış tarixçəsi və ümumi məbləğ sağ tərəfdə görünəcək.
6. **Hesabatı TXT kimi saxla** düyməsi ilə stok və satış məlumatlarını fayla yazın.

Qiymət xanasına kompüterinizin regional ayarına uyğun onluq ayırıcıdan istifadə edərək rəqəm daxil edin (məsələn, `2,50`).

## Vacib qeyd

Bu, dərsdə keçilən Windows Forms elementləri, `if/else`, dövrlər, `Convert`, `MessageBox`, `DataGridView`, `ComboBox`, `ListBox`, `SaveFileDialog` və `File.WriteAllText` əsasında qurulmuş tədris layihəsidir. Məlumatlar proqram bağlandıqdan sonra avtomatik bərpa edilmir; bağlamazdan əvvəl hesabatı TXT faylına yadda saxlamaq lazımdır. Verilənlər bazası və real aptek əməliyyatları üçün uyğun deyil.
