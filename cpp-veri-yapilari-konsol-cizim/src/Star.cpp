
/*
 * @file Star.cpp
* @description Yıldız çizim (baklava algoritması) ve kontrol fonksiyonları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/Star.hpp"
#include "../include/Canvas.hpp"

// Kurucu Metot Koordinat, Z ve Karakteri base class'a yollar, yüksekliği kendi tutar.

Star::Star(int x_, int y_, int yk_, int z_, char k_)
    : Shape(x_, y_, z_, k_), yukseklik(yk_) {}

Star::~Star() {}

// Dosya işlemleri için bu şeklin tip kodu: 3
int Star::getTip() const {
    return 3; // 3: Yıldız/Baklava
}

// Şeklin Canvas sınırları içinde kalıp kalmadığını kontrol eden metodum.
bool Star::sigarMi(int ekranGenislik, int ekranYukseklik) const {
    if (yukseklik <= 0) return false;
    
    int yariBoy = (yukseklik - 1) / 2;
    int ustY = y;
    int altY = y + yukseklik - 1;

    if (ustY < 0 || altY >= ekranYukseklik) return false;

    int maxGenislik = yariBoy;
    if (x - maxGenislik < 0 || x + maxGenislik >= ekranGenislik) return false;

    return true;
}

void Star::ciz(Canvas &canvas) {
    

    int orta = (yukseklik - 1) / 2;

    for (int i = 0; i < yukseklik; ++i) {
        int mesafe;
        
        // Tek sayı yükseklik için standart yıldız(baklava şekli)
        if (yukseklik % 2 != 0) {
            mesafe = (i <= orta) ? i : (yukseklik - 1 - i);
        } 
        // Çift sayı yükseklik için (ortada iki eşit satır olduğu için)
        else {
            int yarim = yukseklik / 2;
            if (i < yarim) mesafe = i;
            else mesafe = yukseklik - 1 - i;
        }
          
        // Çizimin X koordinatlarını merkez (x) ve mesafeye göre hesaplar.
        int sol = x - mesafe;
        int sag = x + mesafe;
        int yPos = y + i;

        for (int px = sol; px <= sag; ++px) {
            canvas.setPixel(px, yPos, karakter);
        }
    }
}
    // Dosyaya kaydetme: Tip kodu, koordinatlar, z değeri ve yükseklik kaydedilir.
void Star::dosyayaYaz(std::ostream& os) const {
    
    os << "3 " << x << " " << y << " " << z << " " << (int)karakter << " " << yukseklik;
}