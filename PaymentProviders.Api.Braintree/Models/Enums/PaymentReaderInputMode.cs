namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PaymentReaderInputMode</c> enum.</summary>
public static class PaymentReaderInputMode
{
	public const string Contact = "CONTACT";

	public const string Contactless = "CONTACTLESS";

	public const string Magstripe = "MAGSTRIPE";

	public const string MagstripeFallback = "MAGSTRIPE_FALLBACK";

	public const string Vault = "VAULT";
}
