namespace Imc.Gui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
		{
			InitializeComponent();
			LimpiarInformacion();
		}

		private void LimpiarInformacion()
		{
			PesoEntry.Text = string.Empty;
			EstaturaEntry.Text = string.Empty;
			ImcLabel.Text = string.Empty;
			SituacionNutricionalLabel.Text = string.Empty;
		}

		private void Calcular_Button_Clicked(object sender, EventArgs e)
		{
			decimal peso = Convert.ToDecimal(PesoEntry.Text);
			decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
			decimal imc = IndiceDeMasaCorporal(peso, estatura);
			ImcLabel.Text = imc.ToString("G6");
			SituacionNutricionalLabel.Text = SituacionNutricional(imc);
		}

		private static decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
		{
			return peso / (estatura * estatura);
		}

		private void Limpiar_Button_Clicked(object sender, EventArgs e)
		{
            LimpiarInformacion();
		}

		private static string SituacionNutricional(decimal imc)
		{
			if (imc < 18.5M)
			{
				return "Peso bajo";
			}
			if (imc < 25.0M)
			{
				return "Peso normal";
			}
			if (imc < 30.0M)
			{
				return "Sobrepeso";
			}
			if (imc < 40.0M)
			{
				return "Obesidad";
			}
			else
			{
				return "Obesidad extrema";
			}
		}
	}
}
