namespace WebMarkupMin.Core.Determiners
{
	/// <summary>
	/// Types of embedded code
	/// </summary>
	internal enum EmbeddedCodeType : byte
	{
		Unknown = 0,
		Css,
		JavaScript,
		Json,
		Html,
		VbScript
	}
}