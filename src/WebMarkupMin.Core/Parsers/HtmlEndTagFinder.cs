using System;
using System.Collections.Concurrent;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers
{
	/// <summary>
	/// HTML end tag finder
	/// </summary>
	internal static class HtmlEndTagFinder
	{
		/// <summary>
		/// Cache of the begin parts of end tags without whitespace characters
		/// </summary>
		private static readonly ConcurrentDictionary<string, string> _endTagBeginPartCache = new();


		/// <summary>
		/// Finds a end tag
		/// </summary>
		/// <param name="context">Markup parsing context</param>
		/// <param name="tagNameInLowercase">Tag name in lowercase</param>
		/// <param name="endTagPosition">Position of end tag</param>
		/// <param name="endTagLength">Length of end tag</param>
		/// <returns>Result of search (<c>true</c> - is found; <c>false</c> - is not found)</returns>
		public static bool TryFind(MarkupParsingContext context, string tagNameInLowercase,
			out int endTagPosition, out int endTagLength)
		{
			bool isFound = false;
			string content = context.SourceCode;
			int searchPosition = context.Position;
			endTagPosition = -1;
			endTagLength = 0;

			string endTagBeginPart = _endTagBeginPartCache.GetOrAdd(tagNameInLowercase,
				key => string.Format("</{0}", key));

			do
			{
				endTagPosition = content.IndexOf(endTagBeginPart, searchPosition, StringComparison.OrdinalIgnoreCase);
				if (endTagPosition == -1)
				{
					break;
				}

				searchPosition = endTagPosition + endTagBeginPart.Length;
				int nonWhitespaceCharPosition = content.IndexOfNonWhitespace(searchPosition);

				if (nonWhitespaceCharPosition == -1)
				{
					break;
				}

				char nonWhitespaceChar = content[nonWhitespaceCharPosition];
				if (nonWhitespaceChar == '>')
				{
					endTagLength = nonWhitespaceCharPosition - endTagPosition + 1;
					isFound = true;
				}
				else
				{
					searchPosition = nonWhitespaceCharPosition;
				}
			}
			while (!isFound);

			return isFound;
		}
	}
}