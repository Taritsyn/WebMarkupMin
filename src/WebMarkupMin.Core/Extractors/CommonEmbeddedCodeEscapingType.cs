namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Common types of embedded code escaping
	/// </summary>
	internal enum CommonEmbeddedCodeEscapingType : byte
	{
		None = 0,
		HtmlComment,
		CdataSection,
	}
}