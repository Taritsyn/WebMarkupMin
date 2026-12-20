using System;
using System.Collections.Generic;

using Xunit;

using WebMarkupMin.Core;
using WebMarkupMin.MsAjax;
using WebMarkupMin.NUglify;
using WebMarkupMin.Yui;

namespace WebMarkupMin.Tests.Integration.Html.Common.Minification
{
	public class HandlingEmbeddedCssCodeMinificationErrorsTests : IDisposable
	{
		private HtmlMinifier _nullMinifier;
		private HtmlMinifier _kristensenMinifier;
		private HtmlMinifier _msAjaxMinifier;
		private HtmlMinifier _nuglifyMinifier;
		private HtmlMinifier _yuiMinifier;


		public HandlingEmbeddedCssCodeMinificationErrorsTests()
		{
			var settings = new HtmlMinificationSettings(true) { MinifyEmbeddedCssCode = true };

			_nullMinifier = new HtmlMinifier(settings, cssMinifier: new NullCssMinifier());
			_kristensenMinifier = new HtmlMinifier(settings, cssMinifier: new KristensenCssMinifier());
			_msAjaxMinifier = new HtmlMinifier(settings, cssMinifier: new MsAjaxCssMinifier());
			_nuglifyMinifier = new HtmlMinifier(settings, cssMinifier: new NUglifyCssMinifier());
			_yuiMinifier = new HtmlMinifier(settings, cssMinifier: new YuiCssMinifier());
		}


		[Fact]
		public void HandlingMinificationErrorsInStyleTag()
		{
			// Arrange
			const string input = "<style type=\"text/css\">\n" +
				"    .main-content a:visited::before {\n" +
				"        content: \"\\2713 ;\n" +
				"    }\n\n" +
				"    .footer {\n" +
				"        background-color: #eee;\n" +
				"        rgba(85, 85, 85, 1;\n" +
				"        text-decoration: none;\n" +
				"    }\n" +
				"</style>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> kristensenErrors = _kristensenMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(0, kristensenErrors.Count);

			Assert.Equal(3, msAjaxErrors.Count);
			Assert.Equal("Unterminated string: \"✓;", msAjaxErrors[0].Message);
			Assert.Equal(4, msAjaxErrors[0].LineNumber);
			Assert.Equal(0, msAjaxErrors[0].ColumnNumber);
			Assert.Equal("Expected expression, found '\"✓;\r\n'", msAjaxErrors[1].Message);
			Assert.Equal(3, msAjaxErrors[1].LineNumber);
			Assert.Equal(18, msAjaxErrors[1].ColumnNumber);
			Assert.Equal("Expected semicolon or closing curly-brace, found 'rgba('", msAjaxErrors[2].Message);
			Assert.Equal(8, msAjaxErrors[2].LineNumber);
			Assert.Equal(9, msAjaxErrors[2].ColumnNumber);

			Assert.Equal(3, nuglifyErrors.Count);
			Assert.Equal("Unterminated string: \"✓;", nuglifyErrors[0].Message);
			Assert.Equal(3, nuglifyErrors[0].LineNumber);
			Assert.Equal(25, nuglifyErrors[0].ColumnNumber);
			Assert.Equal("Expected expression, found '\"✓;\r\n'", nuglifyErrors[1].Message);
			Assert.Equal(3, nuglifyErrors[1].LineNumber);
			Assert.Equal(18, nuglifyErrors[1].ColumnNumber);
			Assert.Equal("Expected semicolon or closing curly-brace, found 'rgba('", nuglifyErrors[2].Message);
			Assert.Equal(8, nuglifyErrors[2].LineNumber);
			Assert.Equal(9, nuglifyErrors[2].ColumnNumber);

			Assert.Equal(0, yuiErrors.Count);
		}

