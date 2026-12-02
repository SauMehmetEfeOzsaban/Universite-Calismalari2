
/*
* @file MainList.hpp
* @description Çift Yönlü Bağlı Liste yapısının ve arayüz çizim fonksiyonlarının tanımları.
* @course 1. Öğretim B Grubu
* @assignment 1. Ödev
* @date 21.11.2025
* @author [Mehmet Efe ÖZSABAN] - [B241210058]- mehmet.ozsaban@ogr.sakarya.edu.tr
*/

#ifndef MAINLIST_HPP
#define MAINLIST_HPP
#include <string>


class ShapeList;

class MainList {
private:

// Ana liste çift yönlü olacağı için onceki ve sonraki pointerlarını koydum.
    struct Dugum {
        ShapeList* sekilListesi;  // Her düğüm, içinde başka bir bağlı liste tutuyor
        Dugum* onceki;
        Dugum* sonraki;


          // Düğüm oluşturulduğunda pointerların boşta kalmaması için nullptr atadım.
        Dugum(ShapeList* liste = nullptr) 
            : sekilListesi(liste), onceki(nullptr), sonraki(nullptr) {}
    };

    Dugum* ilk;
    Dugum* son;
    Dugum* suanki;  // Kullanıcının o an seçili tuttuğu düğüm
    int dugumSayisi;  // Listenin boyutunu her seferinde saymamak için burada tutuyorum

    void hepsiniTemizle();

public:
    MainList();
    ~MainList();

    MainList(const MainList&) = delete;
    MainList& operator=(const MainList&) = delete;

    //  Temel İşlemler 
    void ekle(ShapeList* yeniListe);  // Yeni bir ana düğüm ekler
    void silSuanki();   //  seçili olanı siler
    
    //  Gezinme bölümüm

    // W ve S tuşlarıyla ana listede yukarı aşağı gezmek için
    void yukariGit();
    void asagiGit();

    //  Bilgi ve Kontrol bölümüm

    // Çizim yaparken o anki düğümün içindeki şekil listesine ihtiyacım olacağı için
    ShapeList* getSuankiSekilListesi() const;
    int getDugumSayisi() const;
    

    // Arayüzde sınır kontrolü yapmak için metodlarım

    bool oncekiVarMi() const;   
    bool sonrakiVarMi() const;  

    // Ekrana menüyü çizerken hangi sırada olduğumu bilmem gerektiği için
    int getSuankiIndeks() const;       
    int getSuankiSekilSayisi() const;  
    
    
    // Listenin sol tarafındaki 2 yönlü bağlı listelerin kutulu halini basar.
    void yazdir(int x, int y) const;

    // Dosya işlemleri: std::string kullanarak dosya adını alıyorum.
   void dosyayaKaydet(std::string dosyaAdi) const;
   void dosyadanYukle(std::string dosyaAdi);
};

#endif