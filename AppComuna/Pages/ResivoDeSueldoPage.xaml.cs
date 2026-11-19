namespace AppComuna.Pages;

public partial class ResivoDeSueldoPage : ContentPage
{
	public ResivoDeSueldoPage()
	{
		InitializeComponent();
	}
	public void OnBackButtonPressed(object sender, EventArgs e)
	{
		Navigation.PopAsync();
		this.BindingContext = null;
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
    }
}