Console.WriteLine("Aplicación que calcula el índice de masa corporal de una persona.\n");

decimal peso =
	ReadDecimal("Proporcione el peso de la persona en kilogramos: ");

decimal estatura =
	ReadDecimal("Proporcione la estatura de la persona en metros: ");

decimal imc = IndiceDeMasaCorporal(peso, estatura);

Console
	.WriteLine($"El índice de masa corporal de la persona es {imc:G6}");
Console
	.WriteLine($"El estado nutricional de la persona es {SituacionNutricional(imc)}");

static decimal ReadDecimal(string indicacion)
{
	Console.Write(indicacion);
	var entrada = Console.ReadLine();
	return Convert.ToDecimal(entrada);
}

static decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
{
	return peso / (estatura * estatura);
}

static string SituacionNutricional(decimal imc)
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
	return "Obesidad extrema";
}