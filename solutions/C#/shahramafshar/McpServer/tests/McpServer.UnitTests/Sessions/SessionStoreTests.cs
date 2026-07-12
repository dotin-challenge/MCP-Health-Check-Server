using McpServer.Api.Sessions;
using System;
using System.Collections.Generic;
using System.Text;

namespace McpServer.UnitTests.Sessions;

public class SessionStoreTests
{
	[Fact]
	public void Create_Should_Return_Unique_Sessions()
	{
		var store = new SessionStore();

		var s1 = store.Create();
		var s2 = store.Create();

		Assert.NotEqual(s1.Id, s2.Id);
	}

	[Fact]
	public void TryGet_Should_Return_True_For_Existing_Session()
	{
		var store = new SessionStore();
		var session = store.Create();

		var found = store.TryGet(session.Id, out var result);

		Assert.True(found);
		Assert.Equal(session.Id, result.Id);
	}

	[Fact]
	public void Expired_Session_Should_Be_Removed()
	{
		var store = new SessionStore();

		var session = store.Create();

		// شبیه‌سازی انقضا
		typeof(McpSession)
			.GetProperty("LastActivityUtc")!
			.SetValue(session, DateTime.UtcNow.AddMinutes(-20));

		var found = store.TryGet(session.Id, out _);

		Assert.False(found);
	}
}