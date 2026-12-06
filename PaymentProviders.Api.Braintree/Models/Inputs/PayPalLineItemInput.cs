using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalLineItemInput</c> input.</summary>
public class PayPalLineItemInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("quantity")]
	public long? Quantity { get; set; }

	[JsonProperty("unitAmount")]
	public string? UnitAmount { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("productCode")]
	public string? ProductCode { get; set; }

	[JsonProperty("unitTaxAmount")]
	public string? UnitTaxAmount { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }

	[JsonProperty("imageUrl")]
	public string? ImageUrl { get; set; }

	[JsonProperty("upc")]
	public LineItemUpcInput? Upc { get; set; }
}
