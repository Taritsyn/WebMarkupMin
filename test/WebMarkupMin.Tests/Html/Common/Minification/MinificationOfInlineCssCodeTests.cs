using System;

using Xunit;

using WebMarkupMin.Core;

namespace WebMarkupMin.Tests.Html.Common.Minification
{
	public class MinificationOfInlineCssCodeTests : IDisposable
	{
		private HtmlMinifier _keepingInlineCssCodeMinifier;
		private HtmlMinifier _minifyingInlineCssCodeMinifier;


		public MinificationOfInlineCssCodeTests()
		{
			_keepingInlineCssCodeMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { MinifyInlineCssCode = false });
			_minifyingInlineCssCodeMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { MinifyInlineCssCode = true });
		}


		[Fact]
		public void MinificationOfInlineCssCodeInStyleAttribute()
		{
			// Arrange
			const string input = "<a class=\"link-with-icon\" href=\"add_news.do\" " +
				"style=\"color: blue; background-image: url('/images/icons/add.gif');\">Add news</a>"
				;
			const string targetOutputA = "<a class=\"link-with-icon\" href=\"add_news.do\" " +
				"style=\"color: blue; background-image: url('/images/icons/add.gif')\">Add news</a>"
				;
			const string targetOutputB = "<a class=\"link-with-icon\" href=\"add_news.do\" " +
				"style=\"color:blue;background-image:url('/images/icons/add.gif')\">Add news</a>"
				;

			// Act
			string outputA = _keepingInlineCssCodeMinifier.Minify(input).MinifiedContent;
			string outputB = _minifyingInlineCssCodeMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_keepingInlineCssCodeMinifier = null;
			_minifyingInlineCssCodeMinifier = null;
		}

		#endregion
	}
}