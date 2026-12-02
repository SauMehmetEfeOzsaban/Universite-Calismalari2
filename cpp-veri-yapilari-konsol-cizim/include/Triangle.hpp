
/*
* @file Triangle.hpp
* @description Üçgen sınıfı tanımları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef TRIANGLE_HPP
#define TRIANGLE_HPP

#include "Shape.hpp"  // Shape'ten türetiyoruz, polimorfizm için.

class Triangle : public Shape {
private:
    int yukseklik; // Üçgenin sadece yüksekliğini alıyoruz, genişliği yüksekliğe göre hesaplanıyor.

public:
    Triangle(int x, int y, int yukseklik, int z, char k);
    virtual ~Triangle();
 // Ekrana sığıp sığmadığını kontrol eden metodum 
    bool sigarMi(int ekranGenislik, int ekranYukseklik) const override;
    // Canvas üzerine çizen metodum
    void ciz(Canvas &canvas) override;
    // Tip dönüşü: 1 = Triangle
    int getTip() const override;
    // Nesneyi dosyaya yazan metod
    void dosyayaYaz(std::ostream& os) const override;
};

#endif