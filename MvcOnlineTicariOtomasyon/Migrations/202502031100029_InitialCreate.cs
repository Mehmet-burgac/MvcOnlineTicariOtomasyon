namespace MvcOnlineTicariOtomasyon.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Admins",
                c => new
                    {
                        Adminid = c.Int(nullable: false, identity: true),
                        KullaniciAdi = c.String(nullable: false, maxLength: 10, unicode: false),
                        Sifre = c.String(nullable: false, maxLength: 30, unicode: false),
                        Yetki = c.String(nullable: false, maxLength: 1, fixedLength: true, unicode: false),
                    })
                .PrimaryKey(t => t.Adminid);
            
            CreateTable(
                "dbo.Carilers",
                c => new
                    {
                        Cariid = c.Int(nullable: false, identity: true),
                        CariAd = c.String(maxLength: 30, unicode: false),
                        CariSoyad = c.String(nullable: false, maxLength: 30, unicode: false),
                        CariSehir = c.String(maxLength: 30, unicode: false),
                        CariMail = c.String(maxLength: 30, unicode: false),
                        Durum = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Cariid);
            
            CreateTable(
                "dbo.SatisHarekets",
                c => new
                    {
                        Satisid = c.Int(nullable: false, identity: true),
                        Tarih = c.DateTime(nullable: false),
                        Adet = c.Int(nullable: false),
                        Fiyat = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ToplamTutar = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Urunid = c.Int(nullable: false),
                        Cariid = c.Int(nullable: false),
                        Personelid = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Satisid)
                .ForeignKey("dbo.Carilers", t => t.Cariid, cascadeDelete: true)
                .ForeignKey("dbo.Personels", t => t.Personelid, cascadeDelete: true)
                .ForeignKey("dbo.Uruns", t => t.Urunid, cascadeDelete: true)
                .Index(t => t.Urunid)
                .Index(t => t.Cariid)
                .Index(t => t.Personelid);
            
            CreateTable(
                "dbo.Personels",
                c => new
                    {
                        Personelid = c.Int(nullable: false, identity: true),
                        PersonelAdi = c.String(maxLength: 30, unicode: false),
                        PersonelSoyad = c.String(maxLength: 30, unicode: false),
                        PersonelGorsel = c.String(maxLength: 230, unicode: false),
                        Departmmanid = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Personelid)
                .ForeignKey("dbo.Departmen", t => t.Departmmanid, cascadeDelete: true)
                .Index(t => t.Departmmanid);
            
            CreateTable(
                "dbo.Departmen",
                c => new
                    {
                        Departmmanid = c.Int(nullable: false, identity: true),
                        DepartmanAd = c.String(maxLength: 50, unicode: false),
                        Durum = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Departmmanid);
            
            CreateTable(
                "dbo.Passwords",
                c => new
                    {
                        SifreID = c.Int(nullable: false, identity: true),
                        CihazIPAdress = c.String(),
                        KullaniciAdi = c.String(),
                        Parola = c.String(),
                        RadminKullaniciAdi = c.String(),
                        RadminSifre = c.String(),
                        Aciklama = c.String(),
                        Durum = c.Boolean(nullable: false),
                        Departman_Departmmanid = c.Int(),
                    })
                .PrimaryKey(t => t.SifreID)
                .ForeignKey("dbo.Departmen", t => t.Departman_Departmmanid)
                .Index(t => t.Departman_Departmmanid);
            
            CreateTable(
                "dbo.Uruns",
                c => new
                    {
                        Urunid = c.Int(nullable: false, identity: true),
                        UrunAdi = c.String(maxLength: 50, unicode: false),
                        Marka = c.String(maxLength: 50, unicode: false),
                        Model = c.String(),
                        Stok = c.Short(nullable: false),
                        AlisFiyati = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SatisFiyati = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Durum = c.Boolean(nullable: false),
                        UrunGorsel = c.String(maxLength: 230, unicode: false),
                        UrunAdres = c.String(),
                        Kategoriid = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Urunid)
                .ForeignKey("dbo.Kategoris", t => t.Kategoriid, cascadeDelete: true)
                .Index(t => t.Kategoriid);
            
            CreateTable(
                "dbo.Kategoris",
                c => new
                    {
                        KategoriID = c.Int(nullable: false, identity: true),
                        KategoriAd = c.String(maxLength: 30, unicode: false),
                    })
                .PrimaryKey(t => t.KategoriID);
            
            CreateTable(
                "dbo.FaturaKalems",
                c => new
                    {
                        FaturaKalemid = c.Int(nullable: false, identity: true),
                        Aciklama = c.String(maxLength: 100, unicode: false),
                        Miktar = c.Int(nullable: false),
                        BirimFiyat = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Tutar = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Faturalar_Faturaid = c.Int(),
                    })
                .PrimaryKey(t => t.FaturaKalemid)
                .ForeignKey("dbo.Faturalars", t => t.Faturalar_Faturaid)
                .Index(t => t.Faturalar_Faturaid);
            
            CreateTable(
                "dbo.Faturalars",
                c => new
                    {
                        Faturaid = c.Int(nullable: false, identity: true),
                        FaturaSıraNo = c.String(maxLength: 6, unicode: false),
                        Tarih = c.DateTime(nullable: false),
                        VergiDairesi = c.String(maxLength: 30, unicode: false),
                        Saat = c.DateTime(nullable: false),
                        TeslimEden = c.String(maxLength: 30, unicode: false),
                        TeslimAlan = c.String(maxLength: 30, unicode: false),
                    })
                .PrimaryKey(t => t.Faturaid);
            
            CreateTable(
                "dbo.Giders",
                c => new
                    {
                        Giderid = c.Int(nullable: false, identity: true),
                        Aciklama = c.String(maxLength: 50, unicode: false),
                        Tarih = c.DateTime(nullable: false),
                        Tutar = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Giderid);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.FaturaKalems", "Faturalar_Faturaid", "dbo.Faturalars");
            DropForeignKey("dbo.SatisHarekets", "Urunid", "dbo.Uruns");
            DropForeignKey("dbo.Uruns", "Kategoriid", "dbo.Kategoris");
            DropForeignKey("dbo.SatisHarekets", "Personelid", "dbo.Personels");
            DropForeignKey("dbo.Personels", "Departmmanid", "dbo.Departmen");
            DropForeignKey("dbo.Passwords", "Departman_Departmmanid", "dbo.Departmen");
            DropForeignKey("dbo.SatisHarekets", "Cariid", "dbo.Carilers");
            DropIndex("dbo.FaturaKalems", new[] { "Faturalar_Faturaid" });
            DropIndex("dbo.Uruns", new[] { "Kategoriid" });
            DropIndex("dbo.Passwords", new[] { "Departman_Departmmanid" });
            DropIndex("dbo.Personels", new[] { "Departmmanid" });
            DropIndex("dbo.SatisHarekets", new[] { "Personelid" });
            DropIndex("dbo.SatisHarekets", new[] { "Cariid" });
            DropIndex("dbo.SatisHarekets", new[] { "Urunid" });
            DropTable("dbo.Giders");
            DropTable("dbo.Faturalars");
            DropTable("dbo.FaturaKalems");
            DropTable("dbo.Kategoris");
            DropTable("dbo.Uruns");
            DropTable("dbo.Passwords");
            DropTable("dbo.Departmen");
            DropTable("dbo.Personels");
            DropTable("dbo.SatisHarekets");
            DropTable("dbo.Carilers");
            DropTable("dbo.Admins");
        }
    }
}
