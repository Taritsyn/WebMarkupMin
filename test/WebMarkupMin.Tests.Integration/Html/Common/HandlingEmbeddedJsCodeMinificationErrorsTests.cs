using System;
using System.Collections.Generic;

using Xunit;

using WebMarkupMin.Core;
using WebMarkupMin.MsAjax;
using WebMarkupMin.NUglify;
using WebMarkupMin.Yui;

namespace WebMarkupMin.Tests.Integration.Html.Common.Minification
{
	public class HandlingEmbeddedJsCodeMinificationErrorsTests : IDisposable
	{
		private HtmlMinifier _nullMinifier;
		private HtmlMinifier _crockfordMinifier;
		private HtmlMinifier _msAjaxMinifier;
		private HtmlMinifier _nuglifyMinifier;
		private HtmlMinifier _yuiMinifier;


		public HandlingEmbeddedJsCodeMinificationErrorsTests()
		{
			var settings = new HtmlMinificationSettings(true) { MinifyEmbeddedJsCode = true };

			_nullMinifier = new HtmlMinifier(settings, jsMinifier: new NullJsMinifier());
			_crockfordMinifier = new HtmlMinifier(settings, jsMinifier: new CrockfordJsMinifier());
			_msAjaxMinifier = new HtmlMinifier(settings, jsMinifier: new MsAjaxJsMinifier());
			_nuglifyMinifier = new HtmlMinifier(settings, jsMinifier: new NUglifyJsMinifier());
			_yuiMinifier = new HtmlMinifier(settings, jsMinifier: new YuiJsMinifier());
		}


		[Fact]
		public void HandlingMinificationErrorsInScriptTag()
		{
			// Arrange
			const string input = "<script type=\"text/javascript\">\n" +
				"    var customWindow = window.open(\"\", \"hello\", \"width=640,height=480\");\n" +
				"    customWindow.document.write(\"Hello, World!);\n" +
				"    customWindow.print(;\n" +
				"</script>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> crockfordErrors = _crockfordMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(1, crockfordErrors.Count);
			Assert.Equal("Unterminated string literal.", crockfordErrors[0].Message);
			Assert.Equal(1, crockfordErrors[0].LineNumber);
			Assert.Equal(32, crockfordErrors[0].ColumnNumber);

			Assert.Equal(4, msAjaxErrors.Count);
			Assert.Equal("Unterminated string constant: \"Hello, World!);", msAjaxErrors[0].Message);
			Assert.Equal(3, msAjaxErrors[0].LineNumber);
			Assert.Equal(33, msAjaxErrors[0].ColumnNumber);
			Assert.Equal("Expected ')': customWindow", msAjaxErrors[1].Message);
			Assert.Equal(4, msAjaxErrors[1].LineNumber);
			Assert.Equal(5, msAjaxErrors[1].ColumnNumber);
			Assert.Equal("Expected expression: ;", msAjaxErrors[2].Message);
			Assert.Equal(4, msAjaxErrors[2].LineNumber);
			Assert.Equal(24, msAjaxErrors[2].ColumnNumber);
			Assert.Equal("Expected ')': ;", msAjaxErrors[3].Message);
			Assert.Equal(4, msAjaxErrors[3].LineNumber);
			Assert.Equal(24, msAjaxErrors[3].ColumnNumber);

			Assert.Equal(4, nuglifyErrors.Count);
			Assert.Equal("Unterminated string constant: \"Hello, World!);", nuglifyErrors[0].Message);
			Assert.Equal(3, nuglifyErrors[0].LineNumber);
			Assert.Equal(33, nuglifyErrors[0].ColumnNumber);
			Assert.Equal("Expected ')': customWindow", nuglifyErrors[1].Message);
			Assert.Equal(4, nuglifyErrors[1].LineNumber);
			Assert.Equal(5, nuglifyErrors[1].ColumnNumber);
			Assert.Equal("Expected expression: ;", nuglifyErrors[2].Message);
			Assert.Equal(4, nuglifyErrors[2].LineNumber);
			Assert.Equal(24, nuglifyErrors[2].ColumnNumber);
			Assert.Equal("Expected ')': ;", nuglifyErrors[3].Message);
			Assert.Equal(4, nuglifyErrors[3].LineNumber);
			Assert.Equal(24, nuglifyErrors[3].ColumnNumber);

			Assert.Equal(3, yuiErrors.Count);
			Assert.Equal("unterminated string literal", yuiErrors[0].Message);
			Assert.Equal(3, yuiErrors[0].LineNumber);
			Assert.Equal(48, yuiErrors[0].ColumnNumber);
			Assert.Equal("syntax error", yuiErrors[1].Message);
			Assert.Equal(3, yuiErrors[1].LineNumber);
			Assert.Equal(48, yuiErrors[1].ColumnNumber);
			Assert.Equal("syntax error", yuiErrors[2].Message);
			Assert.Equal(4, yuiErrors[2].LineNumber);
			Assert.Equal(18, yuiErrors[2].ColumnNumber);
		}

