namespace SentryPerf;

public partial class SubPage : ContentPage
{
	public static readonly BindableProperty PositionProperty = BindableProperty.Create(nameof(Position), typeof(int), typeof(SubPage), propertyChanged: OnPositionChanged);

	public int Position
	{
		get => (int)GetValue(PositionProperty);
		set => SetValue(PositionProperty, value);
	}

	public IEnumerable<string> Items { get; } = Enumerable.Range(1, 100).Select(i => $"Item {i}");

	private View[] _pages { get; }

	public SubPage()
	{
		InitializeComponent();

		_pages = [_pageOne, _pageTwo, _pageThree, _pageFour, _pageFive];
	}

	private async void OnGoBackClicked(object sender, TappedEventArgs e)
	{
		await Shell.Current.Navigation.PopModalAsync();
	}

	private static void OnPositionChanged(BindableObject bindable, object oldValue, object newValue)
	{
		for (var i = 0; i < ((SubPage)bindable)._pages.Length; i++)
		{
			((SubPage)bindable)._pages[i].IsVisible = i == (int)newValue;
		}
	}
}