using System.Collections.Generic;

using WebMarkupMin.Core.Parsers;

namespace WebMarkupMin.Core.Determiners
{
	/// <summary>
	/// Embedded script type determiner
	/// </summary>
	internal sealed class EmbeddedScriptTypeDeterminer : EmbeddedCodeTypeDeterminerBase
	{
		/// <summary>
		/// List of JavaScript content types
		/// </summary>
		private static readonly HashSet<string> _jsContentTypes = new HashSet<string>
		{
			// HTML5
			"text/javascript", "module",

			// Deprecated
			"text/x-javascript", "text/ecmascript", "text/x-ecmascript",
			"application/javascript", "application/x-javascript", "application/ecmascript", "application/x-ecmascript"
		};

		/// <summary>
		/// List of JSON content types
		/// </summary>
		private static readonly HashSet<string> _jsonContentTypes = new HashSet<string>
		{
			"application/json", "application/ld+json", "importmap",

			// Experimental
			"speculationrules"
		};

		/// <summary>
		/// Collection of types of <c>script</c> tags that are processed by HTML minifier
		/// </summary>
		private readonly ISet<string> _processableScriptTypes;


		/// <summary>
		/// Constructs an instance of the embedded script type determiner
		/// </summary>
		/// <param name="processableScriptTypes">Collection of types of <c>script</c> tags that are processed by
		/// HTML minifier</param>
		public EmbeddedScriptTypeDeterminer(ISet<string> processableScriptTypes)
		{
			_processableScriptTypes = processableScriptTypes;
		}


		/// <summary>
		/// Gets a type of embedded script
		/// </summary>
		/// <param name="attributes">List of HTML attributes</param>
		/// <returns>Type of embedded script</returns>
		public EmbeddedCodeType GetEmbeddedScriptType(List<HtmlAttribute> attributes)
		{
			EmbeddedCodeType codeType = EmbeddedCodeType.Unknown;
			string contentType = GetContentType(attributes);
			string language = GetLanguage(attributes);

			if (IsEmbeddedJsCode(contentType, language))
			{
				codeType = EmbeddedCodeType.JavaScript;
			}
			else if (_jsonContentTypes.Contains(contentType))
			{
				codeType = EmbeddedCodeType.Json;
			}
			else if (_processableScriptTypes.Contains(contentType))
			{
				codeType = EmbeddedCodeType.Html;
			}
			else if (contentType == ContentTypeConstants.VbScript || language == "vbscript")
			{
				codeType = EmbeddedCodeType.VbScript;
			}

			return codeType;
		}

		private static string GetLanguage(List<HtmlAttribute> attributes)
		{
			string processedLanguage = string.Empty;

			if (attributes.TryGetValueByNameInLowercase("language", out string language))
			{
				processedLanguage = !string.IsNullOrWhiteSpace(language) ?
					language.ToLowerInvariant() : string.Empty;
			}

			return processedLanguage;
		}

		private static bool IsEmbeddedJsCode(string contentType, string language)
		{
			if (contentType.Length == 0 && language.Length == 0)
			{
				return true;
			}

			if (language == "javascript")
			{
				return true;
			}

			string processedContentType = contentType;
			int semicolonPosition = contentType.IndexOf(';');

			if (semicolonPosition != -1)
			{
				processedContentType = contentType.Substring(0, semicolonPosition);
			}

			return _jsContentTypes.Contains(processedContentType);
		}
	}
}