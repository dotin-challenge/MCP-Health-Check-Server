using McpServer.Api.Security;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace McpServer.UnitTests.Security;

public class SsrfGuardTests
{
	[Theory]
	[InlineData("http://127.0.0.1")]
	[InlineData("http://localhost")]
	[InlineData("http://10.0.0.1")]
	[InlineData("http://192.168.1.1")]
	public void Should_Block_Private_Addresses(string url)
	{
		Assert.Throws<SecurityException>(() =>
			SsrfGuard.Validate(url));
	}

	[Fact]
	public void Should_Allow_Public_Address()
	{
		var ex = Record.Exception(() =>
			SsrfGuard.Validate("https://example.com"));

		Assert.Null(ex);
	}

	[Fact]
	public void Invalid_Url_Should_Be_Blocked()
	{
		Assert.Throws<SecurityException>(() =>
			SsrfGuard.Validate("not-a-url"));
	}
}