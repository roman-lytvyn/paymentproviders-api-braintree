namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PayPalIntent</c> enum.</summary>
public static class PayPalIntent
{
	public const string Authorize = "AUTHORIZE";

	public const string Order = "ORDER";

	public const string Sale = "SALE";
}
