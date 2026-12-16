namespace GmTools.Shared;

public static class Constants
{
	public static class Roles
	{
		public const string Administrator = nameof(Administrator);
	}

	public static class Services
	{
		public const string WebFrontend = "webfrontend";
		public const string WebApi = "webapi";
		public const string DatabaseServer = "dbserver";
		public const string Database = "GmToolsDb";
	}

	public static class Database
	{
		public static class Restrictions
		{
			public const int PersistedEnumMaxLenght = 200;
		}
	}
}
