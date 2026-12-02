package sehir.simulasyon;

import java.util.ArrayList; // İlçe içine birden fazla mahalle koyacağım için liste yapısını projeye dahil ettim
import java.util.List; // ArrayList'i List ile kullanmak için bu kütüphaneyi de ekledim


/** * * @author Mehmet Efe ÖZSABAN - mehmet.ozsaban@ogr.sakarya.edu.tr  -   B241210058
 * @since 12 Nisan 2026 
 * * İlçeye ait bilgilerin tutulduğu, bağlı olduğu mahallelerin listesini barındıran 
 *  yaşlandırma/nüfus güncelleme emirlerini alt birimlere ileten sınıftır.
 * */

public class Ilce { 

	// İlçe bilgilerini kapsüllemek (encapsulation) için değişkenlerimi private tanımladım
    private String ad; // İlçenin adını tutan değişkenim
    private int nufus; // İlçenin toplam nüfusu
    private List<Mahalle> mahalleler; // İlçeye ait mahalleleri tutacağım listem

    public Ilce(String ad, int nufus) { // İlçe nesnesi ilk oluşturulduğunda Faker'dan gelecek adı ve hesaplanan nüfusu alıyorum
        this.ad = ad; // Parametre ilçe adını, sınıfın içindeki ad değişkenine atadım
        this.nufus = nufus; // Parametre gelen başlangıç nüfusunu, sınıfın içindeki nüfus değişkenine atadım
        this.mahalleler = new ArrayList<>(); // Null referans hatası almamak için listemi başlangıçta boş olarak başlatıyorum
    } 
    
    // İlçeye sıfırdan mahalleler atamak veya şehir bölündüğünde mahalle taşımak için metodum
    
    public void mahalleEkle(Mahalle yeniMahalle) {
    	
    	// Gelen yeni mahalleyi ilçenin listesine ekliyorum.
        this.mahalleler.add(yeniMahalle); 
    } 

 // Her turun sonunda kişilerin yaşları 1 artmaası için metodum
    public void turSonuYaslandir() { 
    	
    	// Döngü ile ilçedeki tüm mahallelere inip kendi içlerindeki yaşlandırma işlemini yapıyor
        for (Mahalle mahalle : mahalleler) { 
            mahalle.turSonuYaslandir(); 
        } 
    } 

 // Ana döngüde hesaplanan yeni nüfus değerini mevcut nüfusun üzerine yazıyorum.
    public void nufusuGuncelle(int yeniNufus) { 
        this.nufus = yeniNufus; 
    } 

 // okuma izni veren getter metodlarım
    
    public String getAd() { 
        return ad; // İlçenin adını gönderiyorum.
    } 

    public int getNufus() { 
        return nufus; // İlçenin nüfusunu gönderiyorum.
    } 

    public List<Mahalle> getMahalleler() { 
        return mahalleler; // Mahalleler listesini gönderiyorum.
    } 

} 