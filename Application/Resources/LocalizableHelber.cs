namespace Application.Resources;

public static class LocalizableHelber
{
    public static string GetLocalized(string nameEn, string nameAr)
    {
        var culture = Thread.CurrentThread.CurrentCulture;
        return culture.TwoLetterISOLanguageName.ToLower().Equals("ar", StringComparison.Ordinal) ? nameAr : nameEn;
    }
}