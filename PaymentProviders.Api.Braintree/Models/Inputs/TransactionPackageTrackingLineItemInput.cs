using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionPackageTrackingLineItemInput</c> input.</summary>
public class TransactionPackageTrackingLineItemInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("quantity")]
	public string? Quantity { get; set; }

	[JsonProperty("productCode")]
	public string? ProductCode { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }

	[JsonProperty("imageUrl")]
	public string? ImageUrl { get; set; }

	[JsonProperty("upc")]
	public LineItemUpcInput? Upc { get; set; }
}
