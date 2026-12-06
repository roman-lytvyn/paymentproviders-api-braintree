using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Client token operations.</summary>
public partial class ClientTokensService
{
	private readonly BraintreeTransport _transport;

	internal ClientTokensService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>createClientToken</c> mutation.</summary>
	public Task<BraintreeResponse<CreateClientTokenPayload>> CreateClientTokenAsync(CreateClientTokenInput? input = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateClientTokenPayload>("createClientToken", ClientTokensDocuments.CreateClientToken, ClientTokensDocuments.CreateClientTokenSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createUniversalAccessToken</c> mutation.</summary>
	public Task<BraintreeResponse<CreateUniversalAccessTokenPayload>> CreateUniversalAccessTokenAsync(CreateUniversalAccessTokenInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateUniversalAccessTokenPayload>("createUniversalAccessToken", ClientTokensDocuments.CreateUniversalAccessToken, ClientTokensDocuments.CreateUniversalAccessTokenSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
