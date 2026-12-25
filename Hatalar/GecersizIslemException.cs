namespace GorevTakipUygulamasi.Hatalar;

public class GecersizIslemException : Exception
{
    public GecersizIslemException(string mesaj) : base(mesaj)
    {
    }

    public GecersizIslemException(string mesaj, Exception icHata) : base(mesaj, icHata)
    {
    }
}
