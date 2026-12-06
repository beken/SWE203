using System.Globalization;
using System.Text;

namespace CineClub.Helpers;

// Turns a text into a URL-friendly "slug": "Amélie" -> "amelie", "Işık" -> "isik"
public static class SlugHelper
{
    public static string ToSlug(string text)
    {
        // Turkish dotless ı has no accent to drop, so it is replaced by hand
        // split letters from their accents (é -> e + ´, ş -> s + ¸) so we can drop the accents
        var normalized = text.ToLowerInvariant().Replace('ı', 'i').Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            if (char.IsAsciiLetterOrDigit(c))
                sb.Append(c);
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append('-');                       // spaces and punctuation become dashes
        }

        // collapse "--" into "-" and remove dashes at the ends
        var slug = string.Join('-', sb.ToString().Split('-', StringSplitOptions.RemoveEmptyEntries));
        return slug == "" ? "movie" : slug;
    }
}
