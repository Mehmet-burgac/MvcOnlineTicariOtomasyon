using System;
using System.ComponentModel.DataAnnotations;

public class PasswordReset
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } // Admin.KullaniciAdi ile eşleşir
    public string Token { get; set; }        // Guid "N" formatı
    public DateTime ExpiresAt { get; set; }
    public bool Used { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
