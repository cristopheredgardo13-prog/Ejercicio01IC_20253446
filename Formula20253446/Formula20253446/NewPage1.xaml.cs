namespace Formula20253446;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(entry1.Text) &&
            !string.IsNullOrEmpty(entry2.Text) &&
            !string.IsNullOrEmpty(entry3.Text) &&
            !string.IsNullOrEmpty(entry4.Text))
        {
            entryResultado.Text = $"{entry4.Text}, {entry3.Text}, {entry2.Text}, {entry1.Text}";
        }
        else
        {
            DisplayAlert("Error", "Ingrese los 4 números.", "OK");
        }
    }
}