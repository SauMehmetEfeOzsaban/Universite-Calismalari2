package sehir.simulasyon;

import java.util.ArrayList; // Listeleri kullanabilmek için  ArrayList kütüphanesini projeye dahil ettim
import java.util.List; //  List  kullanabilmek için bu kütüphaneyi de ekledim

/** * * @author Mehmet Efe ÖZSABAN - mehmet.ozsaban@ogr.sakarya.edu.tr -   B241210058
 * @since 12 Nisan 2026 
 * * Mahalle verilerini ve içerisinde yaşayan Kişi nesnelerinin güncel listesini saklayan, 
 * dinamik nüfus yönetiminin yapıldığı veri sınıfıdır.
 * */

public class Mahalle { 
    
    private String ad; // Mahallenin adını tutacağım değişken 
    private int nufus; // Mahallenin nüfusunu tutacağım değişken
    private List<Kisi> kisiler; // Mahallede yaşayanları tutmak için bu listeyi oluşturdum

    public Mahalle(String ad, int nufus) {
        this.ad = ad; // Parametre olarak gelen Faker adını bu sınıftaki ad değişkenine atadım
        this.nufus = nufus; // Hesaplanarak gelen nüfusu bu sınıftaki nüfus değişkenine atadım
        
        this.kisiler = new ArrayList<>(); // burada liste için bellekte yer açtım
    } 

    public void kisiEkle(Kisi yeniKisi) { 
        this.kisiler.add(yeniKisi); // Ana döngüde üretilen kişileri mahallenin listesine dahil ediyorum
    } 

    public void nufusuGuncelle(int yeniNufus) { 
        this.nufus = yeniNufus; // Hesaplanan yeni nüfus değerini mahalle değişkenine aktarıyorum
    } 

    public void turSonuYaslandir() { // Mahalledeki herkesin yaşını birer yıl artırıyorum
        for (Kisi kisi : kisiler) { 
            kisi.yaslan(); // Kisi sınıfında yazdığım yaslan() metodunu çağırıp o anki kişinin yaşını 1 artırıyorum
        } 
    } 
    
 // Ekrana yazdırma ve hesaplama işlemleri için gerekli olan okuma metodlarım

    public String getAd() { 
        return ad; // Ad değerini dışarıya yolluyorum
    }

    public int getNufus() { 
        return nufus; // Nüfus değerini dışarıya yolluyorum
    } 

    public List<Kisi> getKisiler() { 
        return kisiler; // Tüm kişi listesini formatlı yazdırmak üzere  Main sınıfına yolluyorum
    } 
    
}
