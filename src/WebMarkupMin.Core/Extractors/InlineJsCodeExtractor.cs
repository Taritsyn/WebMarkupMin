using System;

using WebMarkupMin.Core.Helpers;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Inline JavaScript code extractor
	/// </summary>
	internal sealed class InlineJsCodeExtractor
	{
		/// <summary>
		/// Instance of the inline JavaScript code extractor
		/// </summary>
		private static readonly Lazy<InlineJsCodeExtractor> _instance = new(
			() => new InlineJsCodeExtractor());

		/// <summary>
		/// Gets a instance of the inline JavaScript code extractor
		/// </summary>
		public static InlineJsCodeExtractor Instance
		{
			get { return _instance.Value; }
		}


		/// <summary>
		/// Private constructor
		/// </summary>
		private InlineJsCodeExtractor()
		{ }


		/// <summary>
		/// Removes a <c>javascript:</c> pseudo-protocol portion from inline JavaScript code
		/// </summary>
		/// <param name="rawCode">Inline JavaScript code</param>
		/// <param name="startsWithJsProtocol">Flag indicating whether JavaScript code starts with the
		/// <c>javascript:</c> pseudo-protocol</param>
		/// <param name="code">Extracted JavaScript code without the <c>javascript:</c> pseudo-protocol portion</param>
		/// <param name="codeCoordinates">Coordinates of extracted JavaScript code</param>
		/// <returns>Result of extraction (<c>true</c> - is extracted; <c>false</c> - is not extracted)</returns>
		public bool TryExtract(string rawCode, out bool startsWithJsProtocol, out string code,
			out SourceCodeNodeCoordinates codeCoordinates)
		{
			startsWithJsProtocol = false;
			code = rawCode;
			codeCoordinates = SourceCodeNodeCoordinates.Empty;

			if (string.IsNullOrWhiteSpace(code))
			{
				return false;
			}

			startsWithJsProtocol = ProtocolHelpers.StartsWithJsProtocol(rawCode);
			if (startsWithJsProtocol)
			{
				code = ProtocolHelpers.RemoveJsProtocol(rawCode);
				int valuePosition = rawCode.Length - code.Length;
				codeCoordinates = SourceCodeNavigator.CalculateNodeCoordinates(rawCode, valuePosition);
			}

			return startsWithJsProtocol;
		}
	}
}