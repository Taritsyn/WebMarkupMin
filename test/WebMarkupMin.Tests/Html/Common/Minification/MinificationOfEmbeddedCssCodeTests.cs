using Xunit;

using WebMarkupMin.Core;

namespace WebMarkupMin.Tests.Html.Common.Minification
{
	public class MinificationOfEmbeddedCssCodeTests
	{
		[Fact]
		public void MinificationOfEmbeddedCssCodeInStyleTag()
		{
			// Arrange
			var keepingEmbeddedCssCodeMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { MinifyEmbeddedCssCode = false });
			var minifyingEmbeddedCssCodeMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { MinifyEmbeddedCssCode = true });

			const string input = "<style>\r\n" +
				"p {\r\n" +
				"  color: red;\r\n" +
				"  font-size: 16px;\r\n" +
				"}\r\n" +
				"\r\n" +
				"h2 {\r\n" +
				"  color: green;\r\n" +
				"}\r\n" +
				"</style>"
				;
			const string targetOutputA = input;
			const string targetOutputB = "<style>" +
				"p{" +
				"color:red;" +
				"font-size:16px" +
				"}" +
				"h2{" +
				"color:green" +
				"}" +
				"</style>"
				;

			// Act
			string output1A = keepingEmbeddedCssCodeMinifier.Minify(input).MinifiedContent;
			string output1B = minifyingEmbeddedCssCodeMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, output1A);
			Assert.Equal(targetOutputB, output1B);
		}
	}
}