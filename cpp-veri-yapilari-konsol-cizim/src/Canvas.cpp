
/*
* @file Canvas.cpp
* @description Buffer temizleme, piksel yazma ve ekrana basma implementasyonları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]-  mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#include "../include/Canvas.hpp"
#include <iostream>
#include <windows.h> // İmleç kontrolü (COORD, SetConsoleCursorPosition) için gerekli
#include <string>

using namespace std; 

// Konsol imlecini istenilen (x, y) koordinatına taşır.
// sadece bu dosyada geçerli olması için main.cpp ile karışmaması için static yaptım
static void imlecGit(int x, int y) {
    COORD coord;
    coord.X = x;
    coord.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), coord);
}

Canvas::Canvas() {   // kurucu nesne oluştuğu an ekranı temizler
    clear();
}


// Matrisin her hücresini boşluk (' ') karakteri ile doldurttum.
// Böylece eski çizimlerden kalan izler silinmiş olur.
void Canvas::clear() {
    for (int r = 0; r < CANVAS_ROWS; ++r)
        for (int c = 0; c < CANVAS_COLS; ++c)
            buffer[r][c] = ' ';
}

// Verilen koordinata karakteri yazan ve sınır kontrolü yapan fonksiyonum
void Canvas::setPixel(int x, int y, char c) {
    if (x >= 0 && x < CANVAS_COLS && y >= 0 && y < CANVAS_ROWS)
        buffer[y][x] = c;
}

// Buffer'ı ekrana basan fonksiyonum

void Canvas::print() const {
    //  İmleci en başa alıyorum ki ekranı silmek yerine üstüne yazabiliyim 
    imlecGit(0, 0);

    //  Bütün ekranı tek bir string değişkeninde topladım.
    // Bu sayede cout fonksiyonunu döngü içinde çok kez çağırmak yerine tek seferde çağırıyorum.
    string tumEkran = "";

    for (int r = 0; r < CANVAS_ROWS; ++r) {
        for (int c = 0; c < CANVAS_COLS; ++c) {
            tumEkran += buffer[r][c];
        }
        tumEkran += '\n'; // Satır sonuna gelince alt satıra geçmek için
    }

    // oluşturulan tüm metini tek seferde ekrana bas
    cout << tumEkran;

    //  imleci güvenli yere aldım ki menü yazıları düzgün görünsün
    imlecGit(0, CANVAS_ROWS); 
}