using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPaysheetDetailsInput</c> input.</summary>
public class VenmoPaysheetDetailsInput
{
	[JsonProperty("collectCustomerBillingAddress")]
	public bool? CollectCustomerBillingAddress { get; set; }

	[JsonProperty("collectCustomerShippingAddress")]
	public bool? CollectCustomerShippingAddress { get; set; }

	[JsonProperty("transactionDetails")]
	public VenmoPaysheetTransactionDetailsInput? TransactionDetails { get; set; }
}
