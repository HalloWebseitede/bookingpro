using BookingProApi.Core.Application.Utilities;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Application.Utilities;
using BookingProApi.Core.Domain;

namespace BookingProApi.Core.Application.Services;

/// <summary>
/// Compact SMS renderings of booking alerts, mirroring the L(locale, en, …) pattern of
/// EmailTemplateService. ~160 chars target so a message stays a single segment.
/// </summary>
internal static class BookingSmsTexts
{
    public static string For(RestaurantAlertKind kind, Restaurant restaurant, Booking booking)
    {
        DateTime localDate = TimeZoneHelper.ConvertUtcToLocal(booking.Date, restaurant.Timezone);
        string when = DateFormatter.FormatLongDate(localDate) + " " + DateFormatter.FormatTime(localDate);
        string guests = booking.Seats == 1 ? "1 Gast" : $"{booking.Seats} Gäste";
        return kind switch
        {
            RestaurantAlertKind.Cancelled =>
                $"[BookingPro] Stornierung: {guests}, {when} (Ref {booking.BookingRef}) bei {restaurant.Name}.",
            _ => $"[BookingPro] Neue Reservierung: {guests}, {when} (Ref {booking.BookingRef}) bei {restaurant.Name}.",
        };
    }
}
