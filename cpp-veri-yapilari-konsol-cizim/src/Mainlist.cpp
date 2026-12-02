
/*
* @file MainList.cpp
* @description Ana listenin çift yönlü bağlantı mantığı ve konsola menü çizdirme işlemleri.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058] - mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/MainList.hpp"
#include "../include/ShapeList.hpp" 
#include "../include/ShapeFactory.hpp"

#include <iostream>
#include <iomanip>     // setw (hizalama) için gerekli
#include <windows.h>   // Konsolda imleç kontrolü için kullandım
#include <fstream>


using namespace std;

//  YARDIMCI FONKSİYON
// Bu fonksiyonu ekrana çizim yaparken imleci istediğimiz yere (x, y) 
// götürmek için kullanıyoruz.
static void imlecKonumlandir(int x, int y) {
    COORD koordinat; 
    koordinat.X = x;
    koordinat.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), koordinat);
}

// Kurucu Metot listeyi güvenli bir şekilde başlatıyorum.
// İlk başta listem boş olduğu için tüm pointerlar nullptr.

MainList::MainList() 
    : ilk(nullptr), son(nullptr), suanki(nullptr), dugumSayisi(0) {}

    // Yıkıcı Metot program kapanırken hafıza sızıntısı (memory leak) olmasın diye
// tüm düğümleri tek tek siliyorum.
MainList::~MainList() {
    hepsiniTemizle();
}

// Listenin içini tamamen boşaltan yardımcı fonksiyon.
// Hem ana düğümleri hem de onların içindeki "Şekil Listelerini" siliyorum.

void MainList::hepsiniTemizle() {
    Dugum* gecici = ilk;
    while (gecici) {
        Dugum* silinecek = gecici;
        gecici = gecici->sonraki;

        // Ana düğümü silmeden önce onun içindeki listeyi de silmem gerekiyor
        if (silinecek->sekilListesi) 
            delete silinecek->sekilListesi;
        
        delete silinecek;
    }
    ilk = son = suanki = nullptr;
    dugumSayisi = 0;
}

//  KONTROL FONKSİYONLARI 

// mevcut düğümün öncesinde veya sonrasında geçerli bir düğüm olup olmadığını denetledim
bool MainList::oncekiVarMi() const {
    return (suanki && suanki->onceki);
}

bool MainList::sonrakiVarMi() const {
    return (suanki && suanki->sonraki);
}

//sayfalama işlemi için gereken mevcut düğüm sırasını, listenin başından itibaren iterasyon yapılarak hesapladım.
int MainList::getSuankiIndeks() const {
    if (!suanki) return -1;
    
    int indeks = 0;
    Dugum* tara = ilk;
    while (tara && tara != suanki) {
        tara = tara->sonraki;
        indeks++;
    }
    return (tara) ? indeks : -1;
}

// Kutunun içine yazdırmak için o listede kaç şekil olduğunu döndürüyorum.
int MainList::getSuankiSekilSayisi() const {
    if (!suanki || !suanki->sekilListesi) return 0;
    
   
     return suanki->sekilListesi->getElemanSayisi();
    
    return 0; 
}

//  EKLEME VE SİLME Bölümü

void MainList::ekle(ShapeList* yeniListe) {
    Dugum* yeni = new Dugum(yeniListe);

    if (!ilk) {
        ilk = son = suanki = yeni;
    } else {
        son->sonraki = yeni;
        yeni->onceki = son;
        son = yeni;
    }
    dugumSayisi++;
}

// 'C' tuşuna basılınca veya içindeki son şekil silinince çağrılan fonksiyon.
void MainList::silSuanki() {
    if (!suanki) return;

    Dugum* silinecek = suanki;

    if (silinecek->onceki) 
        silinecek->onceki->sonraki = silinecek->sonraki;
    else 
        ilk = silinecek->sonraki;

    if (silinecek->sonraki) 
        silinecek->sonraki->onceki = silinecek->onceki;
    else 
        son = silinecek->onceki;

    if (silinecek->sonraki) 
        suanki = silinecek->sonraki;
    else if (silinecek->onceki) 
        suanki = silinecek->onceki;
    else 
        suanki = nullptr;

       // memory leak olmaması için belleği temizliyorum
    if (silinecek->sekilListesi) delete silinecek->sekilListesi;
    delete silinecek;

    dugumSayisi--;
}

//  GEZİNME Bölümü

// W ve S tuşlarıyla listede gezmek için pointerları kaydırıyorum
void MainList::yukariGit() {
    if (oncekiVarMi()) suanki = suanki->onceki;
}

void MainList::asagiGit() {
    if (sonrakiVarMi()) suanki = suanki->sonraki;
}

ShapeList* MainList::getSuankiSekilListesi() const {
    return suanki ? suanki->sekilListesi : nullptr;
}

int MainList::getDugumSayisi() const {
    return dugumSayisi;
}

//  Ekrana çizim Bölümü


void MainList::yazdir(int x, int y) const {
    const int SAYFA_BOYUTU = 6; // Her sayfada 6 kutu görünmesi için
    
    int seciliIndeks = getSuankiIndeks();
    if (seciliIndeks == -1) return;

    // Hangi sayfadayız kontrolü (6 lı sayfalar için)
    int sayfaNo = seciliIndeks / SAYFA_BOYUTU;
    int baslangicIndeks = sayfaNo * SAYFA_BOYUTU;

    // Başlangıç elemanına git
    Dugum* tara = ilk;
    for (int i = 0; i < baslangicIndeks; ++i) {
        if (tara) tara = tara->sonraki;
    }

    // bir sayfaya sadece 6 tane 2 yönlü bağlı liste (veya bitene kadar) çizmesi için 
    int satirKaydirma = 0;
    for (int i = 0; i < SAYFA_BOYUTU; ++i) {
        if (!tara) break;

        bool seciliMi = (tara == suanki);
        int adet = 0;
        if (tara->sekilListesi) adet = tara->sekilListesi->getElemanSayisi();

        
        imlecKonumlandir(x, y + satirKaydirma++);
        cout << "*********";
        if (i == 0 && sayfaNo > 0) cout << " (Yukari)"; // Üstte sayfa var uyarısı için Yukarı yazdırdım
        if (seciliMi) cout << " <---";

      
        imlecKonumlandir(x, y + satirKaydirma++);
        cout << "* " << setw(5) << adet << " *"; 
        if (seciliMi) cout << " <---";

        
        imlecKonumlandir(x, y + satirKaydirma++);
        cout << "*********";
        if (seciliMi) cout << " <---";

    
        satirKaydirma++; 
        
        tara = tara->sonraki;
    }
    
    // Altta sayfa devamı var ise Asagi yazması için
    if (tara != nullptr) {
         imlecKonumlandir(x, y + satirKaydirma);
         cout << " (Asagi)";
    }
}

// Ana listedeki tüm verileri dosyaya kaydediyoruz
void MainList::dosyayaKaydet(std::string dosyaAdi) const {
    ofstream dosya(dosyaAdi);
    if (!dosya.is_open()) return;  // Dosya açılamadıysa çık

     // İlk satırda ana düğüm sayısını yazıyoruz (çift yönlü listenin kaç elemanı olduğu)
    dosya << dugumSayisi << "\n"; 
    
    // Listenin başından sonuna kadar dolaştırdım
    Dugum* tara = ilk;
    while (tara) {
        if (tara->sekilListesi) {
            tara->sekilListesi->dosyayaYaz(dosya);  // Her şeklin tip, konum, boyut ve z bilgisi yazılıyor.
        } else {
            dosya << "0\n"; 
        }
        tara = tara->sonraki;
    }
    dosya.close(); 
}

// Dosyadan okurken önce eski listeyi temizliyorum, sonra sıfırdan kuruyorum.
void MainList::dosyadanYukle(std::string dosyaAdi) {
    hepsiniTemizle(); // Eski listeyi sildirdim
    ifstream dosya(dosyaAdi);
    if (!dosya.is_open()) return;

    int toplamDugum;
    dosya >> toplamDugum; // Ana düğüm sayısını okuttum

    for (int i = 0; i < toplamDugum; ++i) {
        int sekilSayisi;
        dosya >> sekilSayisi; // O listedeki şekil sayısını okuuttum

        ShapeList* yeniListe = new ShapeList();
        for (int j = 0; j < sekilSayisi; ++j) {
            int tip, x, y, z, kInt, b1, b2 = 0;
            dosya >> tip >> x >> y >> z >> kInt >> b1;
            if (tip == 2) dosya >> b2; // Dikdörtgen ise 2. boyutu da oku

            // ShapeFactory ile uygun türde şekil oluşturdum
            Shape* s = ShapeFactory::tipVeVeriIleUret(tip, x, y, z, (char)kInt, b1, b2);
            yeniListe->ekle(s);
        }
        ekle(yeniListe);
    }
    dosya.close();
}