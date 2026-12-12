using System.Globalization;
using RpiApp.Models;

namespace RpiApp.Converters;

/// <summary>Maps a <see cref="DueTone"/> to a colour. ConverterParameter "bg" returns a soft tint for backgrounds.</summary>
public sealed class DueToneColorConverter : IValueConverter
{
	private static readonly Color Neutral = Color.FromArgb("#7A7F8C");
	private static readonly Color Good = Color.FromArgb("#1D7345");
	private static readonly Color Warning = Color.FromArgb("#C77700");
	private static readonly Color Danger = Color.FromArgb("#BB3F3A");

	public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		var color = value switch
		{
			DueTone.OnTrack => Good,
			DueTone.Soon => Warning,
			DueTone.Overdue => Danger,
			_ => Neutral
		};

		return parameter as string == "bg" ? color.WithAlpha(0.14f) : color;
	}

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
		throw new NotSupportedException();
}
