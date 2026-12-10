using System.Collections.Concurrent;
using System.Text.RegularExpressions;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers
{
	/// <summary>
	/// HTML end tag finder
	/// </summary>
	internal static class HtmlEndTagFinder
	{
		/// <summary>
		/// Cache of the regular expressions for working with end tags
		/// </summary>
		private static readonly ConcurrentDictionary<string, Regex> _endTagRegexCache =
			new ConcurrentDictionary<string, Regex>();


		/// <summary>
		/// Finds a end tag
		/// </summary>
		/// <param name="context">Inner markup parsing context</param>
		/// <param name="tagNameInLowercase">Tag name in lowercase</param>
		/// <param name="endTagPosition">Position of end tag</param>
		/// <param name="endTagLength">Length of end tag</param>
		/// <returns>Result of search (<c>true</c> - is found; <c>false</c> - is not found)</returns>
		public static bool TryFind(InnerMarkupParsingContext context, string tagNameInLowercase,
			out int endTagPosition, out int endTagLength)
		{
			bool isFound = false;
			string content = context.SourceCode;
			int searchStartPosition = context.Position;
			int searchContentRemainderLength = context.RemainderLength;
			endTagPosition = -1;
			endTagLength = 0;

			Regex endTagRegex = _endTagRegexCache.GetOrAdd(tagNameInLowercase,
				key => new Regex(@"</" + Regex.Escape(key) + @"\s*>", RegexOptions.IgnoreCase | TargetFrameworkShortcuts.PerformanceRegexOptions));

			Match match = endTagRegex.Match(content, searchStartPosition, searchContentRemainderLength);
			if (match.Success)
			{
				endTagPosition = match.Index;
				endTagLength = match.Length;

				isFound = true;
			}

			return isFound;
		}
	}
}