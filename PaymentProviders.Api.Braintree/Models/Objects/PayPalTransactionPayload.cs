using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalTransactionPayload</c> type.</summary>
public class PayPalTransactionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("transaction")]
	public Transaction? Transaction { get; set; }

	[JsonProperty("billingAgreementWithPurchasePaymentMethod")]
	public PaymentMethod? BillingAgreementWithPurchasePaymentMethod { get; set; }
}
