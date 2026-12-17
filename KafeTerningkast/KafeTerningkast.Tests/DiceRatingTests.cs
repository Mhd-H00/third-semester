using Bunit;
using KafeTerningkast.Components.Shared;
using Xunit;

namespace Kafeterningkast.Tests;

public class DiceRatingTests : BunitContext
{
	[Fact]

	public void DiceRatingShouldRenderSixDice()
	{ 
		var component = Render<DiceRating>(parameters => parameters
			.Add(p => p.Value, 4)
			.Add(p => p.ReadOnly, true));
		
		var buttons = component.FindAll("button");
		
		Assert.Equal(6, buttons.Count);


	}
}

