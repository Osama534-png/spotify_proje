using Microsoft.AspNetCore.Identity;
using System;

namespace spotify_proje.Models
{
    // Identity sistemiyle tam entegre kullanıcı sınıfı
    public class User : IdentityUser
    {
        // ✨ Ek alanlar ekleyebilirsin. Örneğin:

        // Görsel profil alanı
        public string? DisplayName { get; set; }

        // Kayıt tarihi
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        // Kullanıcı durumu (aktif/pasif gibi)
        public bool IsActive { get; set; } = true;

        // Örnek ekstra alan — biyografi
        public string? Bio { get; set; }
    }
}