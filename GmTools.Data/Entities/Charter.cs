using GmTools.Data.Common;

namespace GmTools.Data.Entities;

public class Charter : BaseAuditableEntity
{
	public long PatronTypeID { get; private set; }
	public long InitialFocusID { get; private set; }
	public string OwnerID { get; private set; } = null!;

	public string Name { get; private set; } = string.Empty;
	public string? Concept { get; set; } = string.Empty;
	public string? Notes { get; set; } = null;
	public int MaxItemLevel { get; set; } = 4;
	public int Unrest { get; set; }

	public int ResourceUnits { get; set; }

	public PatronTypeDefinition PatronType { get; private set; } = null!;
	public InitialFocusDefinition InitialFocus { get; private set; } = null!;
	public AppUser Owner { get; private set; } = null!;

	public HashSet<CharterTraitChoice> TraitChoices { get; } = [];
	public HashSet<CharterHex> Hexes { get; } = [];
	public HashSet<Settlement> Settlements { get; } = [];
	public HashSet<CharterProject> Projects { get; } = [];

	private Charter() { }

	public Charter(string name, string? concept, AppUser owner, PatronTypeDefinition patronType, InitialFocusDefinition initialFocus)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		ArgumentNullException.ThrowIfNull(owner);
		ArgumentNullException.ThrowIfNull(patronType);
		ArgumentNullException.ThrowIfNull(initialFocus);

		Name = name.Trim();
		Concept = concept;
		Owner = owner;
		OwnerID = owner.Id;
		PatronType = patronType;
		PatronTypeID = patronType.ID;
		InitialFocus = initialFocus;
		InitialFocusID = initialFocus.ID;
	}
}
