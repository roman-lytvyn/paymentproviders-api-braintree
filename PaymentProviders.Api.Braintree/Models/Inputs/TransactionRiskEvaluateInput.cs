using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionRiskEvaluateInput</c> input.</summary>
public class TransactionRiskEvaluateInput
{
	[JsonProperty("amount")]
	public MonetaryAmountInput? Amount { get; set; }

	[JsonProperty("externalProcessor")]
	public string? ExternalProcessor { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("riskData")]
	public RiskDataInput? RiskData { get; set; }

	[JsonProperty("fraudProtectionCustomFields")]
	public List<FraudProtectionCustomFieldInput>? FraudProtectionCustomFields { get; set; }

	[JsonProperty("paymentInitiator")]
	public string? PaymentInitiator { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("customerDetails")]
	public TransactionCustomerDetailsInput? CustomerDetails { get; set; }

	[JsonProperty("shippingAddress")]
	public AddressInput? ShippingAddress { get; set; }

	[JsonProperty("billingAddress")]
	public AddressInput? BillingAddress { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionLineItemInput>? LineItems { get; set; }
}
