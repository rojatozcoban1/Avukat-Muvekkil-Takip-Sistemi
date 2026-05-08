using System;
using System.Collections.Generic;
using System.Text;

namespace AvukatMuvekkilSistemi.Models
{
    // Diğer dosyalardan erişebilmek için 'public' yapıyoruz
    public class Müvekkil
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string? TC { get; set; }
        public string? Telefon { get; set; }
        public string? Eposta { get; set; }
        public int AvukatId { get; set; }
    }
}
