using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreAuthorizationInput</c> input.</summary>
public class InStoreAuthorizationInput
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("customFields")]
	public List<CustomFieldInput>? CustomFields { get; set; }

	[JsonProperty("descriptor")]
	public TransactionDescriptorInput? Descriptor { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("vaultPaymentMethodAfterTransacting")]
	public VaultPaymentMethodAfterTransactingInput? VaultPaymentMethodAfterTransacting { get; set; }

	[JsonProperty("channel")]
	public string? Channel { get; set; }

	[JsonProperty("industry")]
	public TransactionIndustryInput? Industry { get; set; }

	[JsonProperty("acceptPartialAuthorization")]
	public bool? AcceptPartialAuthorization { get; set; }

	[JsonProperty("paymentInitiator")]
	public string? PaymentInitiator { get; set; }
}
