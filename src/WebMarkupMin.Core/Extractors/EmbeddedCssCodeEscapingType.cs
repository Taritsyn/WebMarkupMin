namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Types of embedded CSS code escaping
	/// </summary>
	internal enum EmbeddedCssCodeEscapingType : byte
	{
		None = 0,
		HtmlComment,
		CdataSection,
		CssCdataSection,
		CssMaxCompatibleCdataSection
	}
}