namespace GQuishpeTaller1.Views;

public partial class formulario1 : ContentPage
{
	public formulario1()
	{
		InitializeComponent();
	}
    private void txtCI_TextChanged(object sender, TextChangedEventArgs e)
    {
        string texto = txtCI.Text;
        string filtrado = new string(texto.Where(char.IsDigit).ToArray());
        if (texto != filtrado)
        {
            DisplayAlert("Error", "Solo se permiten números.", "Ok");
            txtCI.Text = filtrado;
            txtCI.CursorPosition = filtrado.Length;
        }
    }
    private void btnGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
          
            int identificacion = int.Parse(txtCI.Text);


            string mensaje = $"Bienvenido {identificacion} \n";
                     

            DisplayAlert("Resultado", mensaje, "Cerrar");
        }
        catch (Exception)
        {
            DisplayAlert("Error", "INGRESA DATOS, CAMPOS VACIOS !!!.", "Ok");
        }
    }
}