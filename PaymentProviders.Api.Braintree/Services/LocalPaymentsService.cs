using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Local payment operations.</summary>
public partial class LocalPaymentsService
{
	private readonly BraintreeTransport _transport;

	internal LocalPaymentsService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>createLocalPaymentContext</c> mutation.</summary>
	public Task<BraintreeResponse<CreateLocalPaymentContextPayload>> CreateLocalPaymentContextAsync(CreateLocalPaymentContextInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateLocalPaymentContextPayload>("createLocalPaymentContext", LocalPaymentsDocuments.CreateLocalPaymentContext, LocalPaymentsDocuments.CreateLocalPaymentContextSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createNonInstantLocalPaymentContext</c> mutation.</summary>
	public Task<BraintreeResponse<CreateNonInstantLocalPaymentContextPayload>> CreateNonInstantLocalPaymentContextAsync(CreateNonInstantLocalPaymentContextInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateNonInstantLocalPaymentContextPayload>("createNonInstantLocalPaymentContext", LocalPaymentsDocuments.CreateNonInstantLocalPaymentContext, LocalPaymentsDocuments.CreateNonInstantLocalPaymentContextSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
