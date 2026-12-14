using System;
using System.Text.RegularExpressions;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Base class of the embedded code extractor
	/// </summary>
	/// <typeparam name="TEscapingType">Enumeration type containing the types of embedded code escaping</typeparam>
	internal abstract class EmbeddedCodeExtractorBase<TEscapingType> where TEscapingType : struct, Enum
	{
		protected static readonly Regex _beginHtmlCommentRegex = new Regex(@"^\s*<!--(?:[ \t\v]*\r?\n)?",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		protected static readonly Regex _endHtmlCommentRegex = new Regex(@"(?:\r?\n[ \t\v]*)?-->\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);

		protected static readonly Regex _beginCdataSectionRegex = new Regex(
			@"^\s*<!\[CDATA\[(?:[ \t\v]*\r?\n)?",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		protected static readonly Regex _endCdataSectionRegex = new Regex(@"(?:\r?\n[ \t\v]*)?\]\]>\s*$",
			RegexOptions.RightToLeft | TargetFrameworkShortcuts.PerformanceRegexOptions);


		/// <summary>
		/// Extracts a embedded code from HTML comments and CDATA sections
		/// </summary>
		/// <param name="content">Embedded code</param>
		/// <param name="escapingType">Type of embedded code escaping</param>
		/// <param name="code">Extracted code without HTML comments and CDATA sections</param>
		/// <param name="codeCoordinates">Coordinates of extracted code</param>
		/// <returns>Result of extraction (<c>true</c> - is extracted; <c>false</c> - is not extracted)</returns>
		public abstract bool TryExtract(string content, out TEscapingType escapingType, out string code,
			out SourceCodeNodeCoordinates codeCoordinates);


		/// <summary>
		/// Removes a prefix and postfix
		/// </summary>
		/// <param name="rawValue">Raw string value</param>
		/// <param name="prefixRegex">Prefix regular expression</param>
		/// <param name="postfixRegex">Postfix regular expression</param>
		/// <param name="value">String value without prefix and postfix</param>
		/// <param name="valueCoordinates">Coordinates of string value</param>
		/// <returns>Result of removing (<c>true</c> - is removed; <c>false</c> - is not removed)</returns>
		protected static bool TryRemovePrefixAndPostfix(string rawValue, Regex prefixRegex, Regex postfixRegex,
			out string value, out SourceCodeNodeCoordinates valueCoordinates)
		{
			if (rawValue is null)
			{
				throw new ArgumentNullException(nameof(rawValue));
			}

			if (prefixRegex is null)
			{
				throw new ArgumentNullException(nameof(prefixRegex));
			}

			if (postfixRegex is null)
			{
				throw new ArgumentNullException(nameof(postfixRegex));
			}

			value = rawValue;
			valueCoordinates = SourceCodeNodeCoordinates.Empty;

			if (string.IsNullOrWhiteSpace(rawValue))
			{
				return false;
			}

			int rawValueLength = rawValue.Length;
			int startPosition = 0;
			int length = rawValueLength;

			Match prefixMatch = prefixRegex.Match(rawValue);
			if (!prefixMatch.Success)
			{
				return false;
			}

			int prefixLength = prefixMatch.Length;

			Match postfixMatch;
			if (prefixLength == rawValueLength)
			{
				// The entire value is considered a prefix, so we also try to match the entire value with a postfix
				postfixMatch = postfixRegex.Match(rawValue);
				if (postfixMatch.Success && postfixMatch.Length == prefixLength)
				{
					value = string.Empty;
					return true;
				}

				return false;
			}

			startPosition = prefixLength;
			length -= prefixLength;

			postfixMatch = postfixRegex.Match(rawValue, startPosition, length);
			if (!postfixMatch.Success)
			{
				return false;
			}

			length -= postfixMatch.Length;

			value = rawValue.Substring(startPosition, length);
			valueCoordinates = SourceCodeNavigator.CalculateNodeCoordinates(rawValue, startPosition);

			return true;
		}
	}
}