
/*
* @file ShapeList.cpp
* @description Şekil düğümlerini tutan tek yönlü bağlı liste yapısının gövde kodları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date [21.11.2025]
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/ShapeList.hpp"
#include "../include/Canvas.hpp"

// Dugum yapısının kurucusunu burada tanımlıyorum.
ShapeList::Dugum::Dugum(Shape* s) : sekil(s), sonraki(nullptr) {}

// Liste Kurucusu
ShapeList::ShapeList() : ilk(nullptr), suanki(nullptr), elemanSayisi(0) {}

// Yıkıcı Metot
//  bellek yönetimi yapmamız gerektiği için liste silinirken içindeki şekilleri de tek tek bellekten siliyorum
ShapeList::~ShapeList() {
    Dugum* gecici = ilk;
    while (gecici) {
        Dugum* silinecek = gecici;
        gecici = gecici->sonraki;
        
        // Listeyi silerken içindeki şekil nesnelerini de siliyoruz
        if (silinecek->sekil) delete silinecek->sekil;
        delete silinecek;
    }
}

bool ShapeList::bosMu() const {
    return ilk == nullptr;
}

int ShapeList::getElemanSayisi() const {  // Arayüzde şekil sayısını göstermek için kullan fonksiyonum
    return elemanSayisi;
}

Shape* ShapeList::getSuankiSekil() const {
    return suanki ? suanki->sekil : nullptr;
}

//  EKLEME 
void ShapeList::ekle(Shape* s) {   // Yeni şekli listenin sonuna ekler
    Dugum* yeni = new Dugum(s);
    
    if (!ilk) {
        ilk = yeni;
        suanki = yeni; // İlk eleman eklenince otomatik seçilir
    } else {
        // Listenin sonuna kadar gider
        Dugum* tara = ilk;
        while (tara->sonraki) 
            tara = tara->sonraki;
        
        tara->sonraki = yeni;
    }
    elemanSayisi++;
}

//  SİLME 
// Seçili elemanı silen, bağları değiştiren ve belleği iade eden fonksiyonum
bool ShapeList::seciliyiSil() {
    if (!suanki) return (elemanSayisi == 0);

    Dugum* silinecek = suanki;
    Dugum* onceki = nullptr;
    Dugum* tara = ilk;

    // Silinecek düğümün öncekini bul
    while (tara && tara != suanki) {
        onceki = tara;
        tara = tara->sonraki;
    }

    // Bağları güncelledim
    if (!onceki) { 
        // Baştakini siliyorsak
        ilk = silinecek->sonraki;
        suanki = ilk; // Yeni ilki seçtim
    } else {
        // Aradan veya sondan siliyorsak
        onceki->sonraki = silinecek->sonraki;
        suanki = onceki; // Bir öncekini seç 
    }

    // Belleği temizledim
    if (silinecek->sekil) delete silinecek->sekil;
    delete silinecek;
    
    elemanSayisi--;

    return (elemanSayisi == 0);
}


//  GEZİNME Bölümü

void ShapeList::sonrakineGit() {
    if (suanki && suanki->sonraki)
        suanki = suanki->sonraki;
}

void ShapeList::oncekineGit() {          // Liste boşsa veya zaten baştaysak işlem yapma
    if (!ilk || suanki == ilk) return;

    Dugum* tara = ilk;
    while (tara->sonraki != suanki) 
        tara = tara->sonraki;
    
    suanki = tara;
}

// Şekilleri derinlik sırasına göre çizmek için geçici bir dizi üzerinde sıralama yapan fonksiyonum
void ShapeList::hepsiniCiz(Canvas& canvas) const {
    // Liste boşsa işlem yapma
    if (!ilk || elemanSayisi == 0) return;

    //  Şekilleri geçici bir diziye aldım
    Shape** dizi = new Shape*[elemanSayisi];
    
    Dugum* tara = ilk;
    for (int i = 0; i < elemanSayisi; ++i) {
        dizi[i] = tara->sekil;
        tara = tara->sonraki;
    }

    //  Z değerine göre sıralattım
    //  Çizim Önceliğini z değerine göre burada belirledim 
    for (int i = 0; i < elemanSayisi - 1; ++i) {
        for (int j = 0; j < elemanSayisi - 1 - i; ++j) {
            
            
            // Eğer dizide hatalı bir boşluk varsa program çökmesin atlasın diye
            if (dizi[j] == nullptr || dizi[j+1] == nullptr) continue;

            // Küçük Z arkada, Büyük Z önde mantığını burada belirledim
            if (dizi[j]->getZ() > dizi[j+1]->getZ()) {
                Shape* gecici = dizi[j];
                dizi[j] = dizi[j+1];
                dizi[j+1] = gecici;
            }
        }
    }

    //  Sırayla Çizdirdim
    for (int i = 0; i < elemanSayisi; ++i) {
        if (dizi[i]) 
            dizi[i]->ciz(canvas);
    }

    //  Geçici diziyi sildim
    delete[] dizi;
}

void ShapeList::dosyayaYaz(std::ofstream& dosya) const {
    dosya << elemanSayisi << "\n"; // kaç tane eleman sayısı olduğunu yazdırdım
    Dugum* tara = ilk;
    while (tara) {
        if (tara->sekil) {
            tara->sekil->dosyayaYaz(dosya); // Her şekile kendi verisini yazdırdım
            dosya << "\n";
        }
        tara = tara->sonraki;
    }
}