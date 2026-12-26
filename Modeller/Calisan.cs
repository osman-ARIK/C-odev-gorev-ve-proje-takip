using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller;

public class Calisan : IAranabilir
{
    private static int _sonrakiId = 1;
    private readonly int _id;
    private string _adSoyad = string.Empty;
    private string _unvan = string.Empty;
    private readonly List<IsKalemi> _atananIsler = new();

    public int Id => _id;

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("Çalışan adı boş olamaz.");
            }

            _adSoyad = value.Trim();
        }
    }

    public string Unvan
    {
        get => _unvan;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("Çalışan unvanı boş olamaz.");
            }

            _unvan = value.Trim();
        }
    }

    public IReadOnlyList<IsKalemi> AtananIsler => _atananIsler.AsReadOnly();

    public Calisan(string adSoyad, string unvan)
    {
        AdSoyad = adSoyad;
        Unvan = unvan;
        _id = _sonrakiId++;
    }

    internal void IsEkle(IsKalemi isKalemi)
    {
        if (!_atananIsler.Contains(isKalemi))
        {
            _atananIsler.Add(isKalemi);
        }
    }

    internal void IsKaldir(IsKalemi isKalemi)
    {
        _atananIsler.Remove(isKalemi);
    }

    public int TamamlanmamisIsSayisi()
    {
        return _atananIsler.Count(i => i.Durum != IsDurumu.Tamamlandi);
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }

        string aranan = metin.Trim();
        return AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase)
               || Unvan.Contains(aranan, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return $"#{Id} | {AdSoyad} - {Unvan} | Aktif İş: {TamamlanmamisIsSayisi()}";
    }
}
