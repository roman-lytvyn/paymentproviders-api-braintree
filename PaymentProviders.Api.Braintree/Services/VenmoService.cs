using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Venmo operations.</summary>
public partial class VenmoService
{
	private readonly BraintreeTransport _transport;

	internal VenmoService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>authorizeVenmoAccount</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> AuthorizeVenmoAccountAsync(AuthorizeVenmoAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("authorizeVenmoAccount", VenmoDocuments.AuthorizeVenmoAccount, VenmoDocuments.AuthorizeVenmoAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>chargeVenmoAccount</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ChargeVenmoAccountAsync(ChargeVenmoAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("chargeVenmoAccount", VenmoDocuments.ChargeVenmoAccount, VenmoDocuments.ChargeVenmoAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createVenmoPaymentContext</c> mutation.</summary>
	public Task<BraintreeResponse<VenmoPaymentContextPayload>> CreateVenmoPaymentContextAsync(CreateVenmoPaymentContextInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VenmoPaymentContextPayload>("createVenmoPaymentContext", VenmoDocuments.CreateVenmoPaymentContext, VenmoDocuments.CreateVenmoPaymentContextSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
