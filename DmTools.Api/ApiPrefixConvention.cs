using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace DmTools.Api;

public class ApiPrefixConvention(string prefix) : IApplicationModelConvention
{
	private readonly AttributeRouteModel prefix = new(new RouteAttribute(prefix));

	public void Apply(ApplicationModel application)
	{
		foreach (var selector in application.Controllers.SelectMany(c => c.Selectors))
		{
			selector.AttributeRouteModel = selector.AttributeRouteModel is null
				? prefix
				: AttributeRouteModel.CombineAttributeRouteModel(prefix, selector.AttributeRouteModel);
		}
	}
}
