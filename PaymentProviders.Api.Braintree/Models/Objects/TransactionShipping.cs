using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionShipping</c> type.</summary>
public class TransactionShipping
{
	[JsonProperty("shippingAddress")]
	public Address? ShippingAddress { get; set; }

	[JsonProperty("shippingAmount")]
	public string? ShippingAmount { get; set; }

	[JsonProperty("shipsFromPostalCode")]
	public string? ShipsFromPostalCode { get; set; }

	[JsonProperty("shippingMethod")]
	public string? ShippingMethod { get; set; }

	[JsonProperty("packageTrackers")]
	public List<TransactionPackageTracker>? PackageTrackers { get; set; }

	[JsonProperty("shippingTaxAmount")]
	public string? ShippingTaxAmount { get; set; }
}
