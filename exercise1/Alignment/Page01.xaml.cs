namespace Alignment;

public partial class Page01 : ContentPage
{
	public Page01()
	{
		InitializeComponent();

        var a = new BoxView { Color = Colors.Silver, HeightRequest = 45 };
        var b = new BoxView { Color = Colors.Blue, HeightRequest = 45 };
        var c = new BoxView { Color = Colors.Gray, HeightRequest = 45 };

        stack.Children.Add(a);
        stack.Children.Add(b);
        stack.Children.Add(c);
    }
}