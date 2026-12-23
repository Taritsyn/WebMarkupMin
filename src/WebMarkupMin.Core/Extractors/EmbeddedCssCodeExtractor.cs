using System;
using System.Text.RegularExpressions;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Embedded CSS code extractor
	/// </summary>
	internal sealed class EmbeddedCssCodeExtractor : EmbeddedCodeExtractorBase<EmbeddedCssCodeEscapingType>
	{
		private static readonly Regex _cssBeginCdataSectionRegex = new Regex(
			@"^\s*/\*\s*<!\[CDATA\[\s*\*/(?:[ \t\v]*\r?\n)?",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _cssEndCdataSectionRegex = new Regex(@"(?:\r?\n[ \t\v]*)?/\*\s*\]\]>\s*\*/\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);

		private static readonly Regex _cssBeginMaxCompatibleCdataSectionRegex = new Regex(
			@"^\s*<!--\s*/\*\s*--><!\[CDATA\[\s*/\*\s*><!--\s*\*/(?:[ \t\v]*\r?\n)?",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _cssEndMaxCompatibleCdataSectionRegex = new Regex(
			@"(?:\r?\n[ \t\v]*)?/\*\s*\]\]>\s*\*/\s*-->\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);

		/// <summary>
		/// Instance of the embedded CSS code extractor
		/// </summary>
		private static readonly Lazy<EmbeddedCssCodeExtractor> _instance = new(
			() => new EmbeddedCssCodeExtractor());

		/// <summary>
		/// Gets a instance of the embedded CSS code extractor
		/// </summary>
		public static EmbeddedCssCodeExtractor Instance
		{
			get { return _instance.Value; }
		}


		/// <summary>
		/// Private constructor
		/// </summary>
		private EmbeddedCssCodeExtractor()
		{ }


		/// <summary>
		/// Extracts a embedded CSS code from HTML comments and CDATA sections
		/// </summary>
		/// <param name="rawCode">Embedded CSS code</param>
		/// <param name="escapingType">Type of embedded CSS code escaping</param>
		/// <param name="code">Extracted CSS code without HTML comments and CDATA sections</param>
		/// <param name="codeCoordinates">Coordinates of extracted CSS code</param>
		/// <returns>Result of extraction (<c>true</c> - is extracted; <c>false</c> - is not extracted)</returns>
		public override bool TryExtract(string rawCode, out EmbeddedCssCodeEscapingType escapingType, out string code,
			out SourceCodeNodeCoordinates codeCoordinates)
		{
			escapingType = EmbeddedCssCodeEscapingType.None;
			code = rawCode;
			codeCoordinates = SourceCodeNodeCoordinates.Empty;

			if (string.IsNullOrWhiteSpace(code))
			{
				return false;
			}

			if (_beginCdataSectionRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _beginCdataSectionRegex, _endCdataSectionRegex, out code,
					out codeCoordinates))
				{
					escapingType = EmbeddedCssCodeEscapingType.CdataSection;
				}
			}
			else if (_cssBeginCdataSectionRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _cssBeginCdataSectionRegex, _cssEndCdataSectionRegex, out code,
					out codeCoordinates))
				{
					escapingType = EmbeddedCssCodeEscapingType.CssCdataSection;
				}
			}
			else if (_cssBeginMaxCompatibleCdataSectionRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _cssBeginMaxCompatibleCdataSectionRegex,
					_cssEndMaxCompatibleCdataSectionRegex, out code, out codeCoordinates))
				{
					escapingType = EmbeddedCssCodeEscapingType.CssMaxCompatibleCdataSection;
				}
			}
			else if (_beginHtmlCommentRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _beginHtmlCommentRegex, _endHtmlCommentRegex, out code,
					out codeCoordinates))
				{
					escapingType = EmbeddedCssCodeEscapingType.HtmlComment;
				}
			}

			bool result = escapingType != EmbeddedCssCodeEscapingType.None;

			return result;
		}
	}
}