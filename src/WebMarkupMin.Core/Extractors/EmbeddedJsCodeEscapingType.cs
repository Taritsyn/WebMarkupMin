namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Types of embedded JavaScript code escaping
	/// </summary>
	internal enum EmbeddedJsCodeEscapingType : byte
	{
		None = 0,
		CdataSection,
		JsHtmlComment,
		JsCdataSection,
		JsMaxCompatibleCdataSection
	}
}