		[Fact]
		public void HandlingMinificationErrorsInScriptTagWithHtmlComment()
		{
			// Arrange
			const string input = "<script type=\"text/javascript\">\n" +
				"    <!--\n" +
				"    var customWindow = window.open(\"\", \"hello\", \"width=640,height=480\");\n" +
				"    customWindow.document.write(\"Hello, World!);\n" +
				"    customWindow.print(;\n" +
				"    //-->\n" +
				"</script>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> crockfordErrors = _crockfordMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(1, crockfordErrors.Count);
			Assert.Equal("Unterminated string literal.", crockfordErrors[0].Message);
			Assert.Equal(3, crockfordErrors[0].LineNumber);
			Assert.Equal(1, crockfordErrors[0].ColumnNumber);

			Assert.Equal(4, msAjaxErrors.Count);
			Assert.Equal("Unterminated string constant: \"Hello, World!);", msAjaxErrors[0].Message);
			Assert.Equal(4, msAjaxErrors[0].LineNumber);
			Assert.Equal(33, msAjaxErrors[0].ColumnNumber);
			Assert.Equal("Expected ')': customWindow", msAjaxErrors[1].Message);
			Assert.Equal(5, msAjaxErrors[1].LineNumber);
			Assert.Equal(5, msAjaxErrors[1].ColumnNumber);
			Assert.Equal("Expected expression: ;", msAjaxErrors[2].Message);
			Assert.Equal(5, msAjaxErrors[2].LineNumber);
			Assert.Equal(24, msAjaxErrors[2].ColumnNumber);
			Assert.Equal("Expected ')': ;", msAjaxErrors[3].Message);
			Assert.Equal(5, msAjaxErrors[3].LineNumber);
			Assert.Equal(24, msAjaxErrors[3].ColumnNumber);

			Assert.Equal(4, nuglifyErrors.Count);
			Assert.Equal("Unterminated string constant: \"Hello, World!);", nuglifyErrors[0].Message);
			Assert.Equal(4, nuglifyErrors[0].LineNumber);
			Assert.Equal(33, nuglifyErrors[0].ColumnNumber);
			Assert.Equal("Expected ')': customWindow", nuglifyErrors[1].Message);
			Assert.Equal(5, nuglifyErrors[1].LineNumber);
			Assert.Equal(5, nuglifyErrors[1].ColumnNumber);
			Assert.Equal("Expected expression: ;", nuglifyErrors[2].Message);
			Assert.Equal(5, nuglifyErrors[2].LineNumber);
			Assert.Equal(24, nuglifyErrors[2].ColumnNumber);
			Assert.Equal("Expected ')': ;", nuglifyErrors[3].Message);
			Assert.Equal(5, nuglifyErrors[3].LineNumber);
			Assert.Equal(24, nuglifyErrors[3].ColumnNumber);

			Assert.Equal(3, yuiErrors.Count);
			Assert.Equal("unterminated string literal", yuiErrors[0].Message);
			Assert.Equal(4, yuiErrors[0].LineNumber);
			Assert.Equal(48, yuiErrors[0].ColumnNumber);
			Assert.Equal("syntax error", yuiErrors[1].Message);
			Assert.Equal(4, yuiErrors[1].LineNumber);
			Assert.Equal(48, yuiErrors[1].ColumnNumber);
			Assert.Equal("syntax error", yuiErrors[2].Message);
			Assert.Equal(5, yuiErrors[2].LineNumber);
			Assert.Equal(18, yuiErrors[2].ColumnNumber);
		}

