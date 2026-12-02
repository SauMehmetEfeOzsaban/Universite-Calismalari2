
/*
 @file Star.hpp
* @description Yıldız (Baklava) sınıfı tanımları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef STAR_HPP
#define STAR_HPP

#include "Shape.hpp"  // Shape'ten türetiyoruz, polimorfizm için.

class Star : public Shape {
private:
    int yukseklik; // Baklava şekli (yıldız) için tek boyut yeterlidir bu boyutta hem genişlik hem yükseklik saklı

public:
   // Kurucu metot gerekli tüm bilgileri base classa ve kendine iletiyor.
    Star(int x, int y, int yukseklik, int z, char k);
    virtual ~Star();

    // Şekil sınır dışına taşıyor mu kontrolünü yapmak için metod oluşturdum
   bool sigarMi(int ekranGenislik, int ekranYukseklik) const override;
   // Şekli Canvas üzerine çizdirdiğim metod
    void ciz(Canvas &canvas) override;

    int getTip() const override;
  // Şekil verilerini dosyaya yazan metod
    void dosyayaYaz(std::ostream& os) const override;
};

#endif