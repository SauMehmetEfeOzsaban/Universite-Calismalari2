package sehir.simulasyon;


/** * * @author Mehmet Efe ÖZSABAN - mehmet.ozsaban@ogr.sakarya.edu.tr -   B241210058
 * @since 12 Nisan 2026 
 * * Simülasyonda yaşayan bireyleri temsil eden veri sınıfıdır. Java Faker 
 * ile üretilen isim, yaş ve sistem genelinde benzersiz olan kimlik (ID) 
 * bilgilerini kapsülleyerek (encapsulation) muhafaza eder.
 * */

public class Kisi {
    
	// Tüm simulasyon boyunca benzersiz ID üretmek için  static sayacım
    private static int kisiSayaci = 1; 
    
    
    private final int id;  // Kişinin ID'si doğduktan sonra bir daha hiç değişmesin diye final id değişkenim
    private String adSoyadBilgisi; // Faker'dan çekeceğim tam ismi burada saklıyorum
    private int guncelYas; // Tur sonlarında artacak olan yaş değişkenim
 

    public Kisi(String isimSoyisim, int baslangicYasi) {
    	// Nesne her üretildiğinde mevcut sayacı id'ye atayıp, bir sonraki kişi için sayacı hemen 1 artırıyorum
        this.id = kisiSayaci++; 
        this.adSoyadBilgisi = isimSoyisim;
        this.guncelYas = baslangicYasi;
    }

 // Her turun sonunda kişilerin yaşını 1 artıracak metodum
    public void yaslan() {
        this.guncelYas += 1; 
    }

 // Bilgilere dışarıdan erişmek için Getter metodlarım
    public int getId() {
        return id;
    }

    public String getIsimSoyisim() {
        return adSoyadBilgisi;
    }

    public int getYas() {
        return guncelYas;
    }
}


