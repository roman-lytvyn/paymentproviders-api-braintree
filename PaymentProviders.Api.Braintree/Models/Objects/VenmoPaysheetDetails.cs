using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPaysheetDetails</c> type.</summary>
public class VenmoPaysheetDetails
{
	[JsonProperty("collectCustomerBillingAddress")]
	public bool? CollectCustomerBillingAddress { get; set; }

	[JsonProperty("collectCustomerShippingAddress")]
	public bool? CollectCustomerShippingAddress { get; set; }

	[JsonProperty("transactionDetails")]
	public VenmoPaysheetTransactionDetails? TransactionDetails { get; set; }
}
