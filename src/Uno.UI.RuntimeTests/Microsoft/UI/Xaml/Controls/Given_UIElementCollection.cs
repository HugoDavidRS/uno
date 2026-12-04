using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Private.Infrastructure;
using Uno.UI.RuntimeTests.Helpers;

namespace Uno.UI.RuntimeTests.Tests.Windows_UI_Xaml_Controls;

[TestClass]
public class Given_UIElementCollection
{
	[TestMethod]
	[RunsOnUIThread]
	[GitHubWorkItem("https://github.com/unoplatform/uno/issues/27158")]
	[DataRow(2, 0, "Green")] // Red, Green, Blue -> Blue, Red, Green
	[DataRow(0, 2, "Red")] // Red, Green, Blue -> Green, Blue, Red
	[DataRow(0, 1, "Blue")] // Red, Green, Blue -> Green, Red, Blue
	public async Task When_Move_Then_Draw_Order_Follows(int from, int to, string expectedTop)
	{
		var grid = new Grid { Width = 100, Height = 100 };
		foreach (var color in new[] { Colors.Red, Colors.Green, Colors.Blue })
		{
			grid.Children.Add(new Border { Background = new SolidColorBrush(color) });
		}

		await UITestHelper.Load(grid);

		grid.Children.Move((uint)from, (uint)to);
		await TestServices.WindowHelper.WaitForIdle();

#if HAS_UNO
		CollectionAssert.AreEqual(
			grid.Children.Select(c => c.Visual).ToArray(),
			grid.Visual.Children.Where(v => grid.Children.Any(c => c.Visual == v)).ToArray(),
			"The visuals are not in the children order.");
#endif

		var expectedColor = expectedTop switch
		{
			"Red" => Colors.Red,
			"Green" => Colors.Green,
			_ => Colors.Blue,
		};
		var screenshot = await UITestHelper.ScreenShot(grid);
		ImageAssert.HasColorAt(screenshot, 50, 50, expectedColor, tolerance: 10);
	}

	[TestMethod]
	[RunsOnUIThread]
	[DataRow(2, 0)]
	[DataRow(2, 2)]
	[DataRow(2, 3)]
	[DataRow(2, 4)]
	public async Task When_Move_To_Valid(int from, int to)
	{
		var panel = await LoadTestPanelAsync();

		panel.Children.Move((uint)from, (uint)to);

		Assert.HasCount(5, panel.Children);
		for (var i = 0; i < panel.Children.Count; i++)
		{
			if (i == to)
			{
				Assert.IsInstanceOfType(panel.Children[i], typeof(Button));
			}
			else
			{
				Assert.IsInstanceOfType(panel.Children[i], typeof(TextBlock));
			}
		}
	}

	[TestMethod]
	[RunsOnUIThread]
	[DataRow(10, 10)]
	[DataRow(2, 5)]
	[DataRow(5, 2)]
	[PlatformCondition(ConditionMode.Exclude, RuntimeTestPlatforms.NativeWinUI)]
	public async Task When_Move_To_Invalid(int from, int to)
	{
		var panel = await LoadTestPanelAsync();

		var act = () => panel.Children.Move((uint)from, (uint)to);
		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	private async Task<StackPanel> LoadTestPanelAsync()
	{
		var panel = new StackPanel();
		panel.Children.Add(new TextBlock() { Text = "0" });
		panel.Children.Add(new TextBlock() { Text = "1" });
		panel.Children.Add(new Button() { Content = "2" });
		panel.Children.Add(new TextBlock() { Text = "3" });
		panel.Children.Add(new TextBlock() { Text = "4" });

		TestServices.WindowHelper.WindowContent = panel;
		await TestServices.WindowHelper.WaitForLoaded(panel);

		return panel;
	}
}
