using System;

namespace Ehliyet.Core.Data
{
    /// <summary>
    /// Veri dosyası hatalı (eksik alan, bilinmeyen birim, geçersiz durum…).
    /// Geliştiriciye yönelik teknik hata; kullanıcıya gösterilmez, bu yüzden dil dosyasına girmez.
    /// </summary>
    public class DataException : Exception
    {
        public DataException(string message) : base(message) { }
        public DataException(string message, Exception inner) : base(message, inner) { }
    }
}
