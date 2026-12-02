
/*
* @file ShapeList.hpp
* @description Şekil düğümlerini tutan tek yönlü bağlı liste yapısının sınıf tanımları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef SHAPELIST_HPP
#define SHAPELIST_HPP
#include <fstream>  // Dosya işlemleri için gerekli
#include "Shape.hpp"
class Canvas; 

class ShapeList {
private:

    // İç listede Tek Yönlü Bağlı Liste yapısı kurdum
    struct Dugum {
        Shape* sekil;  // Şeklin kendisi
        Dugum* sonraki;  // Bir sonraki elemana giden işaretçi
        // Kurucu
        Dugum(Shape* s);
    };

    Dugum* ilk;      // head
    Dugum* suanki;   // Üzerinde işlem yapılan seçili düğüm
    int elemanSayisi; // Listenin boyutunu her seferinde saymamak için değişkende tutuyorum.

public:
    ShapeList();
    ~ShapeList();

    //   Kontrol 
    bool bosMu() const;
    int getElemanSayisi() const; // MainList menüde göstermek için bunu çağıracak.
    Shape* getSuankiSekil() const;
    
    //   Ekleme 
    void ekle(Shape* s); // Yeni gelen şekli listenin sonuna ekler.

    //  Silme (C tuşu)
    // Seçili şekli siler. Eğer liste tamamen boşalırsa 'true' döndürür.
    bool seciliyiSil();  

    //  Gezinme (Videodaki Q/E tuşları için)
    void sonrakineGit(); 
    void oncekineGit();  

    //  Çizim (z değerine göre sıralı) 
    void hepsiniCiz(Canvas& canvas) const;

    // Listenin içeriğini dosyaya yazmak için
    void dosyayaYaz(std::ofstream& dosya) const;

};

#endif 