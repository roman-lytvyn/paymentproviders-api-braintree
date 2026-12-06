namespace PaymentProviders.Api.Braintree;

/// <summary>A file uploaded to Braintree.</summary>
public class BraintreeFile
{
	public BraintreeFile(Stream content, string fileName, string? contentType = null)
	{
		Content = content ?? throw new ArgumentNullException(nameof(content));
		FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
		ContentType = contentType;
	}

	public Stream Content { get; }

	public string FileName { get; }

	/// <summary>Media type; guessed from the file extension when not set.</summary>
	public string? ContentType { get; }
}
