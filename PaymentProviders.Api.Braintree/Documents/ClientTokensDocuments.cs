namespace PaymentProviders.Api.Braintree.Documents;

internal static class ClientTokensDocuments
{
	public const string CreateClientToken = "mutation CreateClientToken($input: CreateClientTokenInput) { createClientToken(input: $input)";

	public const string CreateClientTokenSelection =
		@"clientMutationId
clientToken";

	public const string CreateUniversalAccessToken = "mutation CreateUniversalAccessToken($input: CreateUniversalAccessTokenInput!) { createUniversalAccessToken(input: $input)";

	public const string CreateUniversalAccessTokenSelection =
		@"clientMutationId
accessToken {
  accessToken
  refreshToken
  tokenType
  expiresAt
}";
}
