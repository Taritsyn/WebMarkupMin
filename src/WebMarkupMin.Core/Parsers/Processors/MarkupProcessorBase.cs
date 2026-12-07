using System;
using System.Runtime.CompilerServices;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// Markup processor
	/// </summary>
	internal abstract class MarkupProcessorBase : IDisposable
	{
		protected InnerMarkupParsingContext _innerContext;


		/// <summary>
		/// Constructs an instance of the markup processor
		/// </summary>
		/// <param name="innerContext">Inner markup parsing context</param>
		public MarkupProcessorBase(InnerMarkupParsingContext innerContext)
		{
			_innerContext = innerContext;
		}


		protected bool ProcessWhitespace()
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;

			int nonWhitespaceCharPosition = content.IndexOfNonWhitespace(currentPosition,
				_innerContext.RemainderLength);
			if (nonWhitespaceCharPosition != -1)
			{
				int whitespaceLength = nonWhitespaceCharPosition - currentPosition;
				if (whitespaceLength > 0)
				{
					_innerContext.IncreasePosition(whitespaceLength);
					isProcessed = true;
				}
			}

			return isProcessed;
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		protected bool ProcessChar(char character)
		{
			bool isProcessed = false;

			if (_innerContext.PeekCurrentChar() == character)
			{
				_innerContext.IncreasePosition(1);
				isProcessed = true;
			}

			return isProcessed;
		}

		protected bool ProcessString(string searchString, bool caseSensitive, out string foundString)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;
			StringComparison comparisonType = caseSensitive ?
				StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
			foundString = string.Empty;

			int searchStringLength = searchString.Length;
			int searchStringPosition = content.IndexOf(searchString, currentPosition, searchStringLength,
				comparisonType);

			if (searchStringPosition == currentPosition)
			{
				foundString = content.Substring(searchStringPosition, searchStringLength);

				_innerContext.IncreasePosition(searchStringLength);
				isProcessed = true;
			}

			return isProcessed;
		}

		protected bool ProcessQuotedString(out string unquotedString, out char quoteChar)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;
			unquotedString = string.Empty;
			quoteChar = '\0';

			char currentChar = _innerContext.PeekCurrentChar();
			if (currentChar == '"' || currentChar == '\'')
			{
				char beginQuoteChar = currentChar;
				int beginQuotePosition = currentPosition;
				int endQuotePosition = content.IndexOf(beginQuoteChar, beginQuotePosition + 1);

				if (endQuotePosition != -1)
				{
					int quotedStringLength = endQuotePosition - beginQuotePosition + 1;
					const int quoteCharCount = 2;

					if (quotedStringLength > quoteCharCount)
					{
						int unquotedStringPosition = beginQuotePosition + 1;
						int unquotedStringLength = quotedStringLength - quoteCharCount;

						unquotedString = content.Substring(unquotedStringPosition, unquotedStringLength);
					}

					quoteChar = beginQuoteChar;

					_innerContext.IncreasePosition(quotedStringLength);
					isProcessed = true;
				}
			}

			return isProcessed;
		}

		#region IDisposable implementation

		/// <summary>
		/// Disposes the HTML document type processor
		/// </summary>
		public virtual void Dispose()
		{
			_innerContext = null;
		}

		#endregion
	}
}