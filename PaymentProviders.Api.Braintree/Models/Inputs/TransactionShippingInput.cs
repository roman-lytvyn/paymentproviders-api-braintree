using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionShippingInput</c> input.</summary>
public class TransactionShippingInput
{
	[JsonProperty("shippingAddress")]
	public AddressInput? ShippingAddress { get; set; }

	[JsonProperty("shippingAmount")]
	public string? ShippingAmount { get; set; }

	[JsonProperty("shipsFromPostalCode")]
	public string? ShipsFromPostalCode { get; set; }

	[JsonProperty("shippingMethod")]
	public string? ShippingMethod { get; set; }

	[JsonProperty("shippingTaxAmount")]
	public string? ShippingTaxAmount { get; set; }
}