		[Fact]
		public void HandlingMinificationErrorsInScriptTagWithCdataSection()
		{
			// Arrange
			const string input = "<script type=\"text/javascript\">\n" +
				"    //<![CDATA[\n" +
				"    var customWindow = window.open(\"\", \"hello\", \"width=640,height=480\");\n" +
				"    customWindow.document.write(\"Hello, World!);\n" +
				"    customWindow.print(;\n" +
				"    //]]>\n" +
				"</script>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> crockfordErrors = _crockfordMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(1, crockfordErrors.Count);
			Assert.Equal("Unterminated string literal.", crockfordErrors[0].Message);
			Assert.Equal(3, crockfordErrors[0].LineNumber);
			Assert.Equal(1, crockfordErrors[0].ColumnNumber);

			Assert.Equal(4, msAjaxErrors.Count);
			Assert.Equal("Unterminated string constant: \"Hello, World!);", msAjaxErrors[0].Message);
			Assert.Equal(4, msAjaxErrors[0].LineNumber);
			Assert.Equal(33, msAjaxErrors[0].ColumnNumber);
			Assert.Equal("Expected ')': customWindow", msAjaxErrors[1].Message);
			Assert.Equal(5, msAjaxErrors[1].LineNumber);
			Assert.Equal(5, msAjaxErrors[1].ColumnNumber);
			Assert.Equal("Expected expression: ;", msAjaxErrors[2].Message);
			Assert.Equal(5, msAjaxErrors[2].LineNumber);
			Assert.Equal(24, msAjaxErrors[2].ColumnNumber);
			Assert.Equal("Expected ')': ;", msAjaxErrors[3].Message);
			Assert.Equal(5, msAjaxErrors[3].LineNumber);
			Assert.Equal(24, msAjaxErrors[3].ColumnNumber);

			Assert.Equal(4, nuglifyErrors.Count);
			Assert.Equal("Unterminated string constant: \"Hello, World!);", nuglifyErrors[0].Message);
			Assert.Equal(4, nuglifyErrors[0].LineNumber);
			Assert.Equal(33, nuglifyErrors[0].ColumnNumber);
			Assert.Equal("Expected ')': customWindow", nuglifyErrors[1].Message);
			Assert.Equal(5, nuglifyErrors[1].LineNumber);
			Assert.Equal(5, nuglifyErrors[1].ColumnNumber);
			Assert.Equal("Expected expression: ;", nuglifyErrors[2].Message);
			Assert.Equal(5, nuglifyErrors[2].LineNumber);
			Assert.Equal(24, nuglifyErrors[2].ColumnNumber);
			Assert.Equal("Expected ')': ;", nuglifyErrors[3].Message);
			Assert.Equal(5, nuglifyErrors[3].LineNumber);
			Assert.Equal(24, nuglifyErrors[3].ColumnNumber);

			Assert.Equal(3, yuiErrors.Count);
			Assert.Equal("unterminated string literal", yuiErrors[0].Message);
			Assert.Equal(4, yuiErrors[0].LineNumber);
			Assert.Equal(48, yuiErrors[0].ColumnNumber);
			Assert.Equal("syntax error", yuiErrors[1].Message);
			Assert.Equal(4, yuiErrors[1].LineNumber);
			Assert.Equal(48, yuiErrors[1].ColumnNumber);
			Assert.Equal("syntax error", yuiErrors[2].Message);
			Assert.Equal(5, yuiErrors[2].LineNumber);
			Assert.Equal(18, yuiErrors[2].ColumnNumber);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_nullMinifier = null;
			_crockfordMinifier = null;
			_msAjaxMinifier = null;
			_nuglifyMinifier = null;
			_yuiMinifier = null;
		}

		#endregion
	}
}