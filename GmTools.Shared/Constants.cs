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

	public static class Terrains
	{
		public const string Aerial = nameof(Aerial);
		public const string Aquatic = nameof(Aquatic);
		public const string Arctic = nameof(Arctic);
		public const string Desert = nameof(Desert);
		public const string Forest = nameof(Forest);
		public const string Hill = nameof(Hill);
		public const string Marsh = nameof(Marsh);
		public const string Mountain = nameof(Mountain);
		public const string Plains = nameof(Plains);
		public const string Space = nameof(Space);
		public const string Subterranean = nameof(Subterranean);
		public const string Urban = nameof(Urban);
		public const string Weird = nameof(Weird);

	}
}
