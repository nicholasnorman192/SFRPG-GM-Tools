using GmTools.Data.Entities;
using GmTools.Data.Enums;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

public static class ProjectValidator
{
	public static void ValidateProjects(IEnumerable<ProjectDefinition> projects)
	{
		var list = projects.ToList();
		var problems = new List<string>();
		var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (var project in list)
		{
			if (string.IsNullOrWhiteSpace(project.Name))
			{
				problems.Add("A project has no name.");
			}
			else if (!names.Add(project.Name))
			{
				problems.Add($"Duplicate project name '{project.Name}'.");
			}
		}

		foreach (var project in list)
		{
			ValidateProject(project, names, problems);
		}

		DetectPrerequisiteCycles(list, problems);

		if (problems.Count > 0)
		{
			throw new InvalidOperationException(
				"The project catalog is invalid:" + Environment.NewLine +
				string.Join(Environment.NewLine, problems.Select(p => "- " + p)));
		}
	}

	private static void ValidateProject(ProjectDefinition project, HashSet<string> names, List<string> problems)
	{
		string label = $"'{project.Name}'";

		if (project.ResourceUnitCost < 0 || project.CostPerExistingSettlement < 0)
		{
			problems.Add($"{label} has a negative cost.");
		}

		if (project.MaxPerCharter is <= 0)
		{
			problems.Add($"{label} has MaxPerCharter {project.MaxPerCharter}; use null for unlimited.");
		}

		bool hasTarget = project.TargetProjectDefinition is not null || project.TargetProjectDefinitionID is not null;

		if (project.Placement == ProjectPlacement.ExistingProject && !hasTarget)
		{
			problems.Add($"{label} has ExistingProject placement but no target project.");
		}
		else if (project.Placement != ProjectPlacement.ExistingProject && hasTarget)
		{
			problems.Add($"{label} names a target project but its placement is {project.Placement}.");
		}

		if (project.TargetProjectDefinition is { } target && !names.Contains(target.Name))
		{
			problems.Add($"{label} targets unknown project '{target.Name}'.");
		}

		bool resourceNodeStyle = project.Placement == ProjectPlacement.ExistingProject
			|| (project.Placement == ProjectPlacement.Hex && project.CreatesProjectInstance);
		if (project.ProvidedResourceDie is not null && !resourceNodeStyle)
		{
			problems.Add($"{label} provides a Resource Die but is neither a hex project nor an upgrade of an existing project.");
		}

		if (project.RequiresPartnerName
			&& (!project.CreatesProjectInstance
				|| project.Placement is not (ProjectPlacement.Charter or ProjectPlacement.Settlement)))
		{
			problems.Add($"{label} requires a partner name, which only charter or settlement projects can store.");
		}

		if (project.OccupiesHexExclusively && project.Placement != ProjectPlacement.Hex)
		{
			problems.Add($"{label} occupies a hex exclusively but is not a hex project.");
		}

		ReportDuplicates(project.TraitRequirements.Select(r => r.Trait), label, "trait requirement", problems);
		ReportDuplicates(project.TraitBenefits.Select(b => b.Trait), label, "trait benefit", problems);
		ReportDuplicates(project.AllowedTerrains.Select(t => t.Terrain), label, "terrain restriction", problems);

		ValidatePrerequisites(project, label, names, problems);
	}

	private static void ValidatePrerequisites(
		ProjectDefinition project,
		string label,
		HashSet<string> names,
		List<string> problems)
	{
		foreach (var prerequisite in project.Prerequisites)
		{
			if (prerequisite.RequiredProjectDefinition is null || !names.Contains(prerequisite.RequiredProjectDefinition.Name))
			{
				problems.Add($"{label} requires a project that is not in the catalog.");
			}
			else if (string.Equals(prerequisite.RequiredProjectDefinition.Name, project.Name, StringComparison.OrdinalIgnoreCase))
			{
				problems.Add($"{label} requires itself.");
			}

			if (prerequisite.AlternativeGroup is <= 0)
			{
				problems.Add($"{label} has alternative group {prerequisite.AlternativeGroup}; groups are positive, null means mandatory.");
			}
		}

		ReportDuplicates(
			project.Prerequisites
				.Where(p => p.RequiredProjectDefinition is not null)
				.Select(p => p.RequiredProjectDefinition.Name),
				label, 
				"prerequisite", 
				problems);

		problems.AddRange(
			project.Prerequisites
				.Where(x => x.AlternativeGroup is > 0)
				.GroupBy(x => x.AlternativeGroup)
				.Where(x => x.Count() < 2)
				.Select(x => $"{label} has alternative group {x.Key} with a single member; a group needs at least 2."));
	}

	private static void ReportDuplicates<T>(IEnumerable<T> values, string label, string what, List<string> problems)
	{
		problems.AddRange(
			values.GroupBy(x => x)
				.Where(x => x.Count() > 1)
				.Select(x => $"{label} lists the same {what} ({x.Key}) more than once."));
	}

	private static void DetectPrerequisiteCycles(List<ProjectDefinition> projects, List<string> problems)
	{
		var edges = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		foreach (var project in projects.Where(p => !string.IsNullOrWhiteSpace(p.Name)))
		{
			edges.TryAdd(
				project.Name,
				[.. project.Prerequisites
					.Where(p => p.RequiredProjectDefinition is not null)
					.Select(p => p.RequiredProjectDefinition.Name)]);
		}

		var state = new Dictionary<string, VisitState>(StringComparer.OrdinalIgnoreCase);

		var path = new List<string>();
		foreach (string name in edges.Keys)
		{
			Visit(name, edges, state, path, problems);
		}
	}

	private static void Visit(
		string name,
		Dictionary<string, List<string>> edges,
		Dictionary<string, VisitState> state,
		List<string> path,
		List<string> problems)
	{
		if (state.TryGetValue(name, out var seen))
		{
			if (seen == VisitState.InProgress)
			{
				var cycle = path.SkipWhile(n => !string.Equals(n, name, StringComparison.OrdinalIgnoreCase)).Append(name);
				problems.Add("Prerequisite cycle: " + string.Join(" -> ", cycle) + ".");
			}

			return;
		}

		state[name] = VisitState.InProgress;
		path.Add(name);

		if (edges.TryGetValue(name, out var required))
		{
			foreach (string next in required)
			{
				Visit(next, edges, state, path, problems);
			}
		}

		path.RemoveAt(path.Count - 1);
		state[name] = VisitState.Done;
	}

	private enum VisitState
	{
		InProgress,
		Done
	}
}
