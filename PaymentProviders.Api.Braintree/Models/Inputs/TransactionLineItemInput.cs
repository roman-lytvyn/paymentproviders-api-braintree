using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionLineItemInput</c> input.</summary>
public class TransactionLineItemInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("kind")]
	public string? Kind { get; set; }

	[JsonProperty("quantity")]
	public string? Quantity { get; set; }

	[JsonProperty("unitAmount")]
	public string? UnitAmount { get; set; }

	[JsonProperty("totalAmount")]
	public string? TotalAmount { get; set; }

	[JsonProperty("unitTaxAmount")]
	public string? UnitTaxAmount { get; set; }

	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }

	[JsonProperty("unitOfMeasure")]
	public string? UnitOfMeasure { get; set; }

	[JsonProperty("productCode")]
	public string? ProductCode { get; set; }

	[JsonProperty("commodityCode")]
	public string? CommodityCode { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }

	[JsonProperty("itemType")]
	public string? ItemType { get; set; }

	[JsonProperty("imageUrl")]
	public string? ImageUrl { get; set; }

	[JsonProperty("upc")]
	public LineItemUpcInput? Upc { get; set; }
}
