using Mafi;
using Mafi.Localization;
using Mafi.Unity.UiToolkit.Component;
using Mafi.Unity.UiToolkit.Library;
using System;

namespace CaptainOfData
{
	internal class ExportDoneDialog : Window
	{
		public ExportDoneDialog() : base("CaptainOfData".AsLoc(), false)
		{
			WindowSize(350.px(), Px.Auto).DarkMask().CloseOnClickOutside();
			AddBodySingle(
				delegate(Column c)
				{
					c.Padding(5.pt());
				},
				new Label("Data has been exported".AsLoc()).TextCenterMiddle<Label>(),
				new ButtonText(Button.Primary, "OK".AsLoc(), new Action(Close)).MarginTop(5.pt()).MarginLeftRight(Px.Auto)
			);
		}
	}
}
