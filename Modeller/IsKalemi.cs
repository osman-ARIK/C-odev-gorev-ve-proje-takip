using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sonrakiId = 1;
    private readonly int _id;
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;
    private readonly DateTime _olusturmaTarihi;
    private IsDurumu _durum;
    private Calisan? _atananCalisan;

    public int Id => _id;

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("İş kalemi başlığı boş olamaz.");
            }

            _baslik = value.Trim();
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = value?.Trim() ?? string.Empty;
    }

    public DateTime OlusturmaTarihi => _olusturmaTarihi;

    public IsDurumu Durum
    {
        get => _durum;
        internal set => _durum = value;
    }

    public Calisan? AtananCalisan
    {
        get => _atananCalisan;
        internal set => _atananCalisan = value;
    }

    public virtual string TurAdi => GetType().Name;

    public DateTime SonTarih => OlusturmaTarihi.AddDays(TeslimSuresiGun());

    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        Baslik = baslik;
        Aciklama = aciklama;
        _olusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        _durum = IsDurumu.Yapilacak;
        _id = _sonrakiId++;
    }

    public abstract int TeslimSuresiGun();

    public bool GeciktiMi()
    {
        return Durum != IsDurumu.Tamamlandi && DateTime.Today > SonTarih.Date;
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }

        string aranan = metin.Trim();
        return Baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase)
               || Aciklama.Contains(aranan, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        string atanan = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
        string gecikme = GeciktiMi() ? " | GECİKTİ" : "";
        return $"#{Id} [{TurAdi}] {Baslik} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {atanan}{gecikme}";
    }
}
