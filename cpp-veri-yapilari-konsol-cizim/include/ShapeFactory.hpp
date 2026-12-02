
/*
* @file ShapeFactory.hpp
* @description Şekil üretim fabrikası sınıf tanımları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef SHAPEFACTORY_HPP
#define SHAPEFACTORY_HPP


#include "Shape.hpp"
#include "Triangle.hpp"
#include "Rectangle.hpp"
#include "Star.hpp"


class ShapeFactory {
public:
    // Rastgele bir Shape üretip (Üçgen/Dikdörtgen/Yıldız) pointerını döndürür.
    // Şekillerin sınır dışına taşmaması için ekran boyutlarını parametre olarak aldım.
    static Shape* rastgeleSekilUret(int genislik, int yukseklik);

    // Rastgele sayı ve karakter üretimi için yardımcı metotlar.
    static char rastgeleKarakter();
    static int rastgeleSayi(int min, int max);

    // Dosyadan yükleme sırasında, okunan tip ve verilerle doğru şekli ürettim.
    static Shape* tipVeVeriIleUret(int tip, int x, int y, int z, char k, int boyut1, int boyut2);

private:
    
};

#endif 