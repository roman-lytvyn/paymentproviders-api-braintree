using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SelectedPayPalFinancingOptionDetails</c> type.</summary>
public class SelectedPayPalFinancingOptionDetails
{
	[JsonProperty("term")]
	public long? Term { get; set; }

	[JsonProperty("monthlyPayment")]
	public MonetaryAmount? MonthlyPayment { get; set; }

	[JsonProperty("discountPercentage")]
	public string? DiscountPercentage { get; set; }

	[JsonProperty("discountAmount")]
	public MonetaryAmount? DiscountAmount { get; set; }
}
