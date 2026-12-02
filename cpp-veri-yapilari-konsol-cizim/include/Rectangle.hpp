
/*
* @file Rectangle.hpp
* @description Dikdörtgen çizim ve kontrol metodları tanımı
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef RECTANGLE_HPP
#define RECTANGLE_HPP

#include "Shape.hpp"  // Dikdörtgen, Shape sınıfından özellik alacağı için (kalıtım) dahil ettim.

class Rectangle : public Shape {
private:
// Dikdörtgenin kendine özel boyutları için değişkenler 
    int genislik;
    int yukseklik;

public:
// Kurucu metot Gerekli tüm bilgileri Shape'e yolladım ve kendi boyutlarımı aldım.
    Rectangle(int x, int y, int genislik, int yukseklik, int z, char k);
    virtual ~Rectangle();

    // Dikdörtgenin sınırlara sığıp sığmadığını kontrol etmek için yaptım.
    bool sigarMi(int ekranGenislik, int ekranYukseklik) const override;
    // Dikdörtgeni çizen fonksiyonum
    void ciz(Canvas &canvas) override;
    
    int getTip() const override;
// Dikdörtgenin tüm verilerini dosyaya yazmak için metodum
    void dosyayaYaz(std::ostream& os) const override;
};

#endif