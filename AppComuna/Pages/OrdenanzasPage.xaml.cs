namespace AppComuna.Pages;

public partial class OrdenanzasPage : ContentPage
{
	public OrdenanzasPage()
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