		[Fact]
		public void HandlingMinificationErrorsInStyleTagWithHtmlComment()
		{
			// Arrange
			const string input = "<style type=\"text/css\">\n" +
				"    <!--\n" +
				"    .main-content a:visited::before {\n" +
				"        content: \"\\2713 ;\n" +
				"    }\n\n" +
				"    .footer {\n" +
				"        background-color: #eee;\n" +
				"        rgba(85, 85, 85, 1;\n" +
				"        text-decoration: none;\n" +
				"    }\n" +
				"    -->\n" +
				"</style>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> kristensenErrors = _kristensenMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(0, kristensenErrors.Count);

			Assert.Equal(3, msAjaxErrors.Count);
			Assert.Equal("Unterminated string: \"✓;", msAjaxErrors[0].Message);
			Assert.Equal(5, msAjaxErrors[0].LineNumber);
			Assert.Equal(0, msAjaxErrors[0].ColumnNumber);
			Assert.Equal("Expected expression, found '\"✓;\r\n'", msAjaxErrors[1].Message);
			Assert.Equal(4, msAjaxErrors[1].LineNumber);
			Assert.Equal(18, msAjaxErrors[1].ColumnNumber);
			Assert.Equal("Expected semicolon or closing curly-brace, found 'rgba('", msAjaxErrors[2].Message);
			Assert.Equal(9, msAjaxErrors[2].LineNumber);
			Assert.Equal(9, msAjaxErrors[2].ColumnNumber);

			Assert.Equal(3, nuglifyErrors.Count);
			Assert.Equal("Unterminated string: \"✓;", nuglifyErrors[0].Message);
			Assert.Equal(4, nuglifyErrors[0].LineNumber);
			Assert.Equal(25, nuglifyErrors[0].ColumnNumber);
			Assert.Equal("Expected expression, found '\"✓;\r\n'", nuglifyErrors[1].Message);
			Assert.Equal(4, nuglifyErrors[1].LineNumber);
			Assert.Equal(18, nuglifyErrors[1].ColumnNumber);
			Assert.Equal("Expected semicolon or closing curly-brace, found 'rgba('", nuglifyErrors[2].Message);
			Assert.Equal(9, nuglifyErrors[2].LineNumber);
			Assert.Equal(9, nuglifyErrors[2].ColumnNumber);

			Assert.Equal(0, yuiErrors.Count);
		}

		[Fact]
		public void HandlingMinificationErrorsInStyleTagWithCdataSection()
		{
			// Arrange
			const string input = "<style type=\"text/css\">\n" +
				"    /*<![CDATA[*/\n" +
				"    .main-content a:visited::before {\n" +
				"        content: \"\\2713 ;\n" +
				"    }\n\n" +
				"    .footer {\n" +
				"        background-color: #eee;\n" +
				"        rgba(85, 85, 85, 1;\n" +
				"        text-decoration: none;\n" +
				"    }\n" +
				"    /*]]>*/\n" +
				"</style>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> kristensenErrors = _kristensenMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(0, kristensenErrors.Count);

			Assert.Equal(3, msAjaxErrors.Count);
			Assert.Equal("Unterminated string: \"✓;", msAjaxErrors[0].Message);
			Assert.Equal(5, msAjaxErrors[0].LineNumber);
			Assert.Equal(0, msAjaxErrors[0].ColumnNumber);
			Assert.Equal("Expected expression, found '\"✓;\r\n'", msAjaxErrors[1].Message);
			Assert.Equal(4, msAjaxErrors[1].LineNumber);
			Assert.Equal(18, msAjaxErrors[1].ColumnNumber);
			Assert.Equal("Expected semicolon or closing curly-brace, found 'rgba('", msAjaxErrors[2].Message);
			Assert.Equal(9, msAjaxErrors[2].LineNumber);
			Assert.Equal(9, msAjaxErrors[2].ColumnNumber);

			Assert.Equal(3, nuglifyErrors.Count);
			Assert.Equal("Unterminated string: \"✓;", nuglifyErrors[0].Message);
			Assert.Equal(4, nuglifyErrors[0].LineNumber);
			Assert.Equal(25, nuglifyErrors[0].ColumnNumber);
			Assert.Equal("Expected expression, found '\"✓;\r\n'", nuglifyErrors[1].Message);
			Assert.Equal(4, nuglifyErrors[1].LineNumber);
			Assert.Equal(18, nuglifyErrors[1].ColumnNumber);
			Assert.Equal("Expected semicolon or closing curly-brace, found 'rgba('", nuglifyErrors[2].Message);
			Assert.Equal(9, nuglifyErrors[2].LineNumber);
			Assert.Equal(9, nuglifyErrors[2].ColumnNumber);

			Assert.Equal(0, yuiErrors.Count);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_nullMinifier = null;
			_kristensenMinifier = null;
			_msAjaxMinifier = null;
			_nuglifyMinifier = null;
			_yuiMinifier = null;
		}

		#endregion
	}
}