
/*
* @file ShapeFactory.cpp
* @description Rastgele şekil üretim ve sınır kontrolü mantığı.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/ShapeFactory.hpp"
#include "../include/Rectangle.hpp"
#include "../include/Triangle.hpp"
#include "../include/Star.hpp"

#include <cstdlib> // rand, srand için gerekli
#include <ctime>   // time için gerekli

// Verilen aralıkta (min ve max dahil) rastgele bir tam sayı ürettim
int ShapeFactory::rastgeleSayi(int min, int max) {
    if (min > max) return min; 
    return min + rand() % (max - min + 1);
}

// Çizim karakterlerini belirlediğim havuzdan rastgele bir karakter seçtim
char ShapeFactory::rastgeleKarakter() {
    static const char karakterler[] = {'#', '+', '*', 'o', '@', '%', '&', '='};
    int index = rastgeleSayi(0, 7);
    return karakterler[index];
}

// Rastgele şekil üretme fonksiyonum
Shape* ShapeFactory::rastgeleSekilUret(int ekranGenislik, int ekranYukseklik) {
    // 0=Triangle, 1=Rectangle, 2=Star olmak üzere rastgele bir tip seçtim
    int tip = rastgeleSayi(0, 2);

    // Z değerini öncelik için 0-9 arası rastgele atadım
    int z = rastgeleSayi(0, 9);

    // Çizim karakterini rastgele atadım
    char k = rastgeleKarakter();
    
    Shape* yeniSekil = nullptr;

    // Arayüzün sol tarafındaki menünün üzerine şekil çizilmemesi için 
    // başlangıç X koordinatına 20 birimlik bir pay ekledim.
    // Bu sayede üretilen şekiller sol paneldeki listelerin üstüne binmeyecek.
    const int MENU_PAYI = 20;

    if (tip == 0) { // TRIANGLE (Üçgen)
        int yukseklik = rastgeleSayi(3, 7);
        
        // Üçgenin genişliği yüksekliğe bağlı olduğu için yarı genişliği hesapladım
        int yariGenislik = yukseklik - 1;
        
        // X Koordinatı (Merkez Noktası):
        // Sol sınır: Menüye girmesin diye pay + yarı genişlik kadar öteledim
        int minX = MENU_PAYI + yariGenislik;
        // Sağ sınır: Ekran dışına taşmasın diye genişliği düştüm
        int maxX = ekranGenislik - yariGenislik - 1;

        // Y Koordinatı: Aşağı taşmasın diye yükseklik kadar pay bıraktım
        int maxY = ekranYukseklik - yukseklik;
        
        // Ekran çok küçükse hata vermesin diye kontrol koydum
        if (minX > maxX) minX = maxX; 

        int x = rastgeleSayi(minX, maxX);
        int y = rastgeleSayi(0, maxY);
        
        yeniSekil = new Triangle(x, y, yukseklik, z, k);
    }
    else if (tip == 1) { // RECTANGLE (Dikdörtgen)
        int genislik = rastgeleSayi(3, 10);
        int yukseklik = rastgeleSayi(3, 7);
        
        // Dikdörtgen sol üst köşeden referans aldığı için hesabı ona göre yaptım
        int minX = MENU_PAYI;
        int maxX = ekranGenislik - genislik; // Genişlik kadar geriden başlattım ki taşmasın

        int maxY = ekranYukseklik - yukseklik;

        if (minX > maxX) minX = maxX;

        int x = rastgeleSayi(minX, maxX);
        int y = rastgeleSayi(0, maxY);
        
        yeniSekil = new Rectangle(x, y, genislik, yukseklik, z, k);
    }
    else { // STAR (Yıldız/Baklava)
        int yukseklik = rastgeleSayi(3, 7);
        
        // Baklavanın yarı genişliğini hesapladım
        int yariGenislik = (yukseklik - 1) / 2;
        
        // Yıldız merkezden referans aldığı için sağa sola taşma paylarını hesapladım
        int minX = MENU_PAYI + yariGenislik;
        int maxX = ekranGenislik - yariGenislik - 1;
        
        int maxY = ekranYukseklik - yukseklik;

        if (minX > maxX) minX = maxX;

        int x = rastgeleSayi(minX, maxX);
        int y = rastgeleSayi(0, maxY);
        
        yeniSekil = new Star(x, y, yukseklik, z, k);
    }

    return yeniSekil;
}

// Dosyadan okuma sırasında, okunan tip ve verilerle doğru şekli ürettim
Shape* ShapeFactory::tipVeVeriIleUret(int tip, int x, int y, int z, char k, int boyut1, int boyut2) {
    if (tip == 1) return new Triangle(x, y, boyut1, z, k);      // Tip 1: Üçgen
    if (tip == 2) return new Rectangle(x, y, boyut1, boyut2, z, k); // Tip 2: Dikdörtgen
    if (tip == 3) return new Star(x, y, boyut1, z, k);          // Tip 3: Yıldız
    return nullptr;
}