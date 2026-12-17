using System;

using Xunit;

using WebMarkupMin.Core;

namespace WebMarkupMin.Tests.Html.Common.Minification
{
	public class ProcessingCdataSectionsInScriptsAndStylesTests : IDisposable
	{
		private HtmlMinifier _minifier;
		private HtmlMinifier _removingWhitespaceMinifier;
		private HtmlMinifier _removingCdataSectionsMinifier;


		public ProcessingCdataSectionsInScriptsAndStylesTests()
		{
			_minifier = new HtmlMinifier(new HtmlMinificationSettings(true));
			_removingWhitespaceMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { WhitespaceMinificationMode = WhitespaceMinificationMode.Medium });
			_removingCdataSectionsMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { RemoveCdataSectionsFromScriptsAndStyles = true });
		}


		[Fact]
		public void ProcessingCdataSectionsInStyleTags()
		{
			// Arrange
			const string input = "<style>\r\n" +
				"<![CDATA[\r\n" +
				"\tp { color: #f00; } \r\n" +
				"]]>\r\n" +
				"</style>"
				;
			const string targetOutputA = "<style>" +
				"<![CDATA[" +
				"\tp { color: #f00; } " +
				"]]>" +
				"</style>"
				;
			const string targetOutputB = "<style>" +
				"<![CDATA[" +
				"p { color: #f00; }" +
				"]]>" +
				"</style>"
				;
			const string targetOutputC = "<style>" +
				"\tp { color: #f00; } " +
				"</style>"
				;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingCssCdataSectionsInStyleTags()
		{
			// Arrange
			const string input1 = "<style>\r\n" +
				"/*<![CDATA[*/\r\n" +
				"\tp { color: #f00; } \r\n" +
				"/*]]>*/\r\n" +
				"</style>"
				;
			const string targetOutput1A = "<style>" +
				"/*<![CDATA[*/" +
				"\tp { color: #f00; } " +
				"/*]]>*/" +
				"</style>"
				;
			const string targetOutput1B = "<style>" +
				"/*<![CDATA[*/" +
				"p { color: #f00; }" +
				"/*]]>*/" +
				"</style>"
				;
			const string targetOutput1C = "<style>" +
				"\tp { color: #f00; } " +
				"</style>"
				;

			const string input2 = "<style>\r\n" +
				"/* <![CDATA[ */\r\n" +
				"\tp { color: #f00; } \r\n" +
				"/* ]]> */\r\n" +
				"</style>"
				;
			const string targetOutput2A = "<style>" +
				"/*<![CDATA[*/" +
				"\tp { color: #f00; } " +
				"/*]]>*/" +
				"</style>"
				;
			const string targetOutput2B = "<style>" +
				"/*<![CDATA[*/" +
				"p { color: #f00; }" +
				"/*]]>*/" +
				"</style>"
				;
			const string targetOutput2C = "<style>" +
				"\tp { color: #f00; } " +
				"</style>"
				;

			// Act
			string output1A = _minifier.Minify(input1).MinifiedContent;
			string output1B = _removingWhitespaceMinifier.Minify(input1).MinifiedContent;
			string output1C = _removingCdataSectionsMinifier.Minify(input1).MinifiedContent;

			string output2A = _minifier.Minify(input2).MinifiedContent;
			string output2B = _removingWhitespaceMinifier.Minify(input2).MinifiedContent;
			string output2C = _removingCdataSectionsMinifier.Minify(input2).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput1A, output1A);
			Assert.Equal(targetOutput1B, output1B);
			Assert.Equal(targetOutput1C, output1C);

			Assert.Equal(targetOutput2A, output2A);
			Assert.Equal(targetOutput2B, output2B);
			Assert.Equal(targetOutput2C, output2C);
		}

		[Fact]
		public void ProcessingCssMaxCompatibleCdataSectionsInStyleTags()
		{
			// Arrange
			const string input1 = "<style>\r\n" +
				"<!--/*--><![CDATA[/*><!--*/\r\n" +
				"\tp { color: #f00; } \r\n" +
				"/*]]>*/-->\r\n" +
				"</style>"
				;
			const string targetOutput1A = "<style>" +
				"<!--/*--><![CDATA[/*><!--*/" +
				"\tp { color: #f00; } " +
				"/*]]>*/-->" +
				"</style>"
				;
			const string targetOutput1B = "<style>" +
				"<!--/*--><![CDATA[/*><!--*/" +
				"p { color: #f00; }" +
				"/*]]>*/-->" +
				"</style>"
				;
			const string targetOutput1C = "<style>" +
				"\tp { color: #f00; } " +
				"</style>"
				;

			const string input2 = "<style>\r\n" +
				"<!-- /* --><![CDATA[ /* ><!-- */\r\n" +
				"\tp { color: #f00; } \r\n" +
				"/* ]]> */ -->\r\n" +
				"</style>"
				;
			const string targetOutput2A = "<style>" +
				"<!--/*--><![CDATA[/*><!--*/" +
				"\tp { color: #f00; } " +
				"/*]]>*/-->" +
				"</style>"
				;
			const string targetOutput2B = "<style>" +
				"<!--/*--><![CDATA[/*><!--*/" +
				"p { color: #f00; }" +
				"/*]]>*/-->" +
				"</style>"
				;
			const string targetOutput2C = "<style>" +
				"\tp { color: #f00; } " +
				"</style>"
				;

			// Act
			string output1A = _minifier.Minify(input1).MinifiedContent;
			string output1B = _removingWhitespaceMinifier.Minify(input1).MinifiedContent;
			string output1C = _removingCdataSectionsMinifier.Minify(input1).MinifiedContent;

			string output2A = _minifier.Minify(input2).MinifiedContent;
			string output2B = _removingWhitespaceMinifier.Minify(input2).MinifiedContent;
			string output2C = _removingCdataSectionsMinifier.Minify(input2).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput1A, output1A);
			Assert.Equal(targetOutput1B, output1B);
			Assert.Equal(targetOutput1C, output1C);

			Assert.Equal(targetOutput2A, output2A);
			Assert.Equal(targetOutput2B, output2B);
			Assert.Equal(targetOutput2C, output2C);
		}

		[Fact]
		public void ProcessingCdataSectionsInStyleTagsInsideSvgTags()
		{
			// Arrange
			const string input = "<svg version=\"1.1\" width=\"10cm\" height=\"5cm\" viewBox=\"0 0 1000 500\">\r\n" +
				"	<defs>\r\n" +
				"		<style>\r\n" +
				"<![CDATA[" +
				"		rect {\r\n" +
				"			fill: red;\r\n" +
				"			stroke: blue;\r\n" +
				"			stroke-width: 3;\r\n" +
				"		}\r\n" +
				"]]>" +
				"</style>\r\n" +
				"	</defs>\r\n" +
				"	<rect x=\"200\" y=\"100\" width=\"600\" height=\"300\" />\r\n" +
				"</svg>"
				;
			const string targetOutputA = "<svg version=\"1.1\" width=\"10cm\" height=\"5cm\" viewBox=\"0 0 1000 500\">\r\n" +
				"	<defs>\r\n" +
				"		<style>" +
				"<![CDATA[" +
				"		rect {\r\n" +
				"			fill: red;\r\n" +
				"			stroke: blue;\r\n" +
				"			stroke-width: 3;\r\n" +
				"		}" +
				"]]>" +
				"</style>\r\n" +
				"	</defs>\r\n" +
				"	<rect x=\"200\" y=\"100\" width=\"600\" height=\"300\" />\r\n" +
				"</svg>"
				;
			const string targetOutputB = "<svg version=\"1.1\" width=\"10cm\" height=\"5cm\" viewBox=\"0 0 1000 500\">" +
				"<defs>" +
				"<style>" +
				"<![CDATA[" +
				"rect {\r\n" +
				"			fill: red;\r\n" +
				"			stroke: blue;\r\n" +
				"			stroke-width: 3;\r\n" +
				"		}" +
				"]]>" +
				"</style>" +
				"</defs>" +
				"<rect x=\"200\" y=\"100\" width=\"600\" height=\"300\" />" +
				"</svg>"
				;
			const string targetOutputC = targetOutputA;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingCssCdataSectionsInStyleTagsInsideSvgTags()
		{
			// Arrange
			const string input = "<svg width=\"100%\" height=\"100%\" viewBox=\"0 0 100 100\">\r\n" +
				"	<style>\r\n" +
				"	/* <![CDATA[ */\r\n" +
				"	circle {\r\n" +
				"		fill: orange;\r\n" +
				"		stroke: black;\r\n" +
				"		stroke-width: 10px; // Note that the value of a pixel depend on the viewBox\r\n" +
				"	}\r\n" +
				"	/* ]]> */\r\n" +
				"	</style>\r\n" +
				"	<circle cx=\"50\" cy=\"50\" r=\"40\"/>\r\n" +
				"</svg>"
				;
			const string targetOutputA = "<svg width=\"100%\" height=\"100%\" viewBox=\"0 0 100 100\">\r\n" +
				"	<style>" +
				"/*<![CDATA[*/" +
				"	circle {\r\n" +
				"		fill: orange;\r\n" +
				"		stroke: black;\r\n" +
				"		stroke-width: 10px; // Note that the value of a pixel depend on the viewBox\r\n" +
				"	}" +
				"/*]]>*/" +
				"</style>\r\n" +
				"	<circle cx=\"50\" cy=\"50\" r=\"40\" />\r\n" +
				"</svg>"
				;
			const string targetOutputB = "<svg width=\"100%\" height=\"100%\" viewBox=\"0 0 100 100\">" +
				"<style>" +
				"/*<![CDATA[*/" +
				"circle {\r\n" +
				"		fill: orange;\r\n" +
				"		stroke: black;\r\n" +
				"		stroke-width: 10px; // Note that the value of a pixel depend on the viewBox\r\n" +
				"	}" +
				"/*]]>*/" +
				"</style>" +
				"<circle cx=\"50\" cy=\"50\" r=\"40\" />" +
				"</svg>"
				;
			const string targetOutputC = targetOutputA;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingCssCdataSectionsInStyleTagsWithCssContentType()
		{
			// Arrange
			const string input = "<style type=\"text/css\">\r\n" +
				"/* <![CDATA[ */\r\n" +
				"	span.hooray { content: ' Ура!'; } \r\n" +
				"/* ]]> */\r\n" +
				"</style>"
				;
			const string targetOutputA = "<style type=\"text/css\">" +
				"/*<![CDATA[*/" +
				"	span.hooray { content: ' Ура!'; } " +
				"/*]]>*/" +
				"</style>"
				;
			const string targetOutputB = "<style type=\"text/css\">" +
				"/*<![CDATA[*/" +
				"span.hooray { content: ' Ура!'; }" +
				"/*]]>*/" +
				"</style>"
				;
			const string targetOutputC = "<style type=\"text/css\">" +
				"	span.hooray { content: ' Ура!'; } " +
				"</style>"
				;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingCdataSectionsInScriptTags()
		{
			// Arrange
			const string input = "<script>\r\n" +
				"	<![CDATA[\r\n" +
				"	// is the variable a non-negative integer less than 15?\r\n" +
				"	if (variable < 15 && variable >= 0) {\r\n" +
				"		doSomething();\r\n" +
				"	}\r\n" +
				"	]]>\r\n" +
				"</script>"
				;
			const string targetOutputA = "<script>" +
				"<![CDATA[\r\n" +
				"	// is the variable a non-negative integer less than 15?\r\n" +
				"	if (variable < 15 && variable >= 0) {\r\n" +
				"		doSomething();\r\n" +
				"	}\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutputB = "<script>" +
				"<![CDATA[\r\n" +
				"// is the variable a non-negative integer less than 15?\r\n" +
				"	if (variable < 15 && variable >= 0) {\r\n" +
				"		doSomething();\r\n" +
				"	}\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutputC = "<script>" +
				"	// is the variable a non-negative integer less than 15?\r\n" +
				"	if (variable < 15 && variable >= 0) {\r\n" +
				"		doSomething();\r\n" +
				"	}" +
				"</script>"
				;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingJsCdataSectionsInScriptTags()
		{
			// Arrange
			const string input1 = "<script>\r\n" +
				"//<![CDATA[\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//]]>" +
				"\r\n</script>"
				;
			const string targetOutput1A = "<script>" +
				"//<![CDATA[\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput1B = "<script>" +
				"//<![CDATA[\r\n" +
				"alert('Hooray!');" +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput1C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			const string input2 = "<script>\r\n" +
				"// <![CDATA[\r\n" +
				"\talert('Hooray!'); " +
				"\r\n// ]]>" +
				"\r\n</script>"
				;
			const string targetOutput2A = "<script>" +
				"//<![CDATA[\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput2B = "<script>" +
				"//<![CDATA[\r\n" +
				"alert('Hooray!');" +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput2C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			const string input3 = "<script>\r\n" +
				"// <![CDATA[ alert('Test 1'); \r\n" +
				"\talert('Test 2'); " +
				"\r\n//\talert('Test 3'); ]]>" +
				"\r\n</script>"
				;
			const string targetOutput3A = "<script>" +
				"//<![CDATA[\r\n" +
				"\talert('Test 2'); " +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput3B = "<script>" +
				"//<![CDATA[\r\n" +
				"alert('Test 2');" +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput3C = "<script>" +
				"\talert('Test 2'); " +
				"</script>"
				;

			const string input4 = "<script>\r\n" +
				"/*<![CDATA[*/\r\n" +
				"\talert('Hooray!'); " +
				"\r\n/*]]>*" +
				"/\r\n</script>"
				;
			const string targetOutput4A = "<script>" +
				"//<![CDATA[\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput4B = "<script>" +
				"//<![CDATA[\r\n" +
				"alert('Hooray!');" +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput4C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			const string input5 = "<script>\r\n" +
				"/* <![CDATA[ */\r\n" +
				"\talert('Hooray!'); " +
				"\r\n/* ]]> */" +
				"\r\n</script>"
				;
			const string targetOutput5A = "<script>" +
				"//<![CDATA[\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput5B = "<script>" +
				"//<![CDATA[\r\n" +
				"alert('Hooray!');" +
				"\r\n//]]>" +
				"</script>"
				;
			const string targetOutput5C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			// Act
			string output1A = _minifier.Minify(input1).MinifiedContent;
			string output1B = _removingWhitespaceMinifier.Minify(input1).MinifiedContent;
			string output1C = _removingCdataSectionsMinifier.Minify(input1).MinifiedContent;

			string output2A = _minifier.Minify(input2).MinifiedContent;
			string output2B = _removingWhitespaceMinifier.Minify(input2).MinifiedContent;
			string output2C = _removingCdataSectionsMinifier.Minify(input2).MinifiedContent;

			string output3A = _minifier.Minify(input3).MinifiedContent;
			string output3B = _removingWhitespaceMinifier.Minify(input3).MinifiedContent;
			string output3C = _removingCdataSectionsMinifier.Minify(input3).MinifiedContent;

			string output4A = _minifier.Minify(input4).MinifiedContent;
			string output4B = _removingWhitespaceMinifier.Minify(input4).MinifiedContent;
			string output4C = _removingCdataSectionsMinifier.Minify(input4).MinifiedContent;

			string output5A = _minifier.Minify(input5).MinifiedContent;
			string output5B = _removingWhitespaceMinifier.Minify(input5).MinifiedContent;
			string output5C = _removingCdataSectionsMinifier.Minify(input5).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput1A, output1A);
			Assert.Equal(targetOutput1B, output1B);
			Assert.Equal(targetOutput1C, output1C);

			Assert.Equal(targetOutput2A, output2A);
			Assert.Equal(targetOutput2B, output2B);
			Assert.Equal(targetOutput2C, output2C);

			Assert.Equal(targetOutput3A, output3A);
			Assert.Equal(targetOutput3B, output3B);
			Assert.Equal(targetOutput3C, output3C);

			Assert.Equal(targetOutput4A, output4A);
			Assert.Equal(targetOutput4B, output4B);
			Assert.Equal(targetOutput4C, output4C);

			Assert.Equal(targetOutput5A, output5A);
			Assert.Equal(targetOutput5B, output5B);
			Assert.Equal(targetOutput5C, output5C);
		}

		[Fact]
		public void ProcessingJsMaxCompatibleCdataSectionsInScriptTags()
		{
			// Arrange
			const string input1 = "<script>\r\n" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//--><!]]>" +
				"\r\n</script>"
				;
			const string targetOutput1A = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput1B = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"alert('Hooray!');" +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput1C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			const string input2 = "<script>\r\n" +
				"<!-- // --><![CDATA[ // ><!-- \r\n" +
				"\talert('Hooray!'); " +
				"\r\n // --><!]]>" +
				"\r\n</script>"
				;
			const string targetOutput2A = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput2B = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"alert('Hooray!');" +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput2C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			const string input3 = "<script>\r\n" +
				"<!--/*--><![CDATA[/*><!--*/\r\n" +
				"\talert('Hooray!'); " +
				"\r\n/*]]>*/-->" +
				"\r\n</script>"
				;
			const string targetOutput3A = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput3B = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"alert('Hooray!');" +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput3C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			const string input4 = "<script>\r\n" +
				"<!-- /* --><![CDATA[ /* ><!-- */ \r\n" +
				"\talert('Hooray!'); " +
				"\r\n/* ]]> */ -->" +
				"\r\n</script>"
				;
			const string targetOutput4A = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"\talert('Hooray!'); " +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput4B = "<script>" +
				"<!--//--><![CDATA[//><!--\r\n" +
				"alert('Hooray!');" +
				"\r\n//--><!]]>" +
				"</script>"
				;
			const string targetOutput4C = "<script>" +
				"\talert('Hooray!'); " +
				"</script>"
				;

			// Act
			string output1A = _minifier.Minify(input1).MinifiedContent;
			string output1B = _removingWhitespaceMinifier.Minify(input1).MinifiedContent;
			string output1C = _removingCdataSectionsMinifier.Minify(input1).MinifiedContent;

			string output2A = _minifier.Minify(input2).MinifiedContent;
			string output2B = _removingWhitespaceMinifier.Minify(input2).MinifiedContent;
			string output2C = _removingCdataSectionsMinifier.Minify(input2).MinifiedContent;

			string output3A = _minifier.Minify(input3).MinifiedContent;
			string output3B = _removingWhitespaceMinifier.Minify(input3).MinifiedContent;
			string output3C = _removingCdataSectionsMinifier.Minify(input3).MinifiedContent;

			string output4A = _minifier.Minify(input4).MinifiedContent;
			string output4B = _removingWhitespaceMinifier.Minify(input4).MinifiedContent;
			string output4C = _removingCdataSectionsMinifier.Minify(input4).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput1A, output1A);
			Assert.Equal(targetOutput1B, output1B);
			Assert.Equal(targetOutput1C, output1C);

			Assert.Equal(targetOutput2A, output2A);
			Assert.Equal(targetOutput2B, output2B);
			Assert.Equal(targetOutput2C, output2C);

			Assert.Equal(targetOutput3A, output3A);
			Assert.Equal(targetOutput3B, output3B);
			Assert.Equal(targetOutput3C, output3C);

			Assert.Equal(targetOutput4A, output4A);
			Assert.Equal(targetOutput4B, output4B);
			Assert.Equal(targetOutput4C, output4C);
		}

		[Fact]
		public void ProcessingJsCdataSectionsInScriptTagsWithJsLanguage()
		{
			// Arrange
			const string input = "<script language=\"JavaScript\">\r\n" +
				"/* <![CDATA[ */\r\n" +
				"	alert('Ура!'); \r\n" +
				"/* ]]> */\r\n" +
				"</script>"
				;
			const string targetOutputA = "<script language=\"JavaScript\">" +
				"//<![CDATA[\r\n" +
				"	alert('Ура!'); \r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutputB = "<script language=\"JavaScript\">" +
				"//<![CDATA[\r\n" +
				"alert('Ура!');\r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutputC = "<script language=\"JavaScript\">" +
				"	alert('Ура!'); " +
				"</script>"
				;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingJsCdataSectionsInScriptTagsWithJsContentTypes()
		{
			// Arrange
			const string input1 = "<script type=\"text/javascript\">\r\n" +
				"/* <![CDATA[ */\r\n" +
				"	alert('Ура!'); \r\n" +
				"/* ]]> */\r\n" +
				"</script>"
				;
			const string targetOutput1A = "<script type=\"text/javascript\">" +
				"//<![CDATA[\r\n" +
				"	alert('Ура!'); \r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput1B = "<script type=\"text/javascript\">" +
				"//<![CDATA[\r\n" +
				"alert('Ура!');\r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput1C = "<script type=\"text/javascript\">" +
				"	alert('Ура!'); " +
				"</script>"
				;

			const string input2 = "<script type=\"text/ecmascript\">\r\n" +
				"/* <![CDATA[ */\r\n" +
				"	alert('Ура!'); \r\n" +
				"/* ]]> */\r\n" +
				"</script>"
				;
			const string targetOutput2A = "<script type=\"text/ecmascript\">" +
				"//<![CDATA[\r\n" +
				"	alert('Ура!'); \r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput2B = "<script type=\"text/ecmascript\">" +
				"//<![CDATA[\r\n" +
				"alert('Ура!');\r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput2C = "<script type=\"text/ecmascript\">" +
				"	alert('Ура!'); " +
				"</script>"
				;

			const string input3 = "<script type=\"application/ecmascript\">\r\n" +
				"/* <![CDATA[ */\r\n" +
				"	alert('Ура!'); \r\n" +
				"/* ]]> */\r\n" +
				"</script>"
				;
			const string targetOutput3A = "<script type=\"application/ecmascript\">" +
				"//<![CDATA[\r\n" +
				"	alert('Ура!'); \r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput3B = "<script type=\"application/ecmascript\">" +
				"//<![CDATA[\r\n" +
				"alert('Ура!');\r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput3C = "<script type=\"application/ecmascript\">" +
				"	alert('Ура!'); " +
				"</script>"
				;

			const string input4 = "<script type=\"application/javascript\">\r\n" +
				"/* <![CDATA[ */\r\n" +
				"	alert('Ура!'); \r\n" +
				"/* ]]> */\r\n" +
				"</script>"
				;
			const string targetOutput4A = "<script type=\"application/javascript\">" +
				"//<![CDATA[\r\n" +
				"	alert('Ура!'); \r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput4B = "<script type=\"application/javascript\">" +
				"//<![CDATA[\r\n" +
				"alert('Ура!');\r\n" +
				"//]]>" +
				"</script>"
				;
			const string targetOutput4C = "<script type=\"application/javascript\">" +
				"	alert('Ура!'); " +
				"</script>"
				;

			// Act
			string output1A = _minifier.Minify(input1).MinifiedContent;
			string output1B = _removingWhitespaceMinifier.Minify(input1).MinifiedContent;
			string output1C = _removingCdataSectionsMinifier.Minify(input1).MinifiedContent;

			string output2A = _minifier.Minify(input2).MinifiedContent;
			string output2B = _removingWhitespaceMinifier.Minify(input2).MinifiedContent;
			string output2C = _removingCdataSectionsMinifier.Minify(input2).MinifiedContent;

			string output3A = _minifier.Minify(input3).MinifiedContent;
			string output3B = _removingWhitespaceMinifier.Minify(input3).MinifiedContent;
			string output3C = _removingCdataSectionsMinifier.Minify(input3).MinifiedContent;

			string output4A = _minifier.Minify(input4).MinifiedContent;
			string output4B = _removingWhitespaceMinifier.Minify(input4).MinifiedContent;
			string output4C = _removingCdataSectionsMinifier.Minify(input4).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput1A, output1A);
			Assert.Equal(targetOutput1B, output1B);
			Assert.Equal(targetOutput1C, output1C);

			Assert.Equal(targetOutput2A, output2A);
			Assert.Equal(targetOutput2B, output2B);
			Assert.Equal(targetOutput2C, output2C);

			Assert.Equal(targetOutput3A, output3A);
			Assert.Equal(targetOutput3B, output3B);
			Assert.Equal(targetOutput3C, output3C);

			Assert.Equal(targetOutput4A, output4A);
			Assert.Equal(targetOutput4B, output4B);
			Assert.Equal(targetOutput4C, output4C);
		}

		[Fact]
		public void ProcessingCdataSectionsInScriptTagsWithVbsLanguage()
		{
			// Arrange
			const string input = "<script language=\"VBScript\">\r\n" +
				"<![CDATA[\r\n" +
				"	Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function\r\n" +
				"]]>\r\n" +
				"</script>"
				;
			const string targetOutputA = "<script language=\"VBScript\">" +
				"<![CDATA[\r\n" +
				"	Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutputB = "<script language=\"VBScript\">" +
				"<![CDATA[\r\n" +
				"Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutputC = "<script language=\"VBScript\">" +
				"	Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function" +
				"</script>"
				;

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingCdataSectionsInScriptTagsWithVbsContentType()
		{
			// Arrange
			const string input = "<script type=\"text/vbscript\">\r\n" +
				"<![CDATA[\r\n" +
				"	Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function\r\n" +
				"]]>\r\n" +
				"</script>"
				;
			const string targetOutputA = "<script type=\"text/vbscript\">" +
				"<![CDATA[\r\n" +
				"	Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutputB = "<script type=\"text/vbscript\">" +
				"<![CDATA[\r\n" +
				"Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutputC = "<script type=\"text/vbscript\">" +
				"	Function CanDeliver(Dt)\r\n" +
				"		CanDeliver = (CDate(Dt) - Now()) > 2\r\n" +
				"	End Function" +
				"</script>";

			// Act
			string outputA = _minifier.Minify(input).MinifiedContent;
			string outputB = _removingWhitespaceMinifier.Minify(input).MinifiedContent;
			string outputC = _removingCdataSectionsMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
			Assert.Equal(targetOutputC, outputC);
		}

		[Fact]
		public void ProcessingCdataSectionsInScriptTagsWithJsonContentTypes()
		{
			// Arrange
			const string input1 = "<script type=\"application/json\">\r\n" +
				"<![CDATA[\r\n" +
				"{\r\n" +
				"  \"vars\" : {\r\n" +
				"    \"gtag_id\": \"UA-39595497-1\",\r\n" +
				"    \"config\" : {\r\n" +
				"      \"UA-39595497-1\": { \"groups\": \"default\" }\r\n" +
				"    }\r\n" +
				"  }\r\n" +
				"}\r\n" +
				"]]>\r\n" +
				"</script>"
				;
			const string targetOutput1A = "<script type=\"application/json\">" +
				"<![CDATA[\r\n" +
				"{\r\n" +
				"  \"vars\" : {\r\n" +
				"    \"gtag_id\": \"UA-39595497-1\",\r\n" +
				"    \"config\" : {\r\n" +
				"      \"UA-39595497-1\": { \"groups\": \"default\" }\r\n" +
				"    }\r\n" +
				"  }\r\n" +
				"}\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutput1B = "<script type=\"application/json\">" +
				"<![CDATA[\r\n" +
				"{\r\n" +
				"  \"vars\" : {\r\n" +
				"    \"gtag_id\": \"UA-39595497-1\",\r\n" +
				"    \"config\" : {\r\n" +
				"      \"UA-39595497-1\": { \"groups\": \"default\" }\r\n" +
				"    }\r\n" +
				"  }\r\n" +
				"}\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutput1C = "<script type=\"application/json\">" +
				"{\r\n" +
				"  \"vars\" : {\r\n" +
				"    \"gtag_id\": \"UA-39595497-1\",\r\n" +
				"    \"config\" : {\r\n" +
				"      \"UA-39595497-1\": { \"groups\": \"default\" }\r\n" +
				"    }\r\n" +
				"  }\r\n" +
				"}" +
				"</script>"
				;

			const string input2 = "<script type=\"application/ld+json\">\r\n" +
				"<![CDATA[\r\n" +
				"{\r\n" +
				"	\"@context\": \"http:\\/\\/schema.org\",\r\n" +
				"	\"@type\": \"Article\",\r\n" +
				"	\"mainEntityOfPage\": {\r\n" +
				"		\"@type\": \"WebPage\",\r\n" +
				"		\"@id\": \"https:\\/\\/habr.com\\/ru\\/post\\/306484\\/\"\r\n" +
				"	},\r\n" +
				"	\"headline\": \"Переходим на WebMarkupMin 2.X\",\r\n" +
				"	\"datePublished\": \"2016-07-26T22:47:45+03:00\",\r\n" +
				"	\"dateModified\": \"2016-07-27T09:40:50+03:00\",\r\n" +
				"	\"author\": {\r\n" +
				"		\"@type\": \"Person\",\r\n" +
				"		\"name\": \"Андрей Тарицын\"\r\n" +
				"	},\r\n" +
				"	\"publisher\": {\r\n" +
				"		\"@type\": \"Organization\",\r\n" +
				"		\"name\": \"Habr\",\r\n" +
				"		\"logo\": {\r\n" +
				"			\"@type\": \"ImageObject\",\r\n" +
				"			\"url\": \"https:\\/\\/dr.habracdn.net\\/habrcom\\/images\\/habr_google.png\"\r\n" +
				"		}\r\n" +
				"	},\r\n" +
				"	\"description\": \"Весной прошлого года, когда ASP.NET 5 был еще в стадии Beta 3, " +
				"я начал получать от пользователей письма с просьбами сделать WebMarkupMin совместимым " +
				"с DNX 4.5.1...\",\r\n" +
				"	\"image\": [\r\n" +
				"		\"https:\\/\\/habrastorage.org\\/getpro\\/habr\\/post_images\\/560\\/f32\\/1b2\\/560f321b29f23528ac5ccd18035783d1.png\"\r\n" +
				"	]\r\n" +
				"}\r\n" +
				"]]>\r\n" +
				"</script>"
				;
			const string targetOutput2A = "<script type=\"application/ld+json\">" +
				"<![CDATA[\r\n" +
				"{\r\n" +
				"	\"@context\": \"http:\\/\\/schema.org\",\r\n" +
				"	\"@type\": \"Article\",\r\n" +
				"	\"mainEntityOfPage\": {\r\n" +
				"		\"@type\": \"WebPage\",\r\n" +
				"		\"@id\": \"https:\\/\\/habr.com\\/ru\\/post\\/306484\\/\"\r\n" +
				"	},\r\n" +
				"	\"headline\": \"Переходим на WebMarkupMin 2.X\",\r\n" +
				"	\"datePublished\": \"2016-07-26T22:47:45+03:00\",\r\n" +
				"	\"dateModified\": \"2016-07-27T09:40:50+03:00\",\r\n" +
				"	\"author\": {\r\n" +
				"		\"@type\": \"Person\",\r\n" +
				"		\"name\": \"Андрей Тарицын\"\r\n" +
				"	},\r\n" +
				"	\"publisher\": {\r\n" +
				"		\"@type\": \"Organization\",\r\n" +
				"		\"name\": \"Habr\",\r\n" +
				"		\"logo\": {\r\n" +
				"			\"@type\": \"ImageObject\",\r\n" +
				"			\"url\": \"https:\\/\\/dr.habracdn.net\\/habrcom\\/images\\/habr_google.png\"\r\n" +
				"		}\r\n" +
				"	},\r\n" +
				"	\"description\": \"Весной прошлого года, когда ASP.NET 5 был еще в стадии Beta 3, " +
				"я начал получать от пользователей письма с просьбами сделать WebMarkupMin совместимым " +
				"с DNX 4.5.1...\",\r\n" +
				"	\"image\": [\r\n" +
				"		\"https:\\/\\/habrastorage.org\\/getpro\\/habr\\/post_images\\/560\\/f32\\/1b2\\/560f321b29f23528ac5ccd18035783d1.png\"\r\n" +
				"	]\r\n" +
				"}\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutput2B = "<script type=\"application/ld+json\">" +
				"<![CDATA[\r\n" +
				"{\r\n" +
				"	\"@context\": \"http:\\/\\/schema.org\",\r\n" +
				"	\"@type\": \"Article\",\r\n" +
				"	\"mainEntityOfPage\": {\r\n" +
				"		\"@type\": \"WebPage\",\r\n" +
				"		\"@id\": \"https:\\/\\/habr.com\\/ru\\/post\\/306484\\/\"\r\n" +
				"	},\r\n" +
				"	\"headline\": \"Переходим на WebMarkupMin 2.X\",\r\n" +
				"	\"datePublished\": \"2016-07-26T22:47:45+03:00\",\r\n" +
				"	\"dateModified\": \"2016-07-27T09:40:50+03:00\",\r\n" +
				"	\"author\": {\r\n" +
				"		\"@type\": \"Person\",\r\n" +
				"		\"name\": \"Андрей Тарицын\"\r\n" +
				"	},\r\n" +
				"	\"publisher\": {\r\n" +
				"		\"@type\": \"Organization\",\r\n" +
				"		\"name\": \"Habr\",\r\n" +
				"		\"logo\": {\r\n" +
				"			\"@type\": \"ImageObject\",\r\n" +
				"			\"url\": \"https:\\/\\/dr.habracdn.net\\/habrcom\\/images\\/habr_google.png\"\r\n" +
				"		}\r\n" +
				"	},\r\n" +
				"	\"description\": \"Весной прошлого года, когда ASP.NET 5 был еще в стадии Beta 3, " +
				"я начал получать от пользователей письма с просьбами сделать WebMarkupMin совместимым " +
				"с DNX 4.5.1...\",\r\n" +
				"	\"image\": [\r\n" +
				"		\"https:\\/\\/habrastorage.org\\/getpro\\/habr\\/post_images\\/560\\/f32\\/1b2\\/560f321b29f23528ac5ccd18035783d1.png\"\r\n" +
				"	]\r\n" +
				"}\r\n" +
				"]]>" +
				"</script>"
				;
			const string targetOutput2C = "<script type=\"application/ld+json\">" +
				"{\r\n" +
				"	\"@context\": \"http:\\/\\/schema.org\",\r\n" +
				"	\"@type\": \"Article\",\r\n" +
				"	\"mainEntityOfPage\": {\r\n" +
				"		\"@type\": \"WebPage\",\r\n" +
				"		\"@id\": \"https:\\/\\/habr.com\\/ru\\/post\\/306484\\/\"\r\n" +
				"	},\r\n" +
				"	\"headline\": \"Переходим на WebMarkupMin 2.X\",\r\n" +
				"	\"datePublished\": \"2016-07-26T22:47:45+03:00\",\r\n" +
				"	\"dateModified\": \"2016-07-27T09:40:50+03:00\",\r\n" +
				"	\"author\": {\r\n" +
				"		\"@type\": \"Person\",\r\n" +
				"		\"name\": \"Андрей Тарицын\"\r\n" +
				"	},\r\n" +
				"	\"publisher\": {\r\n" +
				"		\"@type\": \"Organization\",\r\n" +
				"		\"name\": \"Habr\",\r\n" +
				"		\"logo\": {\r\n" +
				"			\"@type\": \"ImageObject\",\r\n" +
				"			\"url\": \"https:\\/\\/dr.habracdn.net\\/habrcom\\/images\\/habr_google.png\"\r\n" +
				"		}\r\n" +
				"	},\r\n" +
				"	\"description\": \"Весной прошлого года, когда ASP.NET 5 был еще в стадии Beta 3, " +
				"я начал получать от пользователей письма с просьбами сделать WebMarkupMin совместимым " +
				"с DNX 4.5.1...\",\r\n" +
				"	\"image\": [\r\n" +
				"		\"https:\\/\\/habrastorage.org\\/getpro\\/habr\\/post_images\\/560\\/f32\\/1b2\\/560f321b29f23528ac5ccd18035783d1.png\"\r\n" +
				"	]\r\n" +
				"}" +
				"</script>"
				;

			// Act
			string output1A = _minifier.Minify(input1).MinifiedContent;
			string output1B = _removingWhitespaceMinifier.Minify(input1).MinifiedContent;
			string output1C = _removingCdataSectionsMinifier.Minify(input1).MinifiedContent;

			string output2A = _minifier.Minify(input2).MinifiedContent;
			string output2B = _removingWhitespaceMinifier.Minify(input2).MinifiedContent;
			string output2C = _removingCdataSectionsMinifier.Minify(input2).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput1A, output1A);
			Assert.Equal(targetOutput1B, output1B);
			Assert.Equal(targetOutput1C, output1C);

			Assert.Equal(targetOutput2A, output2A);
			Assert.Equal(targetOutput2B, output2B);
			Assert.Equal(targetOutput2C, output2C);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_minifier = null;
			_removingWhitespaceMinifier = null;
			_removingCdataSectionsMinifier = null;
		}

		#endregion
	}
}