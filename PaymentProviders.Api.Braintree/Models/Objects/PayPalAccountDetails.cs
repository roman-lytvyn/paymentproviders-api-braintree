using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalAccountDetails</c> type.</summary>
public class PayPalAccountDetails
{
	[JsonProperty("billingAgreementId")]
	public string? BillingAgreementId { get; set; }

	[JsonProperty("billingAddress")]
	public Address? BillingAddress { get; set; }

	[JsonProperty("shippingAddress")]
	public Address? ShippingAddress { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("payerId")]
	public string? PayerId { get; set; }

	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }

	[JsonProperty("cobrandedCardLabel")]
	public string? CobrandedCardLabel { get; set; }

	[JsonProperty("origin")]
	public PaymentMethodOrigin? Origin { get; set; }

	[JsonProperty("limitedUseOrderId")]
	public string? LimitedUseOrderId { get; set; }

	[JsonProperty("selectedFinancingOption")]
	public SelectedPayPalFinancingOptionDetails? SelectedFinancingOption { get; set; }

	[JsonProperty("fundingSourceDescription")]
	public string? FundingSourceDescription { get; set; }

	[JsonProperty("vaultedBillingAgreementId")]
	public string? VaultedBillingAgreementId { get; set; }
}
