using System.Globalization;
using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>Reads typed values out of the XML Braintree sends, treating <c>nil="true"</c> as missing.</summary>
internal static class WebhookXml
{
	internal static XElement? Child(this XElement? parent, string name)
	{
		var child = parent?.Element(name);
		return child is null || IsNil(child) ? null : child;
	}

	private static bool IsNil(XElement element) => (string?)element.Attribute("nil") == "true";

	internal static string? Text(this XElement? parent, string name) => parent.Child(name)?.Value;

	internal static decimal? Decimal(this XElement? parent, string name) =>
		decimal.TryParse(parent.Text(name), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;

	internal static int? Int(this XElement? parent, string name) =>
		int.TryParse(parent.Text(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;

	internal static bool? Bool(this XElement? parent, string name) =>
		bool.TryParse(parent.Text(name), out var value) ? value : null;

	internal static DateTimeOffset? Time(this XElement? parent, string name) =>
		DateTimeOffset.TryParse(parent.Text(name), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var value) ? value : null;

	/// <summary>The text of every child of the named array element.</summary>
	internal static List<string> Items(this XElement? parent, string name) =>
		parent.Child(name)?.Elements().Where(e => !IsNil(e)).Select(e => e.Value).ToList() ?? [];

	/// <summary>The children of the named array element, mapped with <paramref name="read"/>.</summary>
	internal static List<T> List<T>(this XElement? parent, string name, Func<XElement, T> read) =>
		parent.Child(name)?.Elements().Select(read).ToList() ?? [];
}
