
/*
* @file Shape.hpp
* @description Temel şekil sınıfının tanımlar.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef SHAPE_HPP
#define SHAPE_HPP
#include <iostream>

// Canvas sınıfını haber veriyoruz 
class Canvas;

class Shape {
protected:
    int x; // Şeklin sol üst köşe veya merkez koordinatları
    int y;
    int z;           // Çizim derinliği (Öncelik sırası için)
    char karakter;   // Şekli oluşturan sembol (*, #, + gibi karakterler için)

public:
    Shape(int x, int y, int z, char k);
    virtual ~Shape(); // Türetilen sınıfların düzgün silinmesi için sanal yıkıcı oluşturdum

    // Okuma Metotları
    int getX() const;
    int getY() const;
    int getZ() const;
    char getKarakter() const;

    //  yazma  metotları
    void setX(int yeniX);
    void setY(int yeniY);
    void setZ(int yeniZ);
    void setKarakter(char k);

    // Şekli verilen miktarda kaydıran metod
    virtual void hareketEt(int dx, int dy);

    
    
    // Şekil belirtilen ekran boyutlarına sığıyor mu kontrolü metodu
    virtual bool sigarMi(int ekranGenislik, int ekranYukseklik) const = 0;

    // Şekli Canvas  üzerine çizizilmesi için metod
    virtual void ciz(Canvas &canvas) = 0;

    // Dosya işlemleri için tip belirteci (Örn: 1=Üçgen, 2=Dikdörtgen)
    virtual int getTip() const = 0;

    // Şeklin özelliklerini dosyaya yazdırdığım metod
    virtual void dosyayaYaz(std::ostream& os) const = 0;
};

#endif 