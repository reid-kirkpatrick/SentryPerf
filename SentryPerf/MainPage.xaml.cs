namespace SentryPerf
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();

			var navigate = new ToolbarItem { Text = "Navigate" };
			navigate.Clicked += OnNavigateClicked;
			ToolbarItems.Add(navigate);

			var submitReport = new ToolbarItem { Text = "Submit" };
			submitReport.Clicked += OnSubmitReportClicked;
			ToolbarItems.Add(submitReport);
		}

		private async void OnNavigateClicked(object? sender, EventArgs e)
		{
			await Shell.Current.Navigation.PushModalAsync(new SubPage());
		}

		private void OnSubmitReportClicked(object? sender, EventArgs e)
		{
			SentrySdk.CaptureMessage("This is a test error", SentryLevel.Error);
		}
	}
}
