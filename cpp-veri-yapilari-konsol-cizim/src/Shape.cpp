
/*
* @file Shape.cpp
* @description Temel şekil sınıfının implementasyonu.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/Shape.hpp"

// Kurucu Metot ile başlangıç değerlerini atadım
Shape::Shape(int x_, int y_, int z_, char k)
    : x(x_), y(y_), z(z_), karakter(k) {}

Shape::~Shape() {}

// erişim metotlarını oluşturdum
int Shape::getX() const 
{ return x; }

int Shape::getY() const
 { return y; }

int Shape::getZ() const
 { return z; }

char Shape::getKarakter() const
 { return karakter; }

// yazma metodlarını oluşturdum
void Shape::setX(int yeniX) { x = yeniX; }
void Shape::setY(int yeniY) { y = yeniY; }
void Shape::setZ(int yeniZ) { z = yeniZ; }
void Shape::setKarakter(char k) { karakter = k; }

// Koordinatların üzerine ekleme yaparak hareket sağladım.
void Shape::hareketEt(int dx, int dy) {
    x += dx;
    y += dy;
}