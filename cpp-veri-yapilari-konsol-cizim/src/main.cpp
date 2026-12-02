
/*
* @file main.cpp
* @description Programın giriş noktası. Menü, oyun döngüsü ve kullanıcı girişlerini yönetir.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe Özsaban] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/Canvas.hpp"
#include "../include/MainList.hpp"
#include "../include/ShapeList.hpp"
#include "../include/ShapeFactory.hpp"
#include "../include/Shape.hpp"
#include "../include/Rectangle.hpp" 
#include "../include/Triangle.hpp" 
#include "../include/Star.hpp" 

#include <iostream>
#include <fstream>
#include <cstdlib>
#include <ctime>
#include <windows.h> //  // Görsel düzen (imleç) işlemleri için kullandım

using namespace std;

// Menü ve listeyi ekranda düzgün hizalamak için imleci koordinata taşıyan fonksiyon
static void imlecKonumlandir(int x, int y) {
    COORD koordinat; 
    koordinat.X = x;
    koordinat.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), koordinat);
}

// Kullanıcıya o anki moda uygun tuşları gösteren fonksiyonum
void menuyuGoster(bool listeModu, int canvasRows) {
    imlecKonumlandir(0, canvasRows + 1); 
    if (listeModu) {
        cout << "ISLEMLER: (W/S) Gezinme - (F) Listeyi Ac - (C) Listeyi Yok Et - (K) Kaydet/Cikis \nKomutunuz: ";
    } else {
        cout << "ISLEMLER: (WASD) Hareket - (Q/E) Sekil Degistir - (C) Sekli Yok Et - (G) Geri Don \nKomutunuz: ";
    }
}

// Belirtilen aralıkta rastgele düğüm ve şekiller üreten fonksiyonum

void rastgeleOlustur(MainList& anaListe) {
    int anaDugumSayisi = ShapeFactory::rastgeleSayi(18, 22); 

    for (int i = 0; i < anaDugumSayisi; ++i) {
        ShapeList* yeniSekilListesi = new ShapeList();
        int sekilAdedi = ShapeFactory::rastgeleSayi(2, 7); 
        for (int j = 0; j < sekilAdedi; ++j) {
            // Factory sınıfı ile sınır kontrolü yapılmış rastgele şekil üretimini yapıyorum
            Shape* s = ShapeFactory::rastgeleSekilUret(CANVAS_COLS, CANVAS_ROWS);
            yeniSekilListesi->ekle(s);
        }
        anaListe.ekle(yeniSekilListesi);
    }
}


int main() {
    srand(time(0)); // Rastgelelik özelliği için kullandım
    
    // Başta ekranı temizliyorum
    system("cls"); 
    
    Canvas canvas;
    MainList anaListe;
    
    cout << "--- PROGRAM BASLATILIYOR ---" << endl;
    cout << "Rastgele Olusturulsun mu yoksa Dosyadan mi okunsun? (R/D): ";
    
    char secim;
    cin >> secim; // kullanıcıdan secim değişkenine r ya da d değerini alıyorum ona göre işlem yaptırıyorum
    
    if (secim == 'D' || secim == 'd') {
        anaListe.dosyadanYukle("kayit.txt");
        
        // Eğer dosya yoksa veya içi boşsa düğüm sayısı 0 döner.
        if (anaListe.getDugumSayisi() == 0) {
             cout << "\n[UYARI] 'kayit.txt' dosyasi bulunamadi veya ici bos!" << endl;
             cout << "Rastgele olusturmak isterseniz 'r' ye ve Enter'a basin: ";
             
             char subSecim;
             cin >> subSecim;
             
             if (subSecim == 'r' || subSecim == 'R') {
                 cout << "Rastgele veriler olusturuluyor..." << endl;
                 // Kullanıcı yazıyı görsün diye kısa bekleme 
                 Sleep(800); 
                 rastgeleOlustur(anaListe);
             } else {
                 cout << "Gecersiz secim. Program kapaniyor." << endl;
                 return 0;
             }
        } else {
            cout << "Dosya basariyla yuklendi. Baslatiliyor..." << endl;
            Sleep(800); // Kullanıcı yazıyı görsün diye kısa bekleme
        }
    } else { 
        // Rastgele Üretim Bloğu
        cout << "Rastgele veriler olusturuluyor..." << endl;
        Sleep(500);// Kullanıcı yazıyı görsün diye kısa bekleme
        rastgeleOlustur(anaListe);
    }
    
    bool listeModu = true;  // listemodu true ise Ana Liste false ise Şekil Listesi olur
    
    
    bool yenidenCiz = true; 

    
    while(true) {
        
        
        //  her döngüde ekranı temizliyoruz.
        system("cls");  
        
        canvas.clear();  // Hafızadaki buffer'ı temizletiyorum
        
        // Seçili olan listenin şekillerini Z değeri sırasına göre buffer a çizdiriyorum
        ShapeList* seciliListe = anaListe.getSuankiSekilListesi();
        if (seciliListe) {
            seciliListe->hepsiniCiz(canvas); 
        }
        
        canvas.print();  // bufferı ve arayüzü ekrana basan fonksiyonları çağırdım
        anaListe.yazdir(0, 0); 
        menuyuGoster(listeModu, CANVAS_ROWS);
        
        
        char tus;
        cin >> tus;

        // Çıkış ve Kayıt Kontrolünü yapan algoritmam
        if (tus == 'K' || tus == 'k') { 
            imlecKonumlandir(0, CANVAS_ROWS + 4);
            cout << "Dosyaniz kaydediliyor, lutfen bekleyin...   ";
            anaListe.dosyayaKaydet("kayit.txt");
            Sleep(1000);  // kullanıcı yazıyı görebilmesi için ekranı bekletiyorum
            cout << "\nKayit Basarili. Programdan cikiliyor.";
            return 0; 
        }
        
        
        if (listeModu) { 
            if (tus == 'W' || tus == 'w') { anaListe.yukariGit(); }
            else if (tus == 'S' || tus == 's') { anaListe.asagiGit(); }
            else if (tus == 'F' || tus == 'f') {
                // Seçili düğümün içine gir (Şekil listesine geç)
                ShapeList* secili = anaListe.getSuankiSekilListesi();
                if (secili && secili->getElemanSayisi() > 0) {
                    listeModu = false; 
                }
            }
            else if (tus == 'C' || tus == 'c') {
                anaListe.silSuanki();
            }
        } 
        
        else { 
            ShapeList* seciliListe = anaListe.getSuankiSekilListesi();
            Shape* seciliSekil = seciliListe ? seciliListe->getSuankiSekil() : nullptr;

            if (tus == 'G' || tus == 'g') {
                listeModu = true; 
            }
            else if (seciliListe) { 
                if (tus == 'Q' || tus == 'q') { seciliListe->oncekineGit(); }
                else if (tus == 'E' || tus == 'e') { seciliListe->sonrakineGit(); }
                
                else if (seciliSekil) {
                    
                    // Şekli hareket ettir, sınırdan taşarsa işlemi geri al mantığı ile oluşturduğum algoritma                                                                        
                    int eskiX = seciliSekil->getX();
                    int eskiY = seciliSekil->getY();
                    bool hareketIstegi = false;

                    if (tus == 'W' || tus == 'w') { seciliSekil->hareketEt(0, -1); hareketIstegi = true; }
                    else if (tus == 'S' || tus == 's') { seciliSekil->hareketEt(0, 1); hareketIstegi = true; }
                    else if (tus == 'A' || tus == 'a') { seciliSekil->hareketEt(-1, 0); hareketIstegi = true; }
                    else if (tus == 'D' || tus == 'd') { seciliSekil->hareketEt(1, 0); hareketIstegi = true; }
                    
                    if (hareketIstegi) {
                        // Eğer ekran dışına taşma varsa hareketi geri aldırdım
                        if (!seciliSekil->sigarMi(CANVAS_COLS, CANVAS_ROWS)) {
                            seciliSekil->setX(eskiX);
                            seciliSekil->setY(eskiY);
                        }
                        
                    }
                    
                    else if (tus == 'C' || tus == 'c') {
     // Şekli sildirdim. Eğer liste tamamen boşalırsa yani son şekil silindi ise, 
     //o ana düğümü de sil ve ana menüye dön.
                        if (seciliListe->seciliyiSil()) {
                            listeModu = true;     
                            anaListe.silSuanki(); 
                        }
                    }
                }
            }
        }
    }
    
    return 0;
}