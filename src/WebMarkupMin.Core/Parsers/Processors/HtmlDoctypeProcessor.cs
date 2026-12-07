using System;
using System.Text.RegularExpressions;

using WebMarkupMin.Core.Resources;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// HTML document type processor
	/// </summary>
	internal static class HtmlDoctypeProcessor
	{
		const string PUBLIC_NAME_PATTERN = @"[a-zA-Z][a-zA-Z0-9\s._:/'""+-]*";

		private static readonly Regex _rootElementRegex = new Regex(@"^" + CommonRegExps.HtmlTagNamePattern,
			TargetFrameworkShortcuts.PerformanceRegexOptions);
		private static readonly string[] _publicities = { HtmlPublicity.Public, HtmlPublicity.System };
		private static readonly Regex _publicIdRegex = new Regex("^" +
			"(?:" +
				@"(?:(?<registration>[-+])//(?<organization>" + PUBLIC_NAME_PATTERN + "))" +
				"|" +
				@"(?<organization>ISO/" + PUBLIC_NAME_PATTERN + ")" +
			")" +
			@"//(?<type>[A-Z]+)" +
			@"\s+(?<name>" + PUBLIC_NAME_PATTERN + ")//(?<language>[A-Z]{2})" +
			@"(?://(?<version>\d+\.\d+)?)?" +
			"$",
			TargetFrameworkShortcuts.PerformanceRegexOptions)
			;


		/// <summary>
		/// Process a document type declaration
		/// </summary>
		/// <param name="context">Inner markup parsing context</param>
		/// <param name="doctype">Document type declaration</param>
		/// <param name="doctypeLength">Length of the document type declaration</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public static bool Process(InnerMarkupParsingContext context, out HtmlDoctype doctype, out int doctypeLength)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			doctype = null;
			doctypeLength = 0;

			context.SaveState();

			if (context.ProcessDoctypeBeginPart() && context.ProcessDoctypeInstruction(out string instruction))
			{
				bool spaceBeforeRootElement = context.ProcessWhitespace();
				SourceCodeNodeCoordinates rootElementCoordinates = context.NodeCoordinates;

				if (context.ProcessRootElement(out string rootElement))
				{
					context.ProcessWhitespace();
					isProcessed = context.ProcessDoctypeEndPart();
					if (isProcessed)
					{
						doctype = new HtmlDoctype(instruction, spaceBeforeRootElement, rootElement);
						context.RestoreSavedState(out doctypeLength);

						return isProcessed;
					}

					if (!spaceBeforeRootElement)
					{
						throw new MarkupParsingException(
							Strings.ErrorMessage_MissingSpaceBeforeDoctypeRootElement,
							rootElementCoordinates,
							SourceCodeNavigator.GetSourceFragment(content, rootElementCoordinates)
						);
					}
				}
				else
				{
					throw new MarkupParsingException(
						Strings.ErrorMessage_DoctypeNotContainRootElement,
						context.NodeCoordinates, context.GetSourceFragment()
					);
				}

				context.ProcessWhitespace();
				if (context.ProcessPublicity(out string publicity))
				{
					HtmlFormalPublicId publicId = null;
					HtmlSystemId systemId = null;

					if (publicity.IgnoreCaseEquals(HtmlPublicity.Public))
					{
						bool spaceBeforePublicId = context.ProcessWhitespace();
						SourceCodeNodeCoordinates publicIdCoordinates = context.NodeCoordinates;

						if (context.ProcessPublicId(out publicId))
						{
							if (!spaceBeforePublicId)
							{
								throw new MarkupParsingException(
									string.Format(Strings.ErrorMessage_NoSpaceBetweenDoctypePublicityAndId, publicity),
									publicIdCoordinates,
									SourceCodeNavigator.GetSourceFragment(content, publicIdCoordinates)
								);
							}
						}
						else
						{
							throw new MarkupParsingException(
								Strings.ErrorMessage_FormalPublicIdNotFound,
								context.NodeCoordinates, context.GetSourceFragment()
							);
						}
					}

					bool spaceBeforeSystemId = context.ProcessWhitespace();
					SourceCodeNodeCoordinates systemIdCoordinates = context.NodeCoordinates;

					if (context.ProcessSystemId(out systemId))
					{
						if (!spaceBeforeSystemId && publicity.IgnoreCaseEquals(HtmlPublicity.System))
						{
							throw new MarkupParsingException(
								string.Format(Strings.ErrorMessage_NoSpaceBetweenDoctypePublicityAndId, publicity),
								systemIdCoordinates,
								SourceCodeNavigator.GetSourceFragment(content, systemIdCoordinates)
							);
						}
					}
					else if (publicity.IgnoreCaseEquals(HtmlPublicity.System))
					{
						throw new MarkupParsingException(
							Strings.ErrorMessage_SystemIdNotFound,
							context.NodeCoordinates, context.GetSourceFragment()
						);
					}

					context.ProcessWhitespace();
					isProcessed = context.ProcessDoctypeEndPart();
					if (isProcessed)
					{
						doctype = new HtmlDoctype(instruction, spaceBeforeRootElement, rootElement, publicity,
							publicId, systemId);
						context.RestoreSavedState(out doctypeLength);

						return isProcessed;
					}
				}

				throw new MarkupParsingException(
					Strings.ErrorMessage_BogusDoctype,
					context.NodeCoordinates, context.GetSourceFragment()
				);
			}

			return isProcessed;
		}

		private static bool ProcessDoctypeBeginPart(this InnerMarkupParsingContext context)
		{
			bool isProcessed = false;

			if (context.PeekCurrentChar() == '<' && context.PeekNextChar() == '!')
			{
				const int beginPartLength = 2;
				context.IncreasePosition(beginPartLength);

				isProcessed = true;
			}

			return isProcessed;
		}

		private static bool ProcessDoctypeInstruction(this InnerMarkupParsingContext context, out string instruction)
		{
			bool isProcessed = context.ProcessString("DOCTYPE", false, out instruction);

			return isProcessed;
		}

		private static bool ProcessDoctypeEndPart(this InnerMarkupParsingContext context)
		{
			bool isProcessed = context.ProcessChar('>');

			return isProcessed;
		}

		private static bool ProcessRootElement(this InnerMarkupParsingContext context, out string rootElement)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			rootElement = string.Empty;

			Match rootElementMatch = _rootElementRegex.Match(content, context.Position,
				context.RemainderLength);
			if (rootElementMatch.Success)
			{
				rootElement = rootElementMatch.Value;

				context.IncreasePosition(rootElementMatch.Length);
				isProcessed = true;
			}

			return isProcessed;
		}

		private static bool ProcessPublicity(this InnerMarkupParsingContext context, out string publicity)
		{
			bool isProcessed = false;
			publicity = string.Empty;

			foreach (string publicitySample in _publicities)
			{
				isProcessed = context.ProcessString(publicitySample, false, out publicity);
				if (isProcessed)
				{
					break;
				}
			}

			return isProcessed;
		}

		private static bool ProcessPublicId(this InnerMarkupParsingContext context, out HtmlFormalPublicId publicId)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			publicId = null;

			GetQuotePositions(content, currentPosition, out int beginQuoteCharPosition, out int endQuoteCharPosition);

			if (beginQuoteCharPosition != -1)
			{
				const int quoteCharLength = 1;
				context.IncreasePosition(quoteCharLength);

				if (endQuoteCharPosition != -1)
				{
					int valuePosition = beginQuoteCharPosition + quoteCharLength;
					int valueLength = endQuoteCharPosition - beginQuoteCharPosition - quoteCharLength;
					if (valueLength == 0)
					{
						throw new MarkupParsingException(
							Strings.ErrorMessage_EmptyFormalPublicId,
							context.NodeCoordinates, context.GetSourceFragment()
						);
					}

					Match publicIdMatch = _publicIdRegex.Match(content, valuePosition, valueLength);
					if (publicIdMatch.Success)
					{
						var publicIdGroups = publicIdMatch.Groups;
						string registration = publicIdGroups["registration"].Value;
						string organization = publicIdGroups["organization"].Value;
						string type = publicIdGroups["type"].Value;
						string name = publicIdGroups["name"].Value;
						string language = publicIdGroups["language"].Value;
						Group versionGroup = publicIdGroups["version"];
						string version = versionGroup.Success ? versionGroup.Value : string.Empty;
						char quoteChar = content[beginQuoteCharPosition];

						publicId = new HtmlFormalPublicId(registration, organization, type, name, language,
							version, quoteChar);

						int publicIdRemainderLength = valuePosition + valueLength + quoteCharLength -
							context.Position;
						context.IncreasePosition(publicIdRemainderLength);
						isProcessed = true;

						return isProcessed;
					}
				}

				throw new MarkupParsingException(
					Strings.ErrorMessage_InvalidFormalPublicId,
					context.NodeCoordinates, context.GetSourceFragment()
				);
			}

			return isProcessed;
		}

		private static bool ProcessSystemId(this InnerMarkupParsingContext context, out HtmlSystemId systemId)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			systemId = null;

			GetQuotePositions(content, currentPosition, out int beginQuoteCharPosition, out int endQuoteCharPosition);

			if (beginQuoteCharPosition != -1)
			{
				const int quoteCharLength = 1;
				context.IncreasePosition(quoteCharLength);

				if (endQuoteCharPosition != -1)
				{
					int valuePosition = beginQuoteCharPosition + quoteCharLength;
					int valueLength = endQuoteCharPosition - beginQuoteCharPosition - quoteCharLength;
					if (valueLength == 0)
					{
						throw new MarkupParsingException(
							Strings.ErrorMessage_EmptySystemId,
							context.NodeCoordinates, context.GetSourceFragment()
						);
					}

					string url = content.Substring(valuePosition, valueLength);
					if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
					{
						char quoteChar = content[beginQuoteCharPosition];
						systemId = new HtmlSystemId(url, quoteChar);

						int identifierRemainderLength = valuePosition + valueLength + quoteCharLength -
							context.Position;
						context.IncreasePosition(identifierRemainderLength);
						isProcessed = true;

						return isProcessed;
					}
				}

				throw new MarkupParsingException(
					Strings.ErrorMessage_InvalidSystemId,
					context.NodeCoordinates, context.GetSourceFragment()
				);
			}

			return isProcessed;
		}

		private static void GetQuotePositions(string sourceCode, int position,
			out int beginQuotePosition, out int endQuotePosition)
		{
			char currentCharValue;
			beginQuotePosition = -1;
			endQuotePosition = -1;

			if (sourceCode.TryGetChar(position, out currentCharValue))
			{
				char quoteChar = currentCharValue == '"' || currentCharValue == '\'' ?
					currentCharValue : '\0';

				if (quoteChar != '\0')
				{
					beginQuotePosition = position;
					endQuotePosition = sourceCode.IndexOf(quoteChar, position + 1);
				}
			}
		}
	}
}