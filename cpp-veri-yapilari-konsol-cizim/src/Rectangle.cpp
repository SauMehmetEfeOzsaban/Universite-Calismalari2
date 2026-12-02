
/*
 * @file Rectangle.cpp
* @description Dikdörtgen çizim ve kontrol fonksiyonları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/Rectangle.hpp"
#include "../include/Canvas.hpp"

// Kurucu Metot Base class kurucusunu çağırıp, genislik ve yukseklik değerlerini atadım
Rectangle::Rectangle(int x_, int y_, int g_, int yk_, int z_, char k_)
    : Shape(x_, y_, z_, k_), genislik(g_), yukseklik(yk_) {}

Rectangle::~Rectangle() {}

// Dosya işlemleri için Dikdörtgenin tip kodunu 2 olarak döndürdüm.
int Rectangle::getTip() const {
    return 2;  
}
// Şeklin  canvas sınırları içinde kalıp kalmadığını kontrol ettim.
bool Rectangle::sigarMi(int ekranGenislik, int ekranYukseklik) const {
    if (genislik <= 0 || yukseklik <= 0) return false;
    
    // Sol üst köşe kontrolü s ve y koordinatları 0 dan küçük olamayacağı için karar yapısı oluşturdum
    if (x < 0 || y < 0) return false;
    
   // Sağ alt köşenin sınırları aşmadığından emin oldum
    if (x + genislik > ekranGenislik) return false;
    if (y + yukseklik > ekranYukseklik) return false;
    
    return true;
}

void Rectangle::ciz(Canvas &canvas) {
    // İç içe iki döngü kullanarak belirlenen genişlik ve yükseklik kadar karakter bastım.
    
    for (int i = 0; i < yukseklik; ++i) {
        for (int j = 0; j < genislik; ++j) {
            
            canvas.setPixel(x + j, y + i, karakter);
        }
    }
}
// Tip kodu, koordinatlar ve boyutları kaydettim.
void Rectangle::dosyayaYaz(std::ostream& os) const {
    
    os << "2 " << x << " " << y << " " << z << " " << (int)karakter << " " << genislik << " " << yukseklik;
}