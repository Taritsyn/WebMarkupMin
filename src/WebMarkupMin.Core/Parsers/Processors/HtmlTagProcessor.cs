using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using WebMarkupMin.Core.Helpers;
using WebMarkupMin.Core.Resources;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// HTML tag processor
	/// </summary>
	internal sealed class HtmlTagProcessor : MarkupProcessorBase
	{
		private static readonly Regex _startTagBeginPartRegex = new Regex(@"^<(?<tagName>" + CommonRegExps.HtmlTagNamePattern + ")",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _startTagEndPartRegex = new Regex(@"^\s*(?<emptyTagSlash>/)?>",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _endTagRegex = new Regex(@"^<\/(?<tagName>" + CommonRegExps.HtmlTagNamePattern + @")\s*>",
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly Regex _attributeRegex =
			new Regex(@"^\s*(?<name>" + CommonRegExps.HtmlAttributeNamePattern + @")" +
				"(?:" +
					@"\s*(?<equalSign>=)\s*" +
					"(?:" +
						@"(?:""(?<value>[^""]*)"")" +
						@"|(?:'(?<value>[^']*)')" +
						@"|(?<value>[^\s""'`=<>]+)" +
					")?" +
				")?",
				TargetFrameworkShortcuts.PerformanceRegexOptions)
				;

		/// <summary>
		/// Temporary list of attributes
		/// </summary>
		private List<HtmlAttribute> _tempAttributes;


		/// <summary>
		/// Constructs an instance of the HTML tag processor
		/// </summary>
		/// <param name="innerContext">Inner markup parsing context</param>
		public HtmlTagProcessor(InnerMarkupParsingContext innerContext)
			: base(innerContext)
		{ }


		/// <summary>
		/// Process a start tag
		/// </summary>
		/// <param name="tag">Tag</param>
		/// <param name="tagLength">Length of the tag</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public bool ProcessStartTag(out HtmlTag tag, out int tagLength)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			tag = null;
			tagLength = 0;

			_innerContext.SaveState();

			if (ProcessStartTagBeginPart(out string tagName, out string tagNameInLowercase))
			{
				bool isEmptyTag;
				List<HtmlAttribute> attributes = null;

				isProcessed = ProcessStartTagEndPart(out isEmptyTag);
				if (!isProcessed)
				{
					attributes = ProcessAttributes();
					isProcessed = ProcessStartTagEndPart(out isEmptyTag);
				}

				if (isProcessed)
				{
					attributes = attributes ?? [];
					HtmlTagFlags tagFlags = isEmptyTag ? HtmlTagFlags.Empty : HtmlTagFlags.None;
					tag = new HtmlTag(tagName, tagNameInLowercase, attributes, tagFlags);

					_innerContext.RestoreSavedState(out tagLength);
				}
				else
				{
					int currentPosition = _innerContext.Position;
					int invalidCharPosition = SourceCodeNavigator.FindNextNonWhitespaceChar(content,
						currentPosition, _innerContext.RemainderLength);

					int invalidCharOffset = invalidCharPosition - currentPosition;
					if (invalidCharOffset > 0)
					{
						_innerContext.IncreasePosition(invalidCharOffset);
					}

					throw new MarkupParsingException(
						string.Format(Strings.ErrorMessage_InvalidCharactersInStartTag, tagName),
						_innerContext.NodeCoordinates, _innerContext.GetSourceFragment());
				}
			}

			return isProcessed;
		}

		private bool ProcessStartTagBeginPart(out string tagName, out string tagNameInLowercase)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			tagName = string.Empty;
			tagNameInLowercase = string.Empty;

			Match startTagBeginPartMatch = _startTagBeginPartRegex.Match(content, _innerContext.Position,
				_innerContext.RemainderLength);
			if (startTagBeginPartMatch.Success)
			{
				tagName = startTagBeginPartMatch.Groups["tagName"].Value;
				tagNameInLowercase = tagName;
				if (Utils.ContainsUppercaseChars(tagName))
				{
					tagNameInLowercase = tagName.ToLowerInvariant();
				}

				_innerContext.IncreasePosition(startTagBeginPartMatch.Length);
				isProcessed = true;
			}

			return isProcessed;
		}

		private List<HtmlAttribute> ProcessAttributes()
		{
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;
			SourceCodeNodeCoordinates currentCoordinates = _innerContext.NodeCoordinates;

			Match match = _attributeRegex.Match(content, currentPosition, _innerContext.RemainderLength);

			while (match.Success)
			{
				if (_tempAttributes is null)
				{
					_tempAttributes = new List<HtmlAttribute>();
				}

				GroupCollection groups = match.Groups;
				Group nameGroup = groups["name"];
				Group equalSignGroup = groups["equalSign"];
				Group valueGroup = groups["value"];

				string name = nameGroup.Value;
				string nameInLowercase = name;
				if (Utils.ContainsUppercaseChars(name))
				{
					nameInLowercase = name.ToLowerInvariant();
				}
				string value = null;
				char quoteChar = '\0';

				if (equalSignGroup.Success)
				{
					if (valueGroup.Success)
					{
						value = valueGroup.Value;
						if (!string.IsNullOrWhiteSpace(value))
						{
							value = HtmlAttributeValueHelpers.Decode(value);
						}

						char charBeforeValue;
						if (content.TryGetChar(valueGroup.Index - 1, out charBeforeValue))
						{
							quoteChar = charBeforeValue == '"' || charBeforeValue == '\'' ?
								charBeforeValue : '\0';
						}
					}
					else
					{
						value = string.Empty;
					}
				}

				var nameCoordinates = SourceCodeNodeCoordinates.Empty;
				int namePosition = -1;
				if (nameGroup.Success)
				{
					namePosition = nameGroup.Index;
				}

				if (namePosition != -1)
				{
					int lineCount;
					int charRemainderCount;

					SourceCodeNavigator.CalculateLineCount(content, currentPosition,
						namePosition - currentPosition, out lineCount, out charRemainderCount);
					nameCoordinates = SourceCodeNavigator.CalculateAbsoluteNodeCoordinates(
						currentCoordinates, lineCount, charRemainderCount);

					currentPosition = namePosition;
					currentCoordinates = nameCoordinates;
				}

				var valueCoordinates = SourceCodeNodeCoordinates.Empty;
				int valuePosition = -1;
				if (valueGroup.Success)
				{
					valuePosition = valueGroup.Index;
				}

				if (valuePosition != -1)
				{
					int lineCount;
					int charRemainderCount;

					SourceCodeNavigator.CalculateLineCount(content, currentPosition,
						valuePosition - currentPosition, out lineCount, out charRemainderCount);
					valueCoordinates = SourceCodeNavigator.CalculateAbsoluteNodeCoordinates(
						currentCoordinates, lineCount, charRemainderCount);

					currentPosition = valuePosition;
					currentCoordinates = valueCoordinates;
				}

				var attribute = new HtmlAttribute(name, nameInLowercase, value, quoteChar,
					HtmlAttributeType.Unknown, nameCoordinates, valueCoordinates);
				_tempAttributes.Add(attribute);

				_innerContext.IncreasePosition(match.Length);
				match = _attributeRegex.Match(content, _innerContext.Position, _innerContext.RemainderLength);
			}

			int attributeCount = _tempAttributes is not null ? _tempAttributes.Count : 0;
			var attributes = attributeCount > 0 ? _tempAttributes.ToList() : [];

			_tempAttributes?.Clear();

			return attributes;
		}

		private bool ProcessStartTagEndPart(out bool isEmptyTag)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			isEmptyTag = false;

			Match startTagEndPartMatch = _startTagEndPartRegex.Match(content, _innerContext.Position,
				_innerContext.RemainderLength);
			if (startTagEndPartMatch.Success)
			{
				isEmptyTag = startTagEndPartMatch.Groups["emptyTagSlash"].Success;

				_innerContext.IncreasePosition(startTagEndPartMatch.Length);
				isProcessed = true;
			}

			return isProcessed;
		}

		/// <summary>
		/// Process a end tag
		/// </summary>
		/// <param name="tag">Tag</param>
		/// <param name="tagLength">Length of the tag</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public bool ProcessEndTag(out HtmlTag tag, out int tagLength)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			tag = null;
			tagLength = 0;

			Match match = _endTagRegex.Match(content, _innerContext.Position, _innerContext.RemainderLength);
			if (match.Success)
			{
				string tagName = match.Groups["tagName"].Value;
				string tagNameInLowercase = tagName;
				if (Utils.ContainsUppercaseChars(tagName))
				{
					tagNameInLowercase = tagName.ToLowerInvariant();
				}

				tag = new HtmlTag(tagName, tagNameInLowercase, HtmlTagFlags.None);
				tagLength = match.Length;
				isProcessed = true;
			}

			return isProcessed;
		}

		#region IDisposable implementation

		public override void Dispose()
		{
			base.Dispose();

			if (_tempAttributes is not null)
			{
				_tempAttributes.Clear();
				_tempAttributes = null;
			}
		}

		#endregion
	}
}