
/*
* @file Canvas.hpp
* @description Ekran çizim tamponunun (buffer) tanımlarını içerir.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]  -  mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef CANVAS_HPP
#define CANVAS_HPP

// Konsol ekranının boyutları (Satır x Sütun)
// Ödevdeki videoda belirtildiği gibi 25 satır ve 100 sütunluk bir alan kullandım.
const int CANVAS_ROWS = 25;
const int CANVAS_COLS = 100;

class Canvas {
private:

   // Ekranın hafızadaki görüntüsü için 2 Boyutlu Karakter Matrisi oluşturdum
    // Şekiller önce buraya çizilir, sonra topluca ekrana basılır

    char buffer[CANVAS_ROWS][CANVAS_COLS];

public:
    Canvas();
    void clear();  // Buffer'ı temizler Tüm matrisi boşluk karakteriyle doldurur

     // x -> sütun (0 .. CANVAS_COLS-1)
    // y -> satır  (0 .. CANVAS_ROWS-1)
    

    // Ekranda belirtilen noktaya bir karakter çizer. örneğin *,# gibi 
    //bunu x ve y parametreleri içinde yani ekran sınırları içinde yapar
    void setPixel(int x, int y, char c);

    void print() const; // Hafızadaki buffer'ı konsol ekranına basar.
};

#endif 