using System;
using System.Text.RegularExpressions;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Embedded JavaScript code extractor
	/// </summary>
	internal sealed class EmbeddedJsCodeExtractor : EmbeddedCodeExtractorBase<EmbeddedJsCodeEscapingType>
	{
		private static readonly Regex _jsBeginHtmlCommentRegex = new Regex(
			@"^\s*(?://[ \t\v]*)?<!--[ \t\v\S]*(?:\r?\n)?",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _jsEndHtmlCommentRegex = new Regex(@"(?:\r?\n)?[ \t\v\S]*-->\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _jsEscapedEndHtmlCommentRegex = new Regex(@"(?:\r?\n)?//[ \t\v\S]*?-->\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);

		private static readonly Regex _jsBeginCdataSectionRegex = new Regex(@"^\s*" +
			"(?:" +
				@"//[ \t\v]*<!\[CDATA\[[ \t\v\S]*\r?\n" +
				"|" +
				@"/\*\s*<!\[CDATA\[\s*\*/(?:[ \t\v]*\r?\n)?" +
			")",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _jsEndCdataSectionRegex = new Regex(
			"(?:" +
				@"\r?\n[ \t\v]*//[ \t\v\S]*\]\]>" +
				"|" +
				@"(?:\r?\n[ \t\v]*)?/\*\s*\]\]>\s*\*/" +
			")" +
			@"\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);

		private static readonly Regex _jsBeginMaxCompatibleCdataSectionRegex = new Regex(@"^\s*" +
			"(?:" +
				@"<!--[ \t\v]*//[ \t\v]*--><!\[CDATA\[[ \t\v]*//[ \t\v]*><!--[ \t\v]*\r?\n" +
				"|" +
				@"<!--\s*/\*\s*--><!\[CDATA\[\s*/\*\s*><!--\s*\*/(?:[ \t\v]*\r?\n)?" +
			")",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _jsEndMaxCompatibleCdataSectionRegex = new Regex(
			"(?:" +
				@"\r?\n[ \t\v]*//[ \t\v]*--><!\]\]>" +
				"|" +
				@"(?:\r?\n[ \t\v]*)?/\*\s*\]\]>\s*\*/\s*-->" +
			")" +
			@"\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);

		/// <summary>
		/// Instance of the embedded JavaScript code extractor
		/// </summary>
		private static readonly Lazy<EmbeddedJsCodeExtractor> _instance = new(
			() => new EmbeddedJsCodeExtractor());

		/// <summary>
		/// Gets a instance of the embedded JavaScript code extractor
		/// </summary>
		public static EmbeddedJsCodeExtractor Instance
		{
			get { return _instance.Value; }
		}


		/// <summary>
		/// Private constructor
		/// </summary>
		private EmbeddedJsCodeExtractor()
		{ }


		/// <summary>
		/// Extracts a embedded JavaScript code from HTML comments and CDATA sections
		/// </summary>
		/// <param name="rawCode">Embedded JavaScript code</param>
		/// <param name="escapingType">Type of embedded JavaScript code escaping</param>
		/// <param name="code">Extracted JavaScript code without HTML comments and CDATA sections</param>
		/// <param name="codeCoordinates">Coordinates of extracted JavaScript code</param>
		/// <returns>Result of extraction (<c>true</c> - is extracted; <c>false</c> - is not extracted)</returns>
		public override bool TryExtract(string rawCode, out EmbeddedJsCodeEscapingType escapingType, out string code,
			out SourceCodeNodeCoordinates codeCoordinates)
		{
			escapingType = EmbeddedJsCodeEscapingType.None;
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
					escapingType = EmbeddedJsCodeEscapingType.CdataSection;
				}
			}
			else if (_jsBeginCdataSectionRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _jsBeginCdataSectionRegex, _jsEndCdataSectionRegex, out code,
					out codeCoordinates))
				{
					escapingType = EmbeddedJsCodeEscapingType.JsCdataSection;
				}
			}
			else if (_jsBeginMaxCompatibleCdataSectionRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _jsBeginMaxCompatibleCdataSectionRegex,
					_jsEndMaxCompatibleCdataSectionRegex, out code, out codeCoordinates))
				{
					escapingType = EmbeddedJsCodeEscapingType.JsMaxCompatibleCdataSection;
				}
			}
			else if (_jsBeginHtmlCommentRegex.IsMatch(rawCode))
			{
				Regex jsEndHtmlCommentRegex = _jsEscapedEndHtmlCommentRegex.IsMatch(rawCode) ?
					_jsEscapedEndHtmlCommentRegex : _jsEndHtmlCommentRegex;

				if (TryRemovePrefixAndPostfix(rawCode, _jsBeginHtmlCommentRegex, jsEndHtmlCommentRegex, out code,
					out codeCoordinates))
				{
					escapingType = EmbeddedJsCodeEscapingType.JsHtmlComment;
				}
			}

			bool result = escapingType != EmbeddedJsCodeEscapingType.None;

			return result;
		}
	}
}