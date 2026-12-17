using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

public partial class DisputesService
{
	private const string FilePart = "file_to_upload";

	/// <summary>
	/// The <c>createDisputeFileEvidence</c> mutation, sent as a multipart upload. Braintree accepts one PNG, JPG, JPEG or
	/// PDF file of up to 4 MB per call.
	/// </summary>
	public Task<BraintreeResponse<CreateDisputeFileEvidencePayload>> CreateDisputeFileEvidenceAsync(CreateDisputeFileEvidenceInput input,
		BraintreeFile file, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (input == null)
			throw new ArgumentNullException(nameof(input));
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		var document = BraintreeTransport.Document(EvidenceUploadDocuments.CreateDisputeFileEvidence,
			EvidenceUploadDocuments.CreateDisputeFileEvidenceSelection, requestOptions);
		var variables = new JObject { ["input"] = BraintreeTransport.Token(input), ["file"] = JValue.CreateNull() };

		var content = new StreamContent(file.Content);
		content.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? MediaType(file.FileName));
		var form = new MultipartFormDataContent
		{
			{ BraintreeTransport.JsonContent(BraintreeTransport.Json(BraintreeTransport.Body(document, variables))), "operations" },
			{ BraintreeTransport.JsonContent("{\"" + FilePart + "\":\"variables.file\"}"), "map" },
			{ content, FilePart, file.FileName }
		};

		return _transport.SendAsync<CreateDisputeFileEvidencePayload>(BraintreeTransport.Request(form),
			data => data["createDisputeFileEvidence"] is { } value ? BraintreeTransport.WithoutAliases(value) : null, cancellationToken);
	}

	private static string MediaType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
	{
		".png" => "image/png",
		".jpg" or ".jpeg" => "image/jpeg",
		".pdf" => "application/pdf",
		_ => "application/octet-stream"
	};
}
