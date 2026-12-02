
/*
 * @file Triangle.cpp
* @description Üçgen çizim ve kontrol fonksiyonları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/Triangle.hpp"
#include "../include/Canvas.hpp"
#include <iostream>


// Kurucu Metot Base class kurucusunu çağırıp, genislik ve yukseklik değerlerini atadım

Triangle::Triangle(int x_, int y_, int yk_, int z_, char k_)
    : Shape(x_, y_, z_, k_), yukseklik(yk_) {}

Triangle::~Triangle() {}

// Dosya işlemleri için üçgenin tip kodunu 1 olarak döndürdüm.
int Triangle::getTip() const {
    return 1; // 1: Üçgen
}

// Ekrana sığıp sığmadığını kontrol eden metodum
bool Triangle::sigarMi(int ekranGenislik, int ekranYukseklik) const {
    if (yukseklik <= 0) return false;
    
    
    int altY = y + yukseklik - 1;
    if (y < 0 || altY >= ekranYukseklik) return false;

    // En geniş satırın yarı-genişliği = yukseklik - 1
    // Taban genişliği: (yukseklik - 1) kadar sağa ve sola açılır

    int yariGenislik = yukseklik - 1;
    int sol = x - yariGenislik;
    int sag = x + yariGenislik;

    if (sol < 0 || sag >= ekranGenislik) return false;

    return true;
}

// Canvas'a çizim yapan fonksiyonum
void Triangle::ciz(Canvas &canvas) {
   

    for (int i = 0; i < yukseklik; ++i) {
        int yPos = y + i;
        int yariGenislik = i; 
        
        int sol = x - yariGenislik;
        int sag = x + yariGenislik;

        for (int px = sol; px <= sag; ++px) {
            canvas.setPixel(px, yPos, karakter);
        }
    }


    
}

void Triangle::dosyayaYaz(std::ostream& os) const {
    
    os << "1 " << x << " " << y << " " << z << " " << (int)karakter << " " << yukseklik;
